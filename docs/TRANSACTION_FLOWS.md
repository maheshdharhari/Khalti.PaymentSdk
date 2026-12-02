# Khalti Transaction & Verification Flows

This document details the end-to-end lifecycle of transactions processed through the Khalti Payment Gateway, highlighting browser redirect behavior and authoritative backend verification.

---

## 1. KPG-2 Web Checkout Lifecycle

```mermaid
sequenceDiagram
    autonumber
    actor Customer as Customer / Browser
    participant MerchantApp as Merchant Web App
    participant KhaltiSDK as Khalti.PaymentSdk (.NET)
    participant KhaltiAPI as Khalti Gateway API

    Note over Customer,MerchantApp: 1. Initiation
    Customer->>MerchantApp: Place Order (checkout)
    MerchantApp->>KhaltiSDK: InitiatePaymentAsync(orderRequest)
    KhaltiSDK->>KhaltiAPI: POST /api/v2/epayment/initiate/ (Auth: Key SecretKey)
    KhaltiAPI-->>KhaltiSDK: 200 OK (pidx, payment_url)
    KhaltiSDK-->>MerchantApp: KhaltiInitiatePaymentResponse
    MerchantApp-->>Customer: HTTP 302 Redirect to payment_url

    Note over Customer,KhaltiAPI: 2. Customer Payment on Khalti
    Customer->>KhaltiAPI: Completes payment (Khalti Wallet / eBanking / Mobile Banking)

    Note over Customer,MerchantApp: 3. Browser Return (Untrusted)
    KhaltiAPI-->>Customer: Redirect to return_url?pidx=...&status=Completed&amount=...
    Customer->>MerchantApp: GET return_url with query parameters

    Note over MerchantApp,KhaltiAPI: 4. Authoritative Verification
    MerchantApp->>KhaltiSDK: VerifyPaymentAsync(pidx, expectedAmount, orderId)
    KhaltiSDK->>KhaltiAPI: POST /api/v2/epayment/lookup/ {"pidx": "..."}
    KhaltiAPI-->>KhaltiSDK: 200 OK (status: "Completed", total_amount: 10000, txn_id: "...")
    KhaltiSDK->>KhaltiSDK: Validate status == Completed & amount == expectedAmount
    KhaltiSDK-->>MerchantApp: KhaltiVerificationResult (IsSuccess = true)
    MerchantApp->>MerchantApp: Fulfill order & persist paid status
    MerchantApp-->>Customer: Display Order Confirmation Page
```

---

## 2. Browser Return URL vs Server Verification Rules

> [!CAUTION]
> The browser redirect to the merchant's `return_url` can be intercepted, spoofed, or replayed by malicious users.
> **Never treat return URL query parameters as proof of payment.**

1. **Query Parameters on Return**:
   - `pidx`: Identifier to query Khalti.
   - `status`: Tentative indicator only.
   - `transaction_id` or `tidx`: Provider transaction reference.
   - `amount`: Reported amount (in paisa).
   - `mobile`: Payer phone number.
   - `purchase_order_id`: Merchant correlation key.
2. **Server Lookup Rule**:
   - Merchant backend extracts `pidx`.
   - Calls `khaltiClient.VerifyPaymentAsync(...)`.
   - Compares Khalti's returned `total_amount` against the local database order amount.
   - Updates order only if status is strictly `Completed` and amounts match.

---

## 3. Ambiguous States & Timeout Recovery Flow

When a network timeout occurs during initiation or verification:

```mermaid
flowchart TD
    Start([Network Error or Timeout]) --> CheckPidx{Was pidx generated?}
    CheckPidx -- Yes --> CallLookup[Execute Lookup API: POST /api/v2/epayment/lookup/]
    CheckPidx -- No --> CheckOrderStore[Check Merchant Order Store]
    
    CallLookup --> StatusCheck{Lookup Status?}
    StatusCheck -- Completed --> MarkPaid[Fulfill Order & Save Transaction]
    StatusCheck -- Pending / Initiated --> WaitRetry[Schedule Verification Retry Job]
    StatusCheck -- Expired / Canceled --> AllowReinitiate[Mark Order Failed, Allow User to Re-try]
    StatusCheck -- Error / 404 --> FailSafe[Contact Khalti Support or Reinitiate Safely]

    CheckOrderStore -- Has Pidx --> CallLookup
    CheckOrderStore -- No Pidx Recorded --> ReinitiateSafe[Safe to Re-initiate New Session]
```

---

## 4. Merchant Refund Flow

```mermaid
sequenceDiagram
    actor Admin as Merchant Administrator
    participant MerchantApp as Merchant Backend
    participant KhaltiSDK as Khalti.PaymentSdk
    participant KhaltiAPI as Khalti API

    Admin->>MerchantApp: Request Refund (orderId, amount)
    MerchantApp->>KhaltiSDK: RefundPaymentAsync(transactionId, refundRequest)
    KhaltiSDK->>KhaltiAPI: POST /api/merchant-transaction/{id}/refund/ (Secret Key)
    KhaltiAPI-->>KhaltiSDK: 200 OK {"detail": "Transaction refund successful."}
    KhaltiSDK-->>MerchantApp: Success result
    MerchantApp->>MerchantApp: Record refund in merchant database
    MerchantApp-->>Admin: Display Refund Confirmed
```
