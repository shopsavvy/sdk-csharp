# Changelog

All notable changes to this project are documented in this file. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## 1.6.0 - 2026-11-17

### Added
- `ShopSavvyApiException` (and every subclass) now exposes `Code`, `Action`, `DocsUrl`, `RequestId`, `StatusCode` and `RetryAfterSeconds` (parsed from the `Retry-After` header), read from the API's `error_detail` and `meta.request_id`.
- `ShopSavvyCreditsExhaustedException`, thrown for `ERR_CREDITS_EXHAUSTED`. It is not a `ShopSavvyRateLimitException`.
- README section "Errors, rate limits and credits".

### Changed
- Behavioral change: an HTTP 429 with `ERR_CREDITS_EXHAUSTED` is no longer reported as `ShopSavvyRateLimitException`; it is a `ShopSavvyCreditsExhaustedException`. Code that retried on `ShopSavvyRateLimitException` no longer retries when credits are used up. A 429 without a code still throws `ShopSavvyRateLimitException`.
- README quick start reads the key from `SHOPSAVVY_API_KEY` and prints the cheapest offer for a real barcode; removed the "sign up" and "comprehensive" wording.

## 1.5.0 - 2026-11-09

### Added
- `in_store_prices` (user-collected receipt prices) on current offers and batch results.

## 1.4.0 - 2026-09-27

### Fixed
- `GetPriceHistoryAsync` returns products, each with offers carrying history.
- Schedule, list and unschedule send query parameters to `/products/scheduled` and match its real responses.
- `ProductWithOffers` carries every product field the offers endpoint sends.

## 1.2.0 - 2026-07-19

### Changed
- Product score uses the 0-1 scale with a free-form aspects map.

## 1.1.0 - 2026-04-01

### Added
- Deals and reviews endpoints, expanded product types, batch lookup and webhook management methods.
