# Khalti Payment SDK — Security Requirements & Best Practices

This document outlines mandatory security protocols, credential hygiene, and data handling requirements for integrating Khalti payments in .NET applications.

---

## 1. Secret Key Management

* **Never Hardcode Secrets**: Store `SecretKey` and `PublicKey` in environment variables, Azure Key Vault, AWS Secrets Manager, or user secrets during development.
* **Never Expose Secret Key to Client-Side**: Secret keys (`live_secret_key_...` or `test_secret_key_...`) grant full merchant administrative access (including initiating refunds). They must never appear in HTML, JavaScript, client bundles, or mobile app binaries.
* **Public Key Usage**: Public keys (`live_public_key_...`) may be used in client-side widgets or mobile SDKs where explicitly required by Khalti.
* **Logging Redaction**: The SDK logs operational events (endpoint, status code, response duration) using `ILogger<T>`, but strips and masks `Authorization` headers, OTPs, and sensitive payload tokens.

---

## 2. Server-to-Server Verification

* **Mandatory Lookup**: Any payment received via a browser callback must be verified server-to-server with `POST /api/v2/epayment/lookup/`.
* **Amount Cross-Checking**: The server must verify that:
  $$\text{Khalti returned } total\_amount == \text{Merchant expected } order\_amount$$
  A mismatch must immediately abort fulfillment and raise a security alert (potential parameter tampering).
* **Order Correlation**: The server must verify that `purchase_order_id` in the verification response matches the exact merchant order being paid.

---

## 3. Idempotency & Duplicate Fulfillment

* **Duplicate Webhook / Callback Prevention**: Browsers or users may reload return URLs multiple times. The merchant application must maintain idempotent transaction states:
  * Check whether the order is already in `Paid` / `Completed` status before processing fulfillment.
  * Store the unique Khalti `transaction_id` and ensure database unique index constraints prevent duplicate order fulfillment.
* **Timeout Handling**: Do not initiate duplicate payment transactions for the same order without verifying if a previous payment session (`pidx`) succeeded.

---

## 4. HTTPS & TLS Enforcement

* All outbound requests to Khalti sandbox (`dev.khalti.com`) and production (`khalti.com`) are strictly over **HTTPS** (TLS 1.2+).
* Unencrypted HTTP endpoints are prohibited and rejected by the SDK.
