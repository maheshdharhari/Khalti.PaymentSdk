# Khalti Payment SDK — Unsupported or Unverified Features

This document details Khalti features that are outside the scope of the backend .NET SDK, approval-gated, or lack publicly verifiable API contracts.

---

## 1. Native Mobile UI Views
* **Status:** `NOT_APPLICABLE`
* **Reasoning:** Khalti provides native Android (Kotlin), iOS (Swift), and Flutter SDKs for rendering in-app UI widgets on mobile operating systems.
* **SDK Relationship:** The .NET SDK operates as the backend API server. When a mobile app initiates or confirms a transaction, the mobile app forwards the transaction `pidx` to its .NET backend, which calls `khaltiClient.VerifyPaymentAsync(...)`.

---

## 2. White-Label / Direct DIY Banking API
* **Status:** `REQUIRES_OFFICIAL_APPROVAL` / `BLOCKED_BY_MISSING_DOCUMENTATION`
* **Reasoning:** Direct banking APIs where merchants host custom bank authentication without Khalti's hosted redirect checkout are reserved for specialized enterprise merchants under bilateral agreements and NDA.
* **Supported Alternative:** The public Bank List API (`GET /api/v5/bank/`) is fully implemented to query active partner banks. The standard KPG-2 Web Checkout flow natively offers all participating banks.

---

## 3. Recurring Payments & Saved Cards (Card Vaulting)
* **Status:** `BLOCKED_BY_MISSING_DOCUMENTATION`
* **Reasoning:** Khalti documentation does not publish a standardized public recurring billing / card tokenization API for general merchants.
* **Recommendation:** Subscriptions can be modeled at the merchant application level by initiating individual KPG-2 payment sessions per billing cycle.

---

## 4. Wallet Balance & Customer Wallet Management
* **Status:** `REQUIRES_OFFICIAL_APPROVAL`
* **Reasoning:** Programmatic querying of third-party user wallet balances or initiating automatic debits from arbitrary wallets is not exposed on public merchant APIs.
