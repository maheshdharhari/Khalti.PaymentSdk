using Khalti.PaymentSdk.Abstractions;
using Khalti.PaymentSdk.AspNetCore.Callbacks;
using Khalti.PaymentSdk.Models.Common;
using Khalti.PaymentSdk.Models.Initiate;
using Khalti.PaymentSdk.Models.Lookup;
using Khalti.PaymentSdk.Models.Refund;
using Khalti.Sample.WebApi.Models;
using Khalti.Sample.WebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Khalti.Sample.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CheckoutController : ControllerBase
{
    private readonly IKhaltiPaymentClient _khaltiClient;
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<CheckoutController> _logger;

    public CheckoutController(
        IKhaltiPaymentClient khaltiClient,
        IOrderRepository orderRepository,
        ILogger<CheckoutController> logger)
    {
        _khaltiClient = khaltiClient;
        _orderRepository = orderRepository;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new merchant shopping cart / order.
    /// </summary>
    [HttpPost("orders")]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        if (request.AmountInRupees <= 0)
        {
            return BadRequest("Order amount must be greater than 0.");
        }

        var money = KhaltiMoney.FromRupees(request.AmountInRupees);

        var order = new Order
        {
            OrderName = request.OrderName,
            AmountInPaisa = money.Paisa,
            CustomerName = request.CustomerName,
            CustomerEmail = request.CustomerEmail,
            CustomerPhone = request.CustomerPhone,
            Status = OrderStatus.Created
        };

        await _orderRepository.SaveAsync(order);
        _logger.LogInformation("Created new merchant order {OrderId} for {Amount}", order.Id, money);

        return Ok(order);
    }

    /// <summary>
    /// Initiates a Khalti payment checkout session for an order.
    /// </summary>
    [HttpPost("orders/{orderId}/initiate")]
    public async Task<IActionResult> InitiatePayment(string orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
        {
            return NotFound($"Order '{orderId}' not found.");
        }

        if (order.Status == OrderStatus.Paid)
        {
            return Conflict($"Order '{orderId}' has already been paid.");
        }

        var callbackUrl = Url.Action(nameof(HandleCallback), "Checkout", null, Request.Scheme) 
            ?? $"{Request.Scheme}://{Request.Host}/api/checkout/callback";

        var initiateRequest = new KhaltiInitiatePaymentRequest
        {
            ReturnUrl = callbackUrl,
            WebsiteUrl = $"{Request.Scheme}://{Request.Host}",
            AmountInPaisa = order.AmountInPaisa,
            PurchaseOrderId = order.Id,
            PurchaseOrderName = order.OrderName,
            CustomerInfo = new KhaltiCustomerInfo
            {
                Name = order.CustomerName,
                Email = order.CustomerEmail,
                Phone = order.CustomerPhone
            }
        };

        var response = await _khaltiClient.InitiatePaymentAsync(initiateRequest);

        order.KhaltiPidx = response.Pidx;
        order.Status = OrderStatus.PaymentInitiated;
        await _orderRepository.SaveAsync(order);

        _logger.LogInformation(
            "Initiated Khalti payment for order {OrderId}. Pidx: {Pidx}, PaymentUrl: {PaymentUrl}",
            order.Id,
            response.Pidx,
            response.PaymentUrl);

        return Ok(new
        {
            orderId = order.Id,
            pidx = response.Pidx,
            paymentUrl = response.PaymentUrl,
            expiresAt = response.ExpiresAt
        });
    }

    /// <summary>
    /// Handles the browser redirect callback from Khalti's return_url.
    /// Authoritatively verifies the payment with Khalti before marking the order as paid.
    /// </summary>
    [HttpGet("callback")]
    public async Task<IActionResult> HandleCallback()
    {
        var payload = KhaltiCallbackParser.Parse(Request);

        if (string.IsNullOrWhiteSpace(payload.Pidx))
        {
            return BadRequest("Missing payment identifier (pidx) in callback query string.");
        }

        _logger.LogInformation("Processing return callback for Pidx: {Pidx}, Status: {Status}", payload.Pidx, payload.Status);

        // Correlate with merchant order
        var order = await _orderRepository.GetByPidxAsync(payload.Pidx);
        if (order == null && !string.IsNullOrWhiteSpace(payload.PurchaseOrderId))
        {
            order = await _orderRepository.GetByIdAsync(payload.PurchaseOrderId);
        }

        if (order == null)
        {
            _logger.LogWarning("No matching order found for callback Pidx: {Pidx}", payload.Pidx);
            return NotFound("Matching merchant order not found for this transaction.");
        }

        // Idempotency check: prevent duplicate fulfillment
        if (order.Status == OrderStatus.Paid)
        {
            _logger.LogInformation("Order {OrderId} is already paid. Returning idempotent success.", order.Id);
            return Ok(new
            {
                message = "Order already fulfilled and paid.",
                orderId = order.Id,
                transactionId = order.KhaltiTransactionId,
                status = order.Status.ToString()
            });
        }

        // Authoritative verification against Khalti API
        var verificationRequest = new KhaltiVerifyPaymentRequest
        {
            Pidx = payload.Pidx,
            ExpectedAmountInPaisa = order.AmountInPaisa,
            ExpectedPurchaseOrderId = order.Id
        };

        var verificationResult = await _khaltiClient.VerifyPaymentAsync(verificationRequest);

        if (verificationResult.IsSuccess)
        {
            order.Status = OrderStatus.Paid;
            order.KhaltiTransactionId = verificationResult.TransactionId;
            order.PaidAt = DateTime.UtcNow;
            await _orderRepository.SaveAsync(order);

            _logger.LogInformation(
                "Order {OrderId} successfully paid and fulfilled! TxnId: {TxnId}, Amount: {Amount} paisa",
                order.Id,
                order.KhaltiTransactionId,
                verificationResult.VerifiedAmountInPaisa);

            return Ok(new
            {
                success = true,
                message = "Payment successfully verified and order fulfilled.",
                orderId = order.Id,
                transactionId = order.KhaltiTransactionId,
                amountInPaisa = order.AmountInPaisa,
                status = order.Status.ToString()
            });
        }

        // Handle failed, canceled, or pending states
        order.Status = verificationResult.Status switch
        {
            KhaltiPaymentStatus.UserCanceled => OrderStatus.PaymentCanceled,
            _ => OrderStatus.PaymentFailed
        };
        await _orderRepository.SaveAsync(order);

        _logger.LogWarning(
            "Payment verification failed for order {OrderId}. Message: {Message}",
            order.Id,
            verificationResult.Message);

        return UnprocessableEntity(new
        {
            success = false,
            message = verificationResult.Message,
            orderId = order.Id,
            status = order.Status.ToString()
        });
    }

    /// <summary>
    /// Processes a full or partial refund for a completed order.
    /// </summary>
    [HttpPost("orders/{orderId}/refund")]
    public async Task<IActionResult> RefundOrder(string orderId, [FromBody] RefundOrderRequest request)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
        {
            return NotFound($"Order '{orderId}' not found.");
        }

        if (order.Status != OrderStatus.Paid || string.IsNullOrWhiteSpace(order.KhaltiTransactionId))
        {
            return BadRequest($"Order '{orderId}' cannot be refunded because it is not paid or lacks a transaction ID.");
        }

        var refundRequest = new KhaltiRefundRequest
        {
            TransactionId = order.KhaltiTransactionId,
            AmountInPaisa = request.AmountInRupees.HasValue ? KhaltiMoney.FromRupees(request.AmountInRupees.Value).Paisa : null,
            Mobile = request.CustomerMobile
        };

        var response = await _khaltiClient.RefundPaymentAsync(refundRequest);

        if (response.IsSuccess)
        {
            order.Status = OrderStatus.Refunded;
            await _orderRepository.SaveAsync(order);
        }

        return Ok(new
        {
            orderId = order.Id,
            transactionId = order.KhaltiTransactionId,
            refundResponse = response
        });
    }

    /// <summary>
    /// Retrieves order details and payment status.
    /// </summary>
    [HttpGet("orders/{orderId}")]
    public async Task<IActionResult> GetOrder(string orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        return order != null ? Ok(order) : NotFound();
    }
}

public sealed class CreateOrderRequest
{
    public string OrderName { get; set; } = "Sample Product";
    public decimal AmountInRupees { get; set; } = 100.00m;
    public string CustomerName { get; set; } = "Test Customer";
    public string CustomerEmail { get; set; } = "customer@example.com";
    public string CustomerPhone { get; set; } = "9800000001";
}

public sealed class RefundOrderRequest
{
    public decimal? AmountInRupees { get; set; }
    public string? CustomerMobile { get; set; }
}
