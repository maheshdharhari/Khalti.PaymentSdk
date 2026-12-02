# Khalti Payment SDK — Migration & Compatibility Guide

This guide assists merchants in transitioning from Khalti Legacy v2 (Widget & Token verification) to modern **KPG-2 (Web Checkout)**.

---

## 1. Comparing Legacy v2 vs KPG-2

| Architectural Concern | Legacy v2 (Widget) | Modern KPG-2 (Recommended) |
| :--- | :--- | :--- |
| **Primary Interaction** | JavaScript popup modal / inline widget | Hosted redirect checkout page (`pay.khalti.com`) |
| **Initiation** | Client-side JavaScript modal invocation | Server-side `POST /api/v2/epayment/initiate/` |
| **Primary Key / Identifier** | Client-generated `token` | Khalti server-generated `pidx` |
| **Verification Endpoint** | `POST /api/v2/payment/verify/` | `POST /api/v2/epayment/lookup/` |
| **Status Vocabulary** | `Completed`, `Pending`, etc. | `Completed`, `Pending`, `Initiated`, `Refunded`, `Partially Refunded`, `Expired`, `User canceled` |
| **Refunds** | Manual merchant dashboard | Programmatic `POST /api/merchant-transaction/{id}/refund/` |
| **Security** | Secret key verification | Secret key + amount check + tamper-proof redirect |

---

## 2. Using Legacy v2 in the SDK

If your system still relies on client-side Khalti widget tokens, install the legacy package:

```csharp
builder.Services.AddKhaltiPaymentSdk(options =>
{
    options.SecretKey = builder.Configuration["Khalti:SecretKey"]!;
});

builder.Services.AddKhaltiLegacySupport();
```

Verify legacy tokens:
```csharp
public class CheckoutService(IKhaltiLegacyClient legacyClient)
{
    public async Task<bool> VerifyAsync(string token, long amountInPaisa)
    {
        var response = await legacyClient.VerifyTokenAsync(new KhaltiLegacyVerifyRequest
        {
            Token = token,
            AmountInPaisa = amountInPaisa
        });

        return response.IsCompleted;
    }
}
```

---

## 3. Migration Roadmap to KPG-2

1. **Replace JS Widget**: Replace client-side Khalti widget JavaScript with an endpoint call to your backend `CheckoutController.InitiatePayment`.
2. **Server-Side Session**: Call `IKhaltiPaymentClient.InitiatePaymentAsync` and obtain `PaymentUrl`.
3. **Redirect User**: Return `PaymentUrl` to the browser or issue an HTTP 302 redirect.
4. **Handle Return**: In your `ReturnUrl` controller or Minimal API, parse `pidx` using `KhaltiCallbackParser` and call `IKhaltiPaymentClient.VerifyPaymentAsync`.
5. **Mark Paid**: Validate that `IsSuccess == true` and the returned amount equals the expected order amount before fulfilling.
