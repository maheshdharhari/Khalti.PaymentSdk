using System.Globalization;
using Microsoft.AspNetCore.Http;

namespace Khalti.PaymentSdk.AspNetCore.Callbacks;

/// <summary>
/// Extracts and parses Khalti payment callback query parameters from HTTP requests.
/// </summary>
public static class KhaltiCallbackParser
{
    /// <summary>
    /// Parses callback query parameters from an ASP.NET Core <see cref="HttpRequest"/>.
    /// </summary>
    public static KhaltiCallbackPayload Parse(HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Parse(request.Query);
    }

    /// <summary>
    /// Parses callback parameters from an <see cref="IQueryCollection"/>.
    /// </summary>
    public static KhaltiCallbackPayload Parse(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);

        var pidx = query["pidx"].ToString();
        var status = query["status"].ToString();
        var txnId = query["transaction_id"].ToString();
        if (string.IsNullOrWhiteSpace(txnId))
        {
            txnId = query["tidx"].ToString();
        }

        long? amount = null;
        if (long.TryParse(query["amount"], NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedAmount))
        {
            amount = parsedAmount;
        }

        long? totalAmount = null;
        if (long.TryParse(query["total_amount"], NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedTotal))
        {
            totalAmount = parsedTotal;
        }

        var mobile = query["mobile"].ToString();
        var purchaseOrderId = query["purchase_order_id"].ToString();
        var purchaseOrderName = query["purchase_order_name"].ToString();

        return new KhaltiCallbackPayload
        {
            Pidx = pidx,
            Status = status,
            TransactionId = string.IsNullOrWhiteSpace(txnId) ? null : txnId,
            AmountInPaisa = amount,
            TotalAmountInPaisa = totalAmount,
            Mobile = string.IsNullOrWhiteSpace(mobile) ? null : mobile,
            PurchaseOrderId = string.IsNullOrWhiteSpace(purchaseOrderId) ? null : purchaseOrderId,
            PurchaseOrderName = string.IsNullOrWhiteSpace(purchaseOrderName) ? null : purchaseOrderName
        };
    }

    /// <summary>
    /// Parses callback parameters from a URI containing query parameters.
    /// </summary>
    public static KhaltiCallbackPayload Parse(Uri uri)
    {
        ArgumentNullException.ThrowIfNull(uri);

        var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
        var pidx = query["pidx"] ?? string.Empty;
        var status = query["status"] ?? string.Empty;
        var txnId = query["transaction_id"] ?? query["tidx"];

        long? amount = null;
        if (long.TryParse(query["amount"], NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedAmount))
        {
            amount = parsedAmount;
        }

        long? totalAmount = null;
        if (long.TryParse(query["total_amount"], NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedTotal))
        {
            totalAmount = parsedTotal;
        }

        return new KhaltiCallbackPayload
        {
            Pidx = pidx,
            Status = status,
            TransactionId = string.IsNullOrWhiteSpace(txnId) ? null : txnId,
            AmountInPaisa = amount,
            TotalAmountInPaisa = totalAmount,
            Mobile = query["mobile"],
            PurchaseOrderId = query["purchase_order_id"],
            PurchaseOrderName = query["purchase_order_name"]
        };
    }
}
