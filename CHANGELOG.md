# Changelog

All notable changes to `Khalti.PaymentSdk` will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- **Static Documentation Site**: Added static documentation site in `docs/` (`docs/index.html`, `docs/styles.css`).

## [1.1.1] - 2026-10-28

### Added & Fixed
- **KhaltiEnvironment Live Alias**: Added `Live = Production` alias to `KhaltiEnvironment` enum to support both `"Live"` and `"Production"` configuration strings.
- **Logging Alignment**: Updated informational request start logging in `KhaltiLoggingDelegatingHandler` to match standard diagnostic formatting.

## [1.1.0] - 2026-10-27

### Added
- **Core Resilience & Idempotency Engine**:
  - `IKhaltiIdempotencyStore` abstraction and thread-safe `InMemoryKhaltiIdempotencyStore` for deduplicating repeated redirects or concurrent callbacks.
  - `RecoverTransactionAsync` in `IKhaltiPaymentClient`: Automatically reconciles ambiguous transactions after network dropouts without risking double fulfillment.
  - `KhaltiRecoveryResult` model with clear actionable guidance (`CanRetrySafely`, `IsAmbiguous`, `IsPaid`).
- **Security & Diagnostic Logging**:
  - `KhaltiSanitizer`: High-performance regex sanitization of Authorization headers, JSON secret keys, and sensitive query string parameters.
  - `KhaltiLoggingDelegatingHandler`: Outbound HTTP delegating handler tracking request duration via `Stopwatch` and writing sanitized trace logs.
- **ASP.NET Core Enhancements**:
  - `KhaltiPaymentRedirectResult`: Action and Minimal API result generating HTTP 303 See Other and auto-submitting HTML redirect with graceful fallback.
  - `MapKhaltiPaymentEndpoints`: Complete Minimal API RouteGroupBuilder suite (`/initiate`, `/checkout`, `/callback`, `/lookup/{pidx}`, `/banks`, `/refund`) with integrated idempotency checking and OpenAPI documentation metadata.
- **Expanded Test Suite**:
  - Unit tests for `KhaltiSanitizer`, `KhaltiIdempotencyStore`, `KhaltiRecoveryTests`, `KhaltiPaymentRedirectResultTests`, and route group idempotency deduplication (146 total passing test runs).

## [1.0.0] - 2026-10-27

### Added
- Initial release of `Khalti.PaymentSdk`, `Khalti.PaymentSdk.AspNetCore`, and `Khalti.PaymentSdk.Legacy`.
- KPG-2 payment initiation, lookup, refund, merchant reporting, and partner bank discovery.
