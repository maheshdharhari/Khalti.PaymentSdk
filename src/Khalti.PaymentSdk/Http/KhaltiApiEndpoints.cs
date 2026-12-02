using Khalti.PaymentSdk.Models.Banks;

namespace Khalti.PaymentSdk.Http;

/// <summary>
/// Centralized endpoint paths for Khalti payment gateway APIs.
/// </summary>
public static class KhaltiApiEndpoints
{
    /// <summary>
    /// KPG-2 payment initiation endpoint: POST api/v2/epayment/initiate/
    /// </summary>
    public const string Initiate = "api/v2/epayment/initiate/";

    /// <summary>
    /// KPG-2 payment lookup verification endpoint: POST api/v2/epayment/lookup/
    /// </summary>
    public const string Lookup = "api/v2/epayment/lookup/";

    /// <summary>
    /// Merchant transactions list endpoint: GET api/v2/merchant-transaction/
    /// </summary>
    public const string MerchantTransactions = "api/v2/merchant-transaction/";

    /// <summary>
    /// Partner bank list endpoint: GET api/v5/bank/
    /// </summary>
    public const string BankList = "api/v5/bank/";

    /// <summary>
    /// Legacy v2 token verification endpoint: POST api/v2/payment/verify/
    /// </summary>
    public const string LegacyVerify = "api/v2/payment/verify/";

    /// <summary>
    /// Builds the endpoint URL for refunding a specific transaction.
    /// </summary>
    public static string Refund(string transactionId)
    {
        return $"api/merchant-transaction/{Uri.EscapeDataString(transactionId)}/refund/";
    }

    /// <summary>
    /// Builds the endpoint URL for retrieving transaction details by idx.
    /// </summary>
    public static string TransactionDetail(string idx)
    {
        return $"api/v2/merchant-transaction/{Uri.EscapeDataString(idx)}/";
    }

    /// <summary>
    /// Builds the bank list query URL for a given payment type.
    /// </summary>
    public static string Banks(KhaltiPaymentType paymentType)
    {
        var typeParam = paymentType == KhaltiPaymentType.MobileCheckout
            ? "mobilecheckout"
            : "ebanking";

        return $"{BankList}?payment_type={typeParam}";
    }
}
