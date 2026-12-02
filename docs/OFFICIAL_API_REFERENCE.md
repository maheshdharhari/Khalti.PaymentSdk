# Khalti Official API Reference

This document provides technical reference for the official Khalti endpoints, headers, payload models, and response formats supported by the SDK.

---

## 1. Authentication

Every merchant-authenticated request requires the **Secret Key** in the `Authorization` header:

```http
Authorization: Key <SECRET_KEY>
Content-Type: application/json
```

* Sandbox keys start with `test_secret_key_...`
* Production keys start with `live_secret_key_...`
* Public Bank list endpoints do not require authorization headers.

---

## 2. KPG-2 Web Checkout

### 2.1 Payment Initiation
* **Endpoint:** `POST /api/v2/epayment/initiate/`
* **Base URLs:**
  * Sandbox: `https://dev.khalti.com`
  * Production: `https://khalti.com`
* **Headers:**
  * `Authorization: Key <SECRET_KEY>`
  * `Content-Type: application/json`

#### Request Payload
```json
{
  "return_url": "https://example.com/payment/callback",
  "website_url": "https://example.com/",
  "amount": 10000,
  "purchase_order_id": "ORDER-1001",
  "purchase_order_name": "Premium Order",
  "customer_info": {
    "name": "Ram Bahadur",
    "email": "ram@example.com",
    "phone": "9800000001"
  },
  "amount_breakdown": [
    {
      "label": "Mark Price",
      "amount": 9000
    },
    {
      "label": "VAT",
      "amount": 1000
    }
  ],
  "product_details": [
    {
      "identity": "SKU-990",
      "name": "Premium Plan",
      "total_price": 10000,
      "quantity": 1,
      "unit_price": 10000
    }
  ]
}
```

* `amount` must be in **paisa** (Rs 1 = 100 paisa).
* The sum of `amount_breakdown` amounts must equal `amount`.

#### Success Response (`200 OK`)
```json
{
  "pidx": "kpg2_xyz123...",
  "payment_url": "https://pay.khalti.com/?pidx=kpg2_xyz123...",
  "expires_at": "2026-10-27T10:45:00Z",
  "expires_in": 10800
}
```

---

### 2.2 Payment Lookup / Verification
* **Endpoint:** `POST /api/v2/epayment/lookup/`
* **Method:** `POST`
* **Headers:** `Authorization: Key <SECRET_KEY>`

#### Request Payload
```json
{
  "pidx": "kpg2_xyz123..."
}
```

#### Success Response (`200 OK`)
```json
{
  "pidx": "kpg2_xyz123...",
  "total_amount": 10000,
  "status": "Completed",
  "transaction_id": "TXN_789456",
  "fee": 0,
  "refunded": false
}
```

#### Documented Status Values
* `Completed`: Transaction successfully paid.
* `Pending`: Transaction created or pending processing.
* `Initiated`: Checkout initiated by user.
* `Refunded`: Transaction refunded.
* `Partially Refunded`: Partial refund issued.
* `Expired`: Payment session expired without completion.
* `User canceled` / `Canceled`: Payment aborted by customer.

---

## 3. Merchant Refund API

* **Endpoint:** `POST /api/merchant-transaction/{transaction_id}/refund/`
* **Headers:** `Authorization: Key <SECRET_KEY>`
* **Parameters by Scenario:**
  * **Wallet Full Refund:** Empty JSON `{}`
  * **Wallet Partial Refund:** `{"amount": 5000}`
  * **Bank Full Refund:** `{"mobile": "9800000001"}`
  * **Bank Partial Refund:** `{"mobile": "9800000001", "amount": 5000}`

#### Success Response
```json
{
  "detail": "Transaction refund successful."
}
```

---

## 4. Merchant Transactions API

### 4.1 Transaction List
* **Endpoint:** `GET /api/v2/merchant-transaction/?page=1&page_size=20`
* **Headers:** `Authorization: Key <SECRET_KEY>`

#### Success Response
```json
{
  "total_pages": 5,
  "total_records": 100,
  "next": "https://khalti.com/api/v2/merchant-transaction/?page=2",
  "previous": null,
  "record_range": [1, 20],
  "current_page": 1,
  "records": [
    {
      "idx": "txn_idx_123",
      "amount": 10000,
      "fee_amount": 150,
      "created_on": "2026-10-27T10:00:00+05:45",
      "refunded": false,
      "can_refund": true,
      "user": {
        "idx": "usr_idx_1",
        "name": "Ram Bahadur",
        "mobile": "9800000001"
      }
    }
  ]
}
```

### 4.2 Transaction Detail
* **Endpoint:** `GET /api/v2/merchant-transaction/{idx}/`
* **Headers:** `Authorization: Key <SECRET_KEY>`

---

## 5. Partner Bank List API

* **Endpoint:** `GET /api/v5/bank/?payment_type={ebanking|mobilecheckout}`
* **Authorization:** None required (Public API)

#### Success Response
```json
{
  "total_pages": 1,
  "total_records": 15,
  "next": null,
  "previous": null,
  "record_range": [1, 15],
  "current_page": 1,
  "records": [
    {
      "idx": "UZmPqTDkdhKmukdZe2gVWZ",
      "name": "Agricultural Development Bank Limited",
      "short_name": "ADBL",
      "logo": "https://khalti-static.s3.ap-south-1.amazonaws.com/media/bank-logo/adbl.png",
      "swift_code": "ADBLNPKA",
      "has_cardpayment": false,
      "address": "Singhadurbar, Kathmandu",
      "has_ebanking": true,
      "has_mobile_checkout": true,
      "has_direct_withdraw": true
    }
  ]
}
```

---

## 6. Legacy v2 Verification API

* **Endpoint:** `POST /api/v2/payment/verify/`
* **Headers:** `Authorization: Key <SECRET_KEY>`
* **Payload:**
```json
{
  "token": "QUao9cqFzxPgvWJNi9aKac",
  "amount": 10000
}
```
* **Success Response:**
```json
{
  "idx": "8xmeJnNXfoVjCvGcZiiGe7",
  "type": { "idx": "e476BL6jt9kgagEmsakyTL", "name": "Wallet payment" },
  "state": { "idx": "DhvMj9hdRufLqkP8ZY4d8g", "name": "Completed", "template": "is complete" },
  "amount": 10000,
  "fee_amount": 30,
  "refunded": false,
  "created_on": "2026-10-27T10:00:00+05:45",
  "user": { "idx": "cCaPkRPQGn5D8StkiqqMJg", "name": "Test User", "mobile": "9800000001" },
  "merchant": { "idx": "UM75Gm2gWmZvA4TPwkwZye", "name": "Merchant Name", "mobile": "merchant@example.com" }
}
```
