# Khalti Payment SDK — API Coverage Matrix

This matrix categorizes all discovered Khalti merchant payment features, APIs, and operations based on official documentation (`https://docs.khalti.com/`).

Statuses used:
* `IMPLEMENTED` — Supported with production-grade client code.
* `TESTED` — Verified with automated unit or contract test fixtures.
* `DOCUMENTED` — Documented with technical reference, flow diagrams, or integration steps.
* `REQUIRES_MERCHANT_CREDENTIALS` — Requires merchant live/sandbox secret keys.
* `REQUIRES_OFFICIAL_APPROVAL` — Requires direct merchant approval or partner enablement from Khalti.
* `DEPRECATED` — Older protocol replaced by modern standard.
* `BLOCKED_BY_MISSING_DOCUMENTATION` — Cannot be implemented safely due to absent public API specs.
* `NOT_APPLICABLE` — Outside backend .NET SDK scope (e.g. native mobile UI views).

---

## 1. Feature & Endpoint Coverage

| Category | Endpoint / Capability | Official Protocol | SDK Module | Status |
| :--- | :--- | :--- | :--- | :--- |
| **KPG-2 Web Checkout** | Initiate Payment Session | `POST /api/v2/epayment/initiate/` | `Khalti.PaymentSdk` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED`, `REQUIRES_MERCHANT_CREDENTIALS` |
| **KPG-2 Verification** | Authoritative Payment Lookup | `POST /api/v2/epayment/lookup/` | `Khalti.PaymentSdk` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED`, `REQUIRES_MERCHANT_CREDENTIALS` |
| **Resilience** | Ambiguous State & Timeout Recovery | `RecoverTransactionAsync` | `Khalti.PaymentSdk` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED` |
| **Idempotency** | Duplicate Fulfillment Guard | `IKhaltiIdempotencyStore` | `Khalti.PaymentSdk` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED` |
| **Security** | Credential & Token Redaction | `KhaltiSanitizer` & Logging Handler | `Khalti.PaymentSdk` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED` |
| **Web Callback** | Return URL Query Parameter Parser | `GET <return_url>?pidx=...&status=...` | `Khalti.PaymentSdk.AspNetCore` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED` |
| **Hosted Checkout** | Auto-Redirect HTML Result | `KhaltiPaymentRedirectResult` | `Khalti.PaymentSdk.AspNetCore` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED` |
| **ASP.NET Core** | Full Route Group Endpoint Suite | `MapKhaltiPaymentEndpoints` | `Khalti.PaymentSdk.AspNetCore` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED` |
| **Financial Operations** | Wallet Full Refund | `POST /api/merchant-transaction/{id}/refund/` | `Khalti.PaymentSdk` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED`, `REQUIRES_MERCHANT_CREDENTIALS` |
| **Financial Operations** | Wallet Partial Refund | `POST /api/merchant-transaction/{id}/refund/` with `amount` | `Khalti.PaymentSdk` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED`, `REQUIRES_MERCHANT_CREDENTIALS` |
| **Financial Operations** | Bank Full Refund | `POST /api/merchant-transaction/{id}/refund/` with `mobile` | `Khalti.PaymentSdk` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED`, `REQUIRES_MERCHANT_CREDENTIALS` |
| **Financial Operations** | Bank Partial Refund | `POST /api/merchant-transaction/{id}/refund/` with `mobile` & `amount` | `Khalti.PaymentSdk` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED`, `REQUIRES_MERCHANT_CREDENTIALS` |
| **Merchant Transactions** | List Merchant Transactions | `GET /api/v2/merchant-transaction/` | `Khalti.PaymentSdk` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED`, `REQUIRES_MERCHANT_CREDENTIALS` |
| **Merchant Transactions** | Get Transaction Details | `GET /api/v2/merchant-transaction/{idx}/` | `Khalti.PaymentSdk` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED`, `REQUIRES_MERCHANT_CREDENTIALS` |
| **Banking Services** | List Partner Banks (eBanking) | `GET /api/v5/bank/?payment_type=ebanking` | `Khalti.PaymentSdk` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED` |
| **Banking Services** | List Partner Banks (Mobile Checkout) | `GET /api/v5/bank/?payment_type=mobilecheckout` | `Khalti.PaymentSdk` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED` |
| **Legacy v2 Checkout** | Token Payment Verification | `POST /api/v2/payment/verify/` | `Khalti.PaymentSdk.Legacy` | `IMPLEMENTED`, `TESTED`, `DOCUMENTED`, `DEPRECATED` |
| **Mobile Integration** | Mobile App Initiate & Backend Lookup | Native SDK handoff + server verification | All Packages | `DOCUMENTED` |
| **Direct DIY Banking** | Direct Bank Handoff / White-label | Proprietary merchant gateway contracts | None | `REQUIRES_OFFICIAL_APPROVAL`, `BLOCKED_BY_MISSING_DOCUMENTATION` |
| **Native Mobile UI** | Android/iOS Native UI Widgets | Java/Kotlin / Swift / Flutter Views | None | `NOT_APPLICABLE` (Backend .NET SDK) |

---

## 2. Environment Matrix

| Environment | Base URL | Dashboard / Portal | Key Scheme |
| :--- | :--- | :--- | :--- |
| **Sandbox** | `https://dev.khalti.com` | `https://test-admin.khalti.com` | `test_secret_key_...`, `test_public_key_...` |
| **Production** | `https://khalti.com` | `https://admin.khalti.com` | `live_secret_key_...`, `live_public_key_...` |
