# Khalti Payment SDK for .NET

[![.NET Multi-Target](https://img.shields.io/badge/.NET-10.0%20%7C%208.0-blue.svg)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Khalti Gateway](https://img.shields.io/badge/Gateway-KPG--2-purple.svg)](https://docs.khalti.com/)

A standalone, production-grade .NET SDK for integrating the [Khalti Payment Gateway](https://docs.khalti.com/) into modern C# and ASP.NET Core applications.

---

## Features

- **Khalti Payment Gateway v2 (KPG-2)**:
  - Payment session initiation with optional amount breakdown and product line items.
  - Returns hosted payment redirect URL and unique `pidx`.
- **Authoritative Verification & Price-Tampering Defense**:
  - Secure server-to-server payment lookup (`/api/v2/epayment/lookup/`).
  - Automatic validation of `Completed` state.
  - Amount cross-checking to prevent client-side price tampering.
- **Automated Ambiguous State & Timeout Recovery**:
  - `RecoverTransactionAsync`: Reconciles transactions safely after network dropouts, determining if payment succeeded or if re-initiating is safe.
- **Idempotency Protection Engine**:
  - `IKhaltiIdempotencyStore` & `InMemoryKhaltiIdempotencyStore` to prevent duplicate order fulfillment on repeated redirects or concurrent callbacks.
- **Security & Observability**:
  - `KhaltiSanitizer`: Redacts secret keys, OTPs, PINs, tokens, and authorization headers in logs and diagnostics.
  - `KhaltiLoggingDelegatingHandler`: High-performance HTTP delegating handler with stopwatch latency tracking.
  - HTTPS enforcement in production.
- **ASP.NET Core Helpers**:
  - `KhaltiCallbackParser`: Strongly typed return URL query parameter parser.
  - `KhaltiPaymentRedirectResult`: Auto-submitting HTML redirect with graceful fallback.
  - `MapKhaltiPaymentEndpoints`: Complete Minimal API RouteGroupBuilder suite (`/initiate`, `/checkout`, `/callback`, `/lookup/{pidx}`, `/banks`, `/refund`).
- **Financial Operations**:
  - Full and partial refunds for both Wallet and Banking transactions (`POST /api/merchant-transaction/{id}/refund/`).
- **Merchant Reporting**:
  - Paginated transaction list querying and individual transaction detail retrieval.
- **Partner Banks**:
  - Live discovery of supported eBanking and Mobile Banking partner institutions (`GET /api/v5/bank/`).
- **Legacy v2 Support**:
  - Dedicated compatibility package (`Khalti.PaymentSdk.Legacy`) for widget token verification (`/api/v2/payment/verify/`).

---

## Packages

| Package | Purpose | Target Frameworks |
| :--- | :--- | :--- |
| **`Khalti.PaymentSdk`** | Core gateway client, KPG-2, verification, timeout recovery, idempotency, refunds, transactions, banks | `net10.0`, `net8.0` |
| **`Khalti.PaymentSdk.AspNetCore`** | ASP.NET Core callback parsing, HTML auto-redirect, and Minimal API endpoint route suite | `net10.0`, `net8.0` |
| **`Khalti.PaymentSdk.Legacy`** | Legacy v2 widget token verification (`/api/v2/payment/verify/`) | `net10.0`, `net8.0` |

---

## Installation

Install via the .NET CLI:

```bash
# Core SDK
dotnet add package Khalti.PaymentSdk

# Optional ASP.NET Core integration helpers
dotnet add package Khalti.PaymentSdk.AspNetCore

# Optional Legacy v2 client
dotnet add package Khalti.PaymentSdk.Legacy
```

---

## Quickstart

### 1. Configuration

Add the Khalti configuration section to your `appsettings.json`:

```json
{
  "Khalti": {
    "Environment": "Sandbox",
    "SecretKey": "test_secret_key_your_sandbox_key_here",
    "PublicKey": "test_public_key_optional",
    "Timeout": "00:00:30"
  }
}
```

### 2. Dependency Injection Registration

In `Program.cs`:

```csharp
using Khalti.PaymentSdk.DependencyInjection;
using Khalti.PaymentSdk.AspNetCore.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Registers core Khalti Payment SDK, HTTP client pipeline, sanitizer, and idempotency store
builder.Services.AddKhaltiPaymentSdk(builder.Configuration);

var app = builder.Build();

// Automatically wire up Khalti Minimal API route suite:
// /api/khalti/initiate, /api/khalti/checkout, /api/khalti/callback, /api/khalti/lookup/{pidx}, /api/khalti/banks, /api/khalti/refund
app.MapKhaltiPaymentEndpoints("/api/khalti");

app.Run();
```

---

## Usage Guide

### Initiating a Payment (KPG-2)

```csharp
public class CheckoutService(IKhaltiPaymentClient khaltiClient)
{
    public async Task<string> CheckoutAsync(Order order, CancellationToken ct)
    {
        var request = new KhaltiInitiatePaymentRequest
        {
            ReturnUrl = "https://merchant.example.com/api/checkout/callback",
            WebsiteUrl = "https://merchant.example.com",
            AmountInPaisa = 10000, // NPR 100.00 in Paisa (minor unit)
            PurchaseOrderId = order.Id,
            PurchaseOrderName = order.Title,
            CustomerInfo = new KhaltiCustomerInfo
            {
                Name = order.CustomerName,
                Email = order.CustomerEmail,
                Phone = order.CustomerPhone
            },
            AmountBreakdown =
            [
                new KhaltiAmountBreakdown { Label = "Subtotal", AmountInPaisa = 9000 },
                new KhaltiAmountBreakdown { Label = "VAT 13%", AmountInPaisa = 1000 }
            ]
        };

        var response = await khaltiClient.InitiatePaymentAsync(request, ct);

        // Store response.Pidx on your order record
        order.KhaltiPidx = response.Pidx;

        // Redirect user's browser to response.PaymentUrl
        return response.PaymentUrl;
    }
}
```

---

### Verifying Payment on Return Callback with Idempotency

> [!CAUTION]
> The browser redirect to your `ReturnUrl` contains query parameters like `pidx`, `status`, and `amount`.
> **Never trust these client-supplied values without executing server-side payment verification.**

```csharp
[HttpGet("callback")]
public async Task<IActionResult> HandleCallback(
    [FromServices] IKhaltiPaymentClient khaltiClient,
    [FromServices] IKhaltiIdempotencyStore idempotencyStore,
    [FromServices] IOrderRepository orderRepository)
{
    // 1. Parse parameters from return_url query string
    var payload = KhaltiCallbackParser.Parse(Request);

    // 2. Correlate with merchant order
    var order = await orderRepository.GetByPidxAsync(payload.Pidx);
    if (order == null) return NotFound();

    // 3. Idempotency guard: prevent duplicate fulfillment across browser refreshes
    if (await idempotencyStore.HasBeenProcessedAsync(payload.Pidx))
    {
        return Ok("Order already fulfilled.");
    }

    // 4. Authoritatively verify with Khalti lookup API & cross-check expected amount
    var result = await khaltiClient.VerifyPaymentAsync(new KhaltiVerifyPaymentRequest
    {
        Pidx = payload.Pidx,
        ExpectedAmountInPaisa = order.TotalAmountInPaisa,
        ExpectedPurchaseOrderId = order.Id
    });

    if (result.IsSuccess)
    {
        // 5. Mark as processed in idempotency store & database
        await idempotencyStore.MarkAsProcessedAsync(result.Pidx, result.TransactionId!);
        order.MarkPaid(result.TransactionId);
        await orderRepository.SaveAsync(order);

        return Ok("Payment successful!");
    }

    return UnprocessableEntity($"Payment incomplete: {result.Message}");
}
```

---

### Timeout Recovery Workflow

If an initiation or verification network call times out:

```csharp
var recovery = await khaltiClient.RecoverTransactionAsync(order.KhaltiPidx, order.TotalAmountInPaisa);

if (recovery.IsPaid)
{
    // Payment actually went through despite the timeout! Fulfill safely:
    order.MarkPaid(recovery.TransactionId);
}
else if (recovery.CanRetrySafely)
{
    // Session is dead or nonexistent; safe to initiate a new session
    await ReinitiateCheckoutAsync(order);
}
else if (recovery.IsAmbiguous)
{
    // Payment is still pending/initiated; wait before retrying
    logger.LogInformation("Action: {Recommendation}", recovery.ActionRecommendation);
}
```

---

### Direct Browser Redirect Result

In MVC or Minimal APIs, you can return a direct browser redirect to Khalti:

```csharp
app.MapPost("/checkout", async (IKhaltiPaymentClient client, OrderDto dto) =>
{
    var res = await client.InitiatePaymentAsync(new KhaltiInitiatePaymentRequest { ... });
    return new KhaltiPaymentRedirectResult(res.PaymentUrl, res.Pidx);
});
```

---

### Processing Refunds

```csharp
// Full Wallet Refund
var fullRefund = await khaltiClient.RefundPaymentAsync(new KhaltiRefundRequest
{
    TransactionId = order.KhaltiTransactionId!
});

// Partial Bank Refund
var bankRefund = await khaltiClient.RefundPaymentAsync(new KhaltiRefundRequest
{
    TransactionId = order.KhaltiTransactionId!,
    AmountInPaisa = 5000,
    Mobile = "9800000001"
});
```

---

## Environments & Sandbox Access

| Environment | Base URL | Dashboard / Portal | Key Prefix |
| :--- | :--- | :--- | :--- |
| **Sandbox** | `https://dev.khalti.com` | `https://test-admin.khalti.com` | `test_secret_key_...` |
| **Production** | `https://khalti.com` | `https://admin.khalti.com` | `live_secret_key_...` |

### Sandbox Access Information
- **Merchant Sandbox Signup:** [https://test-admin.khalti.com/#/join/merchant](https://test-admin.khalti.com/#/join/merchant)
- **Base Gateway URL:** `https://dev.khalti.com/`
- **Server-Side Authorization Key:** Live secret key *(format: `Key <SecretKey>` in `Authorization` header)*
- **Client-Side Authorization Key (Android / Flutter SDK):** Live public key

### Default Sandbox Merchant Credentials
| Parameter | Value | Description |
| :--- | :--- | :--- |
| **Merchant Name** | `Mahesh Kumar Yadav` | Sandbox merchant profile |
| **Public Key** | `f4ec970800664b66982f2b824cd814a1` | Client-side identifier |
| **Secret Key** | `b1bf75c10a604a72b9bc97f4d4bc8c31` | Server-to-server authorization |

### Test Wallet Credentials for Sandbox
To simulate end-user wallet checkout on `https://dev.khalti.com`:
| Parameter | Value |
| :--- | :--- |
| **Test Khalti IDs** | `9800000000` / `9800000001` / `9800000002` / `9800000003` / `9800000004` / `9800000005` |
| **Test MPIN** | `1111` |
| **Test OTP** | `987654` |

---

## Security Best Practices

1. **Keep Secrets Server-Side**: Never include `SecretKey` in client-side code, mobile applications, or git repositories.
2. **Amount Cross-Checking**: Always supply `ExpectedAmountInPaisa` when verifying to defend against price-tampering attacks.
3. **Idempotent Storage**: Use `IKhaltiIdempotencyStore` to prevent duplicate fulfillment across repeated redirects or concurrent callbacks.
4. **HTTPS Enforcement**: In production, requests to unencrypted HTTP endpoints are automatically rejected.

---

## Documentation

- **Online Documentation**: [Khalti.PaymentSdk — .NET Documentation](https://khalti.maheshyadav.com.np/)

Comprehensive design and specification documents are located in `docs/`:
- [API Coverage Matrix](docs/API_COVERAGE_MATRIX.md)
- [Official API Reference](docs/OFFICIAL_API_REFERENCE.md)
- [Transaction Flows & Sequence Diagrams](docs/TRANSACTION_FLOWS.md)
- [Security Requirements](docs/SECURITY_REQUIREMENTS.md)
- [Unsupported or Unverified Features](docs/UNSUPPORTED_OR_UNVERIFIED_FEATURES.md)
- [Migration & Legacy Compatibility](docs/MIGRATION_AND_COMPATIBILITY.md)

---

## License

This project is licensed under the [MIT License](LICENSE).
