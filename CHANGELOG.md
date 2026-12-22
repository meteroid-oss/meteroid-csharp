# Changelog

## [2.8.0](https://github.com/meteroid-oss/meteroid-csharp/compare/v2.7.0...v2.8.0) (2026-12-22)


### Bug Fixes

* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#59](https://github.com/meteroid-oss/meteroid-csharp/issues/59)) ([18d4aba](https://github.com/meteroid-oss/meteroid-csharp/commit/18d4aba3eb21c46f8ce8fc62c0d68e5192c21a56))

## [2.7.0](https://github.com/meteroid-oss/meteroid-csharp/compare/v2.6.0...v2.7.0) (2026-12-20)


### Features

* **api:** add `GET /api/v2/customers/{id_or_external_id}/payment-method-options`, `POST /api/v2/customers/{id_or_external_id}/payment-method-setups` ([984743b](https://github.com/meteroid-oss/meteroid-csharp/commit/984743bc65c4f569404b2280954698146ba7b3fe))
* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#57](https://github.com/meteroid-oss/meteroid-csharp/issues/57)) ([984743b](https://github.com/meteroid-oss/meteroid-csharp/commit/984743bc65c4f569404b2280954698146ba7b3fe))

## [2.6.0](https://github.com/meteroid-oss/meteroid-csharp/compare/v2.5.0...v2.6.0) (2026-12-17)


### Features

* **api:** update `POST /api/v2/customers/{id_or_external_id}/portal-token` ([31851a7](https://github.com/meteroid-oss/meteroid-csharp/commit/31851a7d09c2a59820de5c7f4061a8d5d0e26424))
* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#55](https://github.com/meteroid-oss/meteroid-csharp/issues/55)) ([31851a7](https://github.com/meteroid-oss/meteroid-csharp/commit/31851a7d09c2a59820de5c7f4061a8d5d0e26424))

## [2.5.0](https://github.com/meteroid-oss/meteroid-csharp/compare/v2.4.0...v2.5.0) (2026-12-17)


### ⚠ BREAKING CHANGES

* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#53](https://github.com/meteroid-oss/meteroid-csharp/issues/53))
* **api:** `GET /api/v2/webhooks/events`: added `#/components/schemas/InvoiceMarkedUncollectibleEvent` to the `data/items/` response property `oneOf` list for the response status `200`
* **api:** `GET /api/v2/webhooks/events/{id}`: added `#/components/schemas/InvoiceMarkedUncollectibleEvent` to the response body `oneOf` list for the response status `200`

### Features

* **api:** `GET /api/v2/webhooks/events/{id}`: added `#/components/schemas/InvoiceMarkedUncollectibleEvent` to the response body `oneOf` list for the response status `200` ([086b0be](https://github.com/meteroid-oss/meteroid-csharp/commit/086b0be1e984dfc7ae24f8071b44241d1c9ed946))
* **api:** `GET /api/v2/webhooks/events`: added `#/components/schemas/InvoiceMarkedUncollectibleEvent` to the `data/items/` response property `oneOf` list for the response status `200` ([086b0be](https://github.com/meteroid-oss/meteroid-csharp/commit/086b0be1e984dfc7ae24f8071b44241d1c9ed946))
* **api:** update `GET /api/v2/webhooks/endpoints`, `GET /api/v2/webhooks/endpoints/{id}`, `GET /api/v2/webhooks/events`, `GET /api/v2/webhooks/events/{id}`, `PATCH /api/v2/webhooks/endpoints/{id}` and 3 more ([086b0be](https://github.com/meteroid-oss/meteroid-csharp/commit/086b0be1e984dfc7ae24f8071b44241d1c9ed946))
* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#53](https://github.com/meteroid-oss/meteroid-csharp/issues/53)) ([086b0be](https://github.com/meteroid-oss/meteroid-csharp/commit/086b0be1e984dfc7ae24f8071b44241d1c9ed946))

## [2.4.0](https://github.com/meteroid-oss/meteroid-csharp/compare/v2.3.0...v2.4.0) (2026-12-17)


### ⚠ BREAKING CHANGES

* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#51](https://github.com/meteroid-oss/meteroid-csharp/issues/51))
* **api:** `DELETE /api/v2/subscriptions/{id_or_external_id}/schedule/{id}`: api path removed without deprecation
* **api:** `GET /api/v2/subscriptions/{id_or_external_id}/phases`: api path removed without deprecation
* **api:** `GET /api/v2/subscriptions/{id_or_external_id}/schedule`: api path removed without deprecation
* **api:** `POST /api/v2/licenses/{id}/offline`: api path removed without deprecation
* **api:** `POST /api/v2/subscriptions/{id_or_external_id}/phases`: api path removed without deprecation
* **api:** `POST /api/v2/subscriptions/{id_or_external_id}/phases/preview`: api path removed without deprecation

### Features

* **api:** `DELETE /api/v2/subscriptions/{id_or_external_id}/schedule/{id}`: api path removed without deprecation ([a806681](https://github.com/meteroid-oss/meteroid-csharp/commit/a8066815eb1e0ab442bf035c075632bd1587706a))
* **api:** `GET /api/v2/subscriptions/{id_or_external_id}/phases`: api path removed without deprecation ([a806681](https://github.com/meteroid-oss/meteroid-csharp/commit/a8066815eb1e0ab442bf035c075632bd1587706a))
* **api:** `GET /api/v2/subscriptions/{id_or_external_id}/schedule`: api path removed without deprecation ([a806681](https://github.com/meteroid-oss/meteroid-csharp/commit/a8066815eb1e0ab442bf035c075632bd1587706a))
* **api:** `POST /api/v2/licenses/{id}/offline`: api path removed without deprecation ([a806681](https://github.com/meteroid-oss/meteroid-csharp/commit/a8066815eb1e0ab442bf035c075632bd1587706a))
* **api:** `POST /api/v2/subscriptions/{id_or_external_id}/phases/preview`: api path removed without deprecation ([a806681](https://github.com/meteroid-oss/meteroid-csharp/commit/a8066815eb1e0ab442bf035c075632bd1587706a))
* **api:** `POST /api/v2/subscriptions/{id_or_external_id}/phases`: api path removed without deprecation ([a806681](https://github.com/meteroid-oss/meteroid-csharp/commit/a8066815eb1e0ab442bf035c075632bd1587706a))
* **api:** add `DELETE /api/v2/subscriptions/{id_or_external_id}/scheduled-changes/{id}`, `GET /api/v2/subscriptions/{id_or_external_id}/scheduled-changes`, `GET /api/v2/subscriptions/{id_or_external_id}/timeline`, `POST /api/v2/licenses/{id}/sign-offline`, `POST /api/v2/subscriptions/{id_or_external_id}/timeline` and 1 more ([a806681](https://github.com/meteroid-oss/meteroid-csharp/commit/a8066815eb1e0ab442bf035c075632bd1587706a))
* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#51](https://github.com/meteroid-oss/meteroid-csharp/issues/51)) ([a806681](https://github.com/meteroid-oss/meteroid-csharp/commit/a8066815eb1e0ab442bf035c075632bd1587706a))
* **api:** update the API definitions ([a806681](https://github.com/meteroid-oss/meteroid-csharp/commit/a8066815eb1e0ab442bf035c075632bd1587706a))

## [2.3.0](https://github.com/meteroid-oss/meteroid-csharp/compare/v2.2.0...v2.3.0) (2026-12-13)


### Bug Fixes

* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#49](https://github.com/meteroid-oss/meteroid-csharp/issues/49)) ([d58b181](https://github.com/meteroid-oss/meteroid-csharp/commit/d58b181fe95965051637384efa70938eef58437d))

## [2.2.0](https://github.com/meteroid-oss/meteroid-csharp/compare/v2.1.0...v2.2.0) (2026-12-11)


### ⚠ BREAKING CHANGES

* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#47](https://github.com/meteroid-oss/meteroid-csharp/issues/47))
* **api:** `GET /api/v2/metrics`: removed the required property `data/items/counts_money` from the response with the `200` status
* **api:** `GET /api/v2/metrics/{id_or_code}`: removed the required property `counts_money` from the response with the `200` status
* **api:** `GET /api/v2/pricing-pages/{family}`: removed the required property `cards/items/price/levels/counts_money` from the response with the `200` status
* **api:** `GET /api/v2/webhooks/events`: added `#/components/schemas/InvoiceFinalizeFailedEvent` to the `data/items/` response property `oneOf` list for the response status `200`
* **api:** `GET /api/v2/webhooks/events`: removed the required property `data/items/oneOf[#/components/schemas/MetricArchivedEvent]/data/counts_money` from the response with the `200` status
* **api:** `GET /api/v2/webhooks/events`: removed the required property `data/items/oneOf[#/components/schemas/MetricCreatedEvent]/data/counts_money` from the response with the `200` status
* **api:** `GET /api/v2/webhooks/events`: removed the required property `data/items/oneOf[#/components/schemas/MetricUpdatedEvent]/data/counts_money` from the response with the `200` status
* **api:** `GET /api/v2/webhooks/events/{id}`: added `#/components/schemas/InvoiceFinalizeFailedEvent` to the response body `oneOf` list for the response status `200`
* **api:** `GET /api/v2/webhooks/events/{id}`: removed the required property `oneOf[#/components/schemas/MetricArchivedEvent]/data/counts_money` from the response with the `200` status
* **api:** `GET /api/v2/webhooks/events/{id}`: removed the required property `oneOf[#/components/schemas/MetricCreatedEvent]/data/counts_money` from the response with the `200` status
* **api:** 8 more breaking changes

### Features

* **api:** `GET /api/v2/metrics/{id_or_code}`: removed the required property `counts_money` from the response with the `200` status ([6201ca8](https://github.com/meteroid-oss/meteroid-csharp/commit/6201ca896693e14c7edbbd963a9226bb153de951))
* **api:** `GET /api/v2/metrics`: removed the required property `data/items/counts_money` from the response with the `200` status ([6201ca8](https://github.com/meteroid-oss/meteroid-csharp/commit/6201ca896693e14c7edbbd963a9226bb153de951))
* **api:** `GET /api/v2/pricing-pages/{family}`: removed the required property `cards/items/price/levels/counts_money` from the response with the `200` status ([6201ca8](https://github.com/meteroid-oss/meteroid-csharp/commit/6201ca896693e14c7edbbd963a9226bb153de951))
* **api:** `GET /api/v2/webhooks/events/{id}`: added `#/components/schemas/InvoiceFinalizeFailedEvent` to the response body `oneOf` list for the response status `200` ([6201ca8](https://github.com/meteroid-oss/meteroid-csharp/commit/6201ca896693e14c7edbbd963a9226bb153de951))
* **api:** `GET /api/v2/webhooks/events/{id}`: removed the required property `oneOf[#/components/schemas/MetricArchivedEvent]/data/counts_money` from the response with the `200` status ([6201ca8](https://github.com/meteroid-oss/meteroid-csharp/commit/6201ca896693e14c7edbbd963a9226bb153de951))
* **api:** `GET /api/v2/webhooks/events/{id}`: removed the required property `oneOf[#/components/schemas/MetricCreatedEvent]/data/counts_money` from the response with the `200` status ([6201ca8](https://github.com/meteroid-oss/meteroid-csharp/commit/6201ca896693e14c7edbbd963a9226bb153de951))
* **api:** `GET /api/v2/webhooks/events`: added `#/components/schemas/InvoiceFinalizeFailedEvent` to the `data/items/` response property `oneOf` list for the response status `200` ([6201ca8](https://github.com/meteroid-oss/meteroid-csharp/commit/6201ca896693e14c7edbbd963a9226bb153de951))
* **api:** `GET /api/v2/webhooks/events`: removed the required property `data/items/oneOf[#/components/schemas/MetricArchivedEvent]/data/counts_money` from the response with the `200` status ([6201ca8](https://github.com/meteroid-oss/meteroid-csharp/commit/6201ca896693e14c7edbbd963a9226bb153de951))
* **api:** `GET /api/v2/webhooks/events`: removed the required property `data/items/oneOf[#/components/schemas/MetricCreatedEvent]/data/counts_money` from the response with the `200` status ([6201ca8](https://github.com/meteroid-oss/meteroid-csharp/commit/6201ca896693e14c7edbbd963a9226bb153de951))
* **api:** `GET /api/v2/webhooks/events`: removed the required property `data/items/oneOf[#/components/schemas/MetricUpdatedEvent]/data/counts_money` from the response with the `200` status ([6201ca8](https://github.com/meteroid-oss/meteroid-csharp/commit/6201ca896693e14c7edbbd963a9226bb153de951))
* **api:** 8 more breaking changes ([6201ca8](https://github.com/meteroid-oss/meteroid-csharp/commit/6201ca896693e14c7edbbd963a9226bb153de951))
* **api:** update `GET /api/v2/credit-notes`, `GET /api/v2/credit-notes/{id}`, `GET /api/v2/invoices`, `GET /api/v2/invoices/{id}`, `GET /api/v2/metrics` and 55 more ([6201ca8](https://github.com/meteroid-oss/meteroid-csharp/commit/6201ca896693e14c7edbbd963a9226bb153de951))
* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#47](https://github.com/meteroid-oss/meteroid-csharp/issues/47)) ([6201ca8](https://github.com/meteroid-oss/meteroid-csharp/commit/6201ca896693e14c7edbbd963a9226bb153de951))

## [2.1.0](https://github.com/meteroid-oss/meteroid-csharp/compare/v2.0.0...v2.1.0) (2026-12-11)


### ⚠ BREAKING CHANGES

* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#45](https://github.com/meteroid-oss/meteroid-csharp/issues/45))
* **api:** `POST webhook:metric.archived`: added the new required request property `data/counts_money`
* **api:** `POST webhook:metric.created`: added the new required request property `data/counts_money`
* **api:** `POST webhook:metric.updated`: added the new required request property `data/counts_money`

### Features

* **api:** `POST webhook:metric.archived`: added the new required request property `data/counts_money` ([11d0e23](https://github.com/meteroid-oss/meteroid-csharp/commit/11d0e23a7cdd4eea23f5d3753851e5950f312069))
* **api:** `POST webhook:metric.created`: added the new required request property `data/counts_money` ([11d0e23](https://github.com/meteroid-oss/meteroid-csharp/commit/11d0e23a7cdd4eea23f5d3753851e5950f312069))
* **api:** `POST webhook:metric.updated`: added the new required request property `data/counts_money` ([11d0e23](https://github.com/meteroid-oss/meteroid-csharp/commit/11d0e23a7cdd4eea23f5d3753851e5950f312069))
* **api:** add `DELETE /api/v2/customers/{id_or_external_id}/payment-methods/{id}` ([11d0e23](https://github.com/meteroid-oss/meteroid-csharp/commit/11d0e23a7cdd4eea23f5d3753851e5950f312069))
* **api:** update `DELETE /api/v2/plans/{id_or_code}/draft/term`, `DELETE /api/v2/subscriptions/{id_or_external_id}/schedule/{id}`, `GET /api/v2/coupons`, `GET /api/v2/coupons/{id_or_code}`, `GET /api/v2/metrics` and 112 more ([11d0e23](https://github.com/meteroid-oss/meteroid-csharp/commit/11d0e23a7cdd4eea23f5d3753851e5950f312069))
* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#45](https://github.com/meteroid-oss/meteroid-csharp/issues/45)) ([11d0e23](https://github.com/meteroid-oss/meteroid-csharp/commit/11d0e23a7cdd4eea23f5d3753851e5950f312069))

## [2.0.0](https://github.com/meteroid-oss/meteroid-csharp/compare/v1.1.0...v2.0.0) (2026-12-09)


### ⚠ BREAKING CHANGES

* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#42](https://github.com/meteroid-oss/meteroid-csharp/issues/42))
* **api:** `POST webhook:invoice.accounting_pdf_generated`: added the new required request property `data/auto_collection`
* **api:** `POST webhook:invoice.closed`: added the new required request property `data/auto_collection`
* **api:** `POST webhook:invoice.consolidated`: added the new required request property `data/auto_collection`
* **api:** `POST webhook:invoice.created`: added the new required request property `data/auto_collection`
* **api:** `POST webhook:invoice.finalized`: added the new required request property `data/auto_collection`
* **api:** `POST webhook:invoice.paid`: added the new required request property `data/auto_collection`
* **api:** `POST webhook:invoice.voided`: added the new required request property `data/auto_collection`

### Features

* **api:** `POST webhook:invoice.accounting_pdf_generated`: added the new required request property `data/auto_collection` ([71d463a](https://github.com/meteroid-oss/meteroid-csharp/commit/71d463ac32c23c8c03e49ce3f9bc25848c3f31bc))
* **api:** `POST webhook:invoice.closed`: added the new required request property `data/auto_collection` ([71d463a](https://github.com/meteroid-oss/meteroid-csharp/commit/71d463ac32c23c8c03e49ce3f9bc25848c3f31bc))
* **api:** `POST webhook:invoice.consolidated`: added the new required request property `data/auto_collection` ([71d463a](https://github.com/meteroid-oss/meteroid-csharp/commit/71d463ac32c23c8c03e49ce3f9bc25848c3f31bc))
* **api:** `POST webhook:invoice.created`: added the new required request property `data/auto_collection` ([71d463a](https://github.com/meteroid-oss/meteroid-csharp/commit/71d463ac32c23c8c03e49ce3f9bc25848c3f31bc))
* **api:** `POST webhook:invoice.finalized`: added the new required request property `data/auto_collection` ([71d463a](https://github.com/meteroid-oss/meteroid-csharp/commit/71d463ac32c23c8c03e49ce3f9bc25848c3f31bc))
* **api:** `POST webhook:invoice.paid`: added the new required request property `data/auto_collection` ([71d463a](https://github.com/meteroid-oss/meteroid-csharp/commit/71d463ac32c23c8c03e49ce3f9bc25848c3f31bc))
* **api:** `POST webhook:invoice.voided`: added the new required request property `data/auto_collection` ([71d463a](https://github.com/meteroid-oss/meteroid-csharp/commit/71d463ac32c23c8c03e49ce3f9bc25848c3f31bc))
* **api:** add `GET /api/v2/dunning-policy`, `GET /api/v2/tenant`, `PATCH /api/v2/dunning-policy`, `PATCH /api/v2/tenant`, `POST /api/v2/credit-notes/{id}/finalize` and 1 more ([71d463a](https://github.com/meteroid-oss/meteroid-csharp/commit/71d463ac32c23c8c03e49ce3f9bc25848c3f31bc))
* **api:** update `GET /api/v2/credit-notes`, `GET /api/v2/credit-notes/{id}`, `GET /api/v2/invoices`, `GET /api/v2/invoices/{id}`, `GET /api/v2/pricing-pages/{family}` and 58 more ([71d463a](https://github.com/meteroid-oss/meteroid-csharp/commit/71d463ac32c23c8c03e49ce3f9bc25848c3f31bc))
* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#42](https://github.com/meteroid-oss/meteroid-csharp/issues/42)) ([71d463a](https://github.com/meteroid-oss/meteroid-csharp/commit/71d463ac32c23c8c03e49ce3f9bc25848c3f31bc))

## [1.1.0](https://github.com/meteroid-oss/meteroid-csharp/compare/v1.0.0...v1.1.0) (2026-12-08)


### Features

* **api:** add `DELETE /api/v2/plans/{id_or_code}/entitlements/{id}`, `GET /api/v2/plans/{id_or_code}/entitlements`, `GET /api/v2/plans/{id_or_code}/entitlements/{id}`, `PATCH /api/v2/plans/{id_or_code}/entitlements/{id}`, `POST /api/v2/events/litellm` and 2 more ([fa40a9a](https://github.com/meteroid-oss/meteroid-csharp/commit/fa40a9aca612c813a84679f934c68971a9db7a8e))
* **api:** update `GET /api/v2/coupons`, `GET /api/v2/coupons/{id_or_code}`, `GET /api/v2/pricing-pages/{family}`, `GET /api/v2/test_clock`, `GET /api/v2/webhooks/events` and 12 more ([fa40a9a](https://github.com/meteroid-oss/meteroid-csharp/commit/fa40a9aca612c813a84679f934c68971a9db7a8e))
* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#40](https://github.com/meteroid-oss/meteroid-csharp/issues/40)) ([fa40a9a](https://github.com/meteroid-oss/meteroid-csharp/commit/fa40a9aca612c813a84679f934c68971a9db7a8e))

## [1.0.0](https://github.com/meteroid-oss/meteroid-csharp/compare/v0.32.0...v1.0.0) (2026-12-07)


### ⚠ BREAKING CHANGES

* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#36](https://github.com/meteroid-oss/meteroid-csharp/issues/36))
* **api:** `DELETE /api/v1/connected-accounts/{id}`: api path removed without deprecation
* **api:** `DELETE /api/v1/credit-units/{id}/prices/{currency}`: api path removed without deprecation
* **api:** `DELETE /api/v1/custom-property-definitions/{id}`: api path removed without deprecation
* **api:** `DELETE /api/v1/customers/{id_or_alias}`: api path removed without deprecation
* **api:** `DELETE /api/v1/entitlements/{entitlement_id}`: api path removed without deprecation
* **api:** `DELETE /api/v1/oauth-apps/{id}`: api path removed without deprecation
* **api:** `DELETE /api/v1/plans/versions/{plan_version_id}/minimum`: api path removed without deprecation
* **api:** `DELETE /api/v1/webhooks/endpoints/{endpoint_id}`: api path removed without deprecation
* **api:** `GET /api/v1/addons`: api path removed without deprecation
* **api:** `GET /api/v1/addons/{addon_id}`: api path removed without deprecation
* **api:** 90 more breaking changes

### Features

* **api:** `DELETE /api/v1/connected-accounts/{id}`: api path removed without deprecation ([233ca44](https://github.com/meteroid-oss/meteroid-csharp/commit/233ca44e6de637f5b10302a65a5dadf88dfeff42))
* **api:** `DELETE /api/v1/credit-units/{id}/prices/{currency}`: api path removed without deprecation ([233ca44](https://github.com/meteroid-oss/meteroid-csharp/commit/233ca44e6de637f5b10302a65a5dadf88dfeff42))
* **api:** `DELETE /api/v1/custom-property-definitions/{id}`: api path removed without deprecation ([233ca44](https://github.com/meteroid-oss/meteroid-csharp/commit/233ca44e6de637f5b10302a65a5dadf88dfeff42))
* **api:** `DELETE /api/v1/customers/{id_or_alias}`: api path removed without deprecation ([233ca44](https://github.com/meteroid-oss/meteroid-csharp/commit/233ca44e6de637f5b10302a65a5dadf88dfeff42))
* **api:** `DELETE /api/v1/entitlements/{entitlement_id}`: api path removed without deprecation ([233ca44](https://github.com/meteroid-oss/meteroid-csharp/commit/233ca44e6de637f5b10302a65a5dadf88dfeff42))
* **api:** `DELETE /api/v1/oauth-apps/{id}`: api path removed without deprecation ([233ca44](https://github.com/meteroid-oss/meteroid-csharp/commit/233ca44e6de637f5b10302a65a5dadf88dfeff42))
* **api:** `DELETE /api/v1/plans/versions/{plan_version_id}/minimum`: api path removed without deprecation ([233ca44](https://github.com/meteroid-oss/meteroid-csharp/commit/233ca44e6de637f5b10302a65a5dadf88dfeff42))
* **api:** `DELETE /api/v1/webhooks/endpoints/{endpoint_id}`: api path removed without deprecation ([233ca44](https://github.com/meteroid-oss/meteroid-csharp/commit/233ca44e6de637f5b10302a65a5dadf88dfeff42))
* **api:** `GET /api/v1/addons/{addon_id}`: api path removed without deprecation ([233ca44](https://github.com/meteroid-oss/meteroid-csharp/commit/233ca44e6de637f5b10302a65a5dadf88dfeff42))
* **api:** `GET /api/v1/addons`: api path removed without deprecation ([233ca44](https://github.com/meteroid-oss/meteroid-csharp/commit/233ca44e6de637f5b10302a65a5dadf88dfeff42))
* **api:** 90 more breaking changes ([233ca44](https://github.com/meteroid-oss/meteroid-csharp/commit/233ca44e6de637f5b10302a65a5dadf88dfeff42))
* **api:** update SDKs to Meteroid API v2 2026-12-04 ([#36](https://github.com/meteroid-oss/meteroid-csharp/issues/36)) ([233ca44](https://github.com/meteroid-oss/meteroid-csharp/commit/233ca44e6de637f5b10302a65a5dadf88dfeff42))
* **api:** update the API definitions ([233ca44](https://github.com/meteroid-oss/meteroid-csharp/commit/233ca44e6de637f5b10302a65a5dadf88dfeff42))

## [0.32.0](https://github.com/meteroid-oss/meteroid-csharp/compare/v0.31.8...v0.32.0) (2026-12-03)


### ⚠ BREAKING CHANGES

* **api:** update SDKs to meteroid 0.1.0 ([#33](https://github.com/meteroid-oss/meteroid-csharp/issues/33))
* **api:** `GET /api/v1/addons`: added `#/components/schemas/ResetPeriod, subschema #2` to the `data/items/entitlements/items/value/oneOf[#/components/schemas/MeteredEntitlementValue]/reset_period` response property `oneOf` list for the response status `200`
* **api:** `GET /api/v1/addons/{addon_id}`: added `#/components/schemas/ResetPeriod, subschema #2` to the `entitlements/items/value/oneOf[#/components/schemas/MeteredEntitlementValue]/reset_period` response property `oneOf` list for the response status `200`
* **api:** `GET /api/v1/customers/{id_or_alias}/budgets`: api path removed without deprecation
* **api:** `GET /api/v1/customers/{id_or_alias}/entitlements`: added `#/components/schemas/AppCountedEffectiveEntitlementValue, #/components/schemas/CreditBalanceEffectiveEntitlementValue, #/components/schemas/NotEntitledEffectiveEntitlementValue` to the `data/items/value` response property `oneOf` list for the response status `200`
* **api:** `GET /api/v1/entitlements/{entitlement_id}`: added `#/components/schemas/ResetPeriod, subschema #2` to the `value/oneOf[#/components/schemas/MeteredEntitlementValue]/reset_period` response property `oneOf` list for the response status `200`
* **api:** `GET /api/v1/features`: the response property `data/items/feature_type` became optional for the status `200`
* **api:** `GET /api/v1/features`: added `#/components/schemas/FeatureType, subschema #2` to the `data/items/feature_type` response property `oneOf` list for the response status `200`
* **api:** `GET /api/v1/features`: added `#/components/schemas/ResetPeriod, subschema #2` to the `data/items/entitlement/oneOf[#/components/schemas/Entitlement]/value/oneOf[#/components/schemas/MeteredEntitlementValue]/reset_period` response property `oneOf` list for the response status `200`
* **api:** `GET /api/v1/features/{id_or_code}`: the response property `feature_type` became optional for the status `200`
* **api:** `GET /api/v1/features/{id_or_code}`: added `#/components/schemas/FeatureType, subschema #2` to the `feature_type` response property `oneOf` list for the response status `200`
* **api:** 54 more breaking changes

### Features

* **api:** `GET /api/v1/addons/{addon_id}`: added `#/components/schemas/ResetPeriod, subschema [#2](https://github.com/meteroid-oss/meteroid-csharp/issues/2)` to the `entitlements/items/value/oneOf[#/components/schemas/MeteredEntitlementValue]/reset_period` response property `oneOf` list for the response status `200` ([7974e85](https://github.com/meteroid-oss/meteroid-csharp/commit/7974e85d6a2d7254059bec31031c5864b9dd9472))
* **api:** `GET /api/v1/addons`: added `#/components/schemas/ResetPeriod, subschema [#2](https://github.com/meteroid-oss/meteroid-csharp/issues/2)` to the `data/items/entitlements/items/value/oneOf[#/components/schemas/MeteredEntitlementValue]/reset_period` response property `oneOf` list for the response status `200` ([7974e85](https://github.com/meteroid-oss/meteroid-csharp/commit/7974e85d6a2d7254059bec31031c5864b9dd9472))
* **api:** `GET /api/v1/customers/{id_or_alias}/budgets`: api path removed without deprecation ([7974e85](https://github.com/meteroid-oss/meteroid-csharp/commit/7974e85d6a2d7254059bec31031c5864b9dd9472))
* **api:** `GET /api/v1/customers/{id_or_alias}/entitlements`: added `#/components/schemas/AppCountedEffectiveEntitlementValue, #/components/schemas/CreditBalanceEffectiveEntitlementValue, #/components/schemas/NotEntitledEffectiveEntitlementValue` to the `data/items/value` response property `oneOf` list for the response status `200` ([7974e85](https://github.com/meteroid-oss/meteroid-csharp/commit/7974e85d6a2d7254059bec31031c5864b9dd9472))
* **api:** `GET /api/v1/entitlements/{entitlement_id}`: added `#/components/schemas/ResetPeriod, subschema [#2](https://github.com/meteroid-oss/meteroid-csharp/issues/2)` to the `value/oneOf[#/components/schemas/MeteredEntitlementValue]/reset_period` response property `oneOf` list for the response status `200` ([7974e85](https://github.com/meteroid-oss/meteroid-csharp/commit/7974e85d6a2d7254059bec31031c5864b9dd9472))
* **api:** `GET /api/v1/features/{id_or_code}`: added `#/components/schemas/FeatureType, subschema [#2](https://github.com/meteroid-oss/meteroid-csharp/issues/2)` to the `feature_type` response property `oneOf` list for the response status `200` ([7974e85](https://github.com/meteroid-oss/meteroid-csharp/commit/7974e85d6a2d7254059bec31031c5864b9dd9472))
* **api:** `GET /api/v1/features/{id_or_code}`: the response property `feature_type` became optional for the status `200` ([7974e85](https://github.com/meteroid-oss/meteroid-csharp/commit/7974e85d6a2d7254059bec31031c5864b9dd9472))
* **api:** `GET /api/v1/features`: added `#/components/schemas/FeatureType, subschema [#2](https://github.com/meteroid-oss/meteroid-csharp/issues/2)` to the `data/items/feature_type` response property `oneOf` list for the response status `200` ([7974e85](https://github.com/meteroid-oss/meteroid-csharp/commit/7974e85d6a2d7254059bec31031c5864b9dd9472))
* **api:** `GET /api/v1/features`: added `#/components/schemas/ResetPeriod, subschema [#2](https://github.com/meteroid-oss/meteroid-csharp/issues/2)` to the `data/items/entitlement/oneOf[#/components/schemas/Entitlement]/value/oneOf[#/components/schemas/MeteredEntitlementValue]/reset_period` response property `oneOf` list for the response status `200` ([7974e85](https://github.com/meteroid-oss/meteroid-csharp/commit/7974e85d6a2d7254059bec31031c5864b9dd9472))
* **api:** `GET /api/v1/features`: the response property `data/items/feature_type` became optional for the status `200` ([7974e85](https://github.com/meteroid-oss/meteroid-csharp/commit/7974e85d6a2d7254059bec31031c5864b9dd9472))
* **api:** 54 more breaking changes ([7974e85](https://github.com/meteroid-oss/meteroid-csharp/commit/7974e85d6a2d7254059bec31031c5864b9dd9472))
* **api:** update `DELETE /api/v1/connected-accounts/{id}` and 6967 more ([7974e85](https://github.com/meteroid-oss/meteroid-csharp/commit/7974e85d6a2d7254059bec31031c5864b9dd9472))
* **api:** update SDKs to meteroid 0.1.0 ([#33](https://github.com/meteroid-oss/meteroid-csharp/issues/33)) ([7974e85](https://github.com/meteroid-oss/meteroid-csharp/commit/7974e85d6a2d7254059bec31031c5864b9dd9472))

## [0.31.8](https://github.com/meteroid-oss/meteroid-csharp/compare/v0.31.7...v0.31.8) (2026-11-25)


### Features

* **api:** update `GET /api/v1/licenses`, `GET /api/v1/licenses/{license_id}`, `POST /api/v1/licenses`, `POST /api/v1/licenses/{license_id}/revoke` ([09c12e9](https://github.com/meteroid-oss/meteroid-csharp/commit/09c12e9b1197da962692575faea14afdd3626885))
* **api:** update SDKs to meteroid 0.1.0 ([#30](https://github.com/meteroid-oss/meteroid-csharp/issues/30)) ([09c12e9](https://github.com/meteroid-oss/meteroid-csharp/commit/09c12e9b1197da962692575faea14afdd3626885))

## [0.31.7](https://github.com/meteroid-oss/meteroid-csharp/compare/v0.31.6...v0.31.7) (2026-11-23)


### Features

* **api:** add `POST /api/v1/events/{event_id}/amend`, `POST /api/v1/events/{event_id}/void` ([a409c90](https://github.com/meteroid-oss/meteroid-csharp/commit/a409c90052c40be09683ddceb413329281dc43be))
* **api:** update `GET /api/v1/invoices`, `GET /api/v1/invoices/{invoice_id}`, `PATCH /api/v1/invoices/{invoice_id}/custom-properties`, `POST /api/v1/invoices/{invoice_id}/refresh` ([a409c90](https://github.com/meteroid-oss/meteroid-csharp/commit/a409c90052c40be09683ddceb413329281dc43be))
* **api:** update SDKs to meteroid 0.1.0 ([#28](https://github.com/meteroid-oss/meteroid-csharp/issues/28)) ([a409c90](https://github.com/meteroid-oss/meteroid-csharp/commit/a409c90052c40be09683ddceb413329281dc43be))

## [0.31.6](https://github.com/meteroid-oss/meteroid-csharp/compare/v0.31.5...v0.31.6) (2026-11-22)


### Features

* **api:** update `GET /api/v1/subscriptions/{subscription_id}`, `PATCH /api/v1/subscriptions/{subscription_id}`, `POST /api/v1/subscriptions`, `POST /api/v1/subscriptions/{subscription_id}/cancel` ([3ab2f76](https://github.com/meteroid-oss/meteroid-csharp/commit/3ab2f76b7aa6a8c101d2990ae8aadb4590c2e839))
* **api:** update SDKs to meteroid 0.1.0 ([#26](https://github.com/meteroid-oss/meteroid-csharp/issues/26)) ([3ab2f76](https://github.com/meteroid-oss/meteroid-csharp/commit/3ab2f76b7aa6a8c101d2990ae8aadb4590c2e839))

## [0.31.5](https://github.com/meteroid-oss/meteroid-csharp/compare/v0.31.4...v0.31.5) (2026-11-22)


### Features

* **api:** add `POST /api/v1/invoices/{invoice_id}/mark-paid`, `POST /api/v1/invoices/{invoice_id}/mark-uncollectible`, `POST /api/v1/invoices/{invoice_id}/payments`, `POST /api/v1/invoices/{invoice_id}/payments/{transaction_id}/reverse` ([9a836f5](https://github.com/meteroid-oss/meteroid-csharp/commit/9a836f5cf470f2ab0017a992700ab166dd3f3d2e))
* **api:** update `GET /api/v1/credit-notes`, `GET /api/v1/credit-notes/{credit_note_id}`, `GET /api/v1/invoices`, `GET /api/v1/invoices/{invoice_id}`, `GET /api/v1/metrics/{metric_id}` and 11 more ([9a836f5](https://github.com/meteroid-oss/meteroid-csharp/commit/9a836f5cf470f2ab0017a992700ab166dd3f3d2e))
* **api:** update SDKs to meteroid 0.1.0 ([#24](https://github.com/meteroid-oss/meteroid-csharp/issues/24)) ([9a836f5](https://github.com/meteroid-oss/meteroid-csharp/commit/9a836f5cf470f2ab0017a992700ab166dd3f3d2e))

## [0.31.4](https://github.com/meteroid-oss/meteroid-csharp/compare/v0.31.3...v0.31.4) (2026-11-13)


### Features

* **api:** update `GET /api/v1/licenses`, `GET /api/v1/licenses/{license_id}`, `POST /api/v1/licenses`, `POST /api/v1/licenses/{license_id}/revoke` ([6d7e4cc](https://github.com/meteroid-oss/meteroid-csharp/commit/6d7e4cc06c7c240bbe90aea132952e06a96946bc))
* **api:** update SDKs to meteroid 0.1.0 ([#22](https://github.com/meteroid-oss/meteroid-csharp/issues/22)) ([6d7e4cc](https://github.com/meteroid-oss/meteroid-csharp/commit/6d7e4cc06c7c240bbe90aea132952e06a96946bc))

## [0.31.3](https://github.com/meteroid-oss/meteroid-csharp/compare/v0.31.2...v0.31.3) (2026-11-06)


### Features

* **api:** update `GET /api/v1/usage/customer/{customer_id}/costs`, `GET /api/v1/usage/customer/{customer_id}/events`, `GET /api/v1/usage/subscription/{subscription_id}/costs`, `GET /api/v1/usage/subscription/{subscription_id}/events`, `POST webhook:payment.failed` and 5 more ([86f87ab](https://github.com/meteroid-oss/meteroid-csharp/commit/86f87abb77297b2a96e0cff6999495f65bb86821))
* **api:** update SDKs to meteroid 0.1.0 ([#20](https://github.com/meteroid-oss/meteroid-csharp/issues/20)) ([86f87ab](https://github.com/meteroid-oss/meteroid-csharp/commit/86f87abb77297b2a96e0cff6999495f65bb86821))

## [0.31.2](https://github.com/meteroid-oss/meteroid-csharp/compare/v0.31.1...v0.31.2) (2026-11-05)


### Features

* **api:** update `PATCH /api/v1/customers/{id_or_alias}/budgets/{budget_id}`, `PATCH /api/v1/customers/{id_or_alias}/wallets/{currency}`, `POST /api/v1/customers/{id_or_alias}/budgets`, `PUT /api/v1/plans/versions/{plan_version_id}/minimum`, `PUT /api/v1/plans/{plan_id}` ([80deb87](https://github.com/meteroid-oss/meteroid-csharp/commit/80deb872cde788b80fbd921bb8385a9b6dd00786))
* **api:** update SDKs to meteroid 0.1.0 ([#18](https://github.com/meteroid-oss/meteroid-csharp/issues/18)) ([80deb87](https://github.com/meteroid-oss/meteroid-csharp/commit/80deb872cde788b80fbd921bb8385a9b6dd00786))

## [0.31.1](https://github.com/meteroid-oss/meteroid-csharp/compare/v0.31.0...v0.31.1) (2026-10-30)


### Features

* **api:** add `GET /api/v1/licenses`, `GET /api/v1/licenses/{license_id}`, `GET /api/v1/licenses/{license_id}/activation-code`, `GET /api/v1/licensing/signing-keys`, `POST /api/v1/licenses` and 2 more ([aefbcbf](https://github.com/meteroid-oss/meteroid-csharp/commit/aefbcbf40867ed35996f80c8817ab4bd3c74f3a4))
* **api:** update `GET /api/v1/plans`, `GET /api/v1/plans/{plan_id}`, `PATCH /api/v1/plans/{plan_id}`, `POST /api/v1/custom-property-definitions`, `POST /api/v1/plans` and 3 more ([aefbcbf](https://github.com/meteroid-oss/meteroid-csharp/commit/aefbcbf40867ed35996f80c8817ab4bd3c74f3a4))
* **api:** update SDKs to meteroid 0.1.0 ([#16](https://github.com/meteroid-oss/meteroid-csharp/issues/16)) ([aefbcbf](https://github.com/meteroid-oss/meteroid-csharp/commit/aefbcbf40867ed35996f80c8817ab4bd3c74f3a4))

## [0.31.0](https://github.com/meteroid-oss/meteroid-csharp/compare/v0.30.0...v0.31.0) (2026-10-28)


### ⚠ BREAKING CHANGES

* **api:** update SDKs to meteroid 0.1.0 ([#15](https://github.com/meteroid-oss/meteroid-csharp/issues/15))
* **api:** `GET /api/v1/coupons`: added `#/components/schemas/CreditDiscount` to the `data/items/discount` response property `oneOf` list for the response status `200`
* **api:** `GET /api/v1/coupons/{coupon_id}`: added `#/components/schemas/CreditDiscount` to the `discount` response property `oneOf` list for the response status `200`
* **api:** `GET /api/v1/plans`: added `#/components/schemas/CreditPlanFee` to the `data/items/price_components/items/fee/oneOf[#/components/schemas/Fee]/` response property `oneOf` list for the response status `200`
* **api:** `GET /api/v1/plans/{plan_id}`: added `#/components/schemas/CreditPlanFee` to the `price_components/items/fee/oneOf[#/components/schemas/Fee]/` response property `oneOf` list for the response status `200`
* **api:** `GET /api/v1/products`: added `#/components/schemas/CreditFeeStructure` to the `data/items/fee_structure` response property `oneOf` list for the response status `200`
* **api:** `GET /api/v1/products/{product_id}`: added `#/components/schemas/CreditFeeStructure` to the `fee_structure` response property `oneOf` list for the response status `200`
* **api:** `GET /api/v1/subscriptions/{subscription_id}`: added `#/components/schemas/CreditDiscount` to the `applied_coupons/items/coupon/discount` response property `oneOf` list for the response status `200`
* **api:** `GET /api/v1/subscriptions/{subscription_id}`: added `#/components/schemas/CreditFee` to the `add_ons/items/fee` response property `oneOf` list for the response status `200`
* **api:** `GET /api/v1/subscriptions/{subscription_id}`: added `#/components/schemas/CreditFee` to the `components/items/fee` response property `oneOf` list for the response status `200`
* **api:** `PATCH /api/v1/coupons/{coupon_id}`: added the new required request property `discount/oneOf[#/components/schemas/CouponDiscount]/oneOf[#/components/schemas/FixedDiscount]/type`
* **api:** 90 more breaking changes

### Features

* **api:** `GET /api/v1/coupons/{coupon_id}`: added `#/components/schemas/CreditDiscount` to the `discount` response property `oneOf` list for the response status `200` ([3562010](https://github.com/meteroid-oss/meteroid-csharp/commit/356201060d8678f159339f737ac201160fd05b15))
* **api:** `GET /api/v1/coupons`: added `#/components/schemas/CreditDiscount` to the `data/items/discount` response property `oneOf` list for the response status `200` ([3562010](https://github.com/meteroid-oss/meteroid-csharp/commit/356201060d8678f159339f737ac201160fd05b15))
* **api:** `GET /api/v1/plans/{plan_id}`: added `#/components/schemas/CreditPlanFee` to the `price_components/items/fee/oneOf[#/components/schemas/Fee]/` response property `oneOf` list for the response status `200` ([3562010](https://github.com/meteroid-oss/meteroid-csharp/commit/356201060d8678f159339f737ac201160fd05b15))
* **api:** `GET /api/v1/plans`: added `#/components/schemas/CreditPlanFee` to the `data/items/price_components/items/fee/oneOf[#/components/schemas/Fee]/` response property `oneOf` list for the response status `200` ([3562010](https://github.com/meteroid-oss/meteroid-csharp/commit/356201060d8678f159339f737ac201160fd05b15))
* **api:** `GET /api/v1/products/{product_id}`: added `#/components/schemas/CreditFeeStructure` to the `fee_structure` response property `oneOf` list for the response status `200` ([3562010](https://github.com/meteroid-oss/meteroid-csharp/commit/356201060d8678f159339f737ac201160fd05b15))
* **api:** `GET /api/v1/products`: added `#/components/schemas/CreditFeeStructure` to the `data/items/fee_structure` response property `oneOf` list for the response status `200` ([3562010](https://github.com/meteroid-oss/meteroid-csharp/commit/356201060d8678f159339f737ac201160fd05b15))
* **api:** `GET /api/v1/subscriptions/{subscription_id}`: added `#/components/schemas/CreditDiscount` to the `applied_coupons/items/coupon/discount` response property `oneOf` list for the response status `200` ([3562010](https://github.com/meteroid-oss/meteroid-csharp/commit/356201060d8678f159339f737ac201160fd05b15))
* **api:** `GET /api/v1/subscriptions/{subscription_id}`: added `#/components/schemas/CreditFee` to the `add_ons/items/fee` response property `oneOf` list for the response status `200` ([3562010](https://github.com/meteroid-oss/meteroid-csharp/commit/356201060d8678f159339f737ac201160fd05b15))
* **api:** `GET /api/v1/subscriptions/{subscription_id}`: added `#/components/schemas/CreditFee` to the `components/items/fee` response property `oneOf` list for the response status `200` ([3562010](https://github.com/meteroid-oss/meteroid-csharp/commit/356201060d8678f159339f737ac201160fd05b15))
* **api:** `PATCH /api/v1/coupons/{coupon_id}`: added the new required request property `discount/oneOf[#/components/schemas/CouponDiscount]/oneOf[#/components/schemas/FixedDiscount]/type` ([3562010](https://github.com/meteroid-oss/meteroid-csharp/commit/356201060d8678f159339f737ac201160fd05b15))
* **api:** 90 more breaking changes ([3562010](https://github.com/meteroid-oss/meteroid-csharp/commit/356201060d8678f159339f737ac201160fd05b15))
* **api:** update SDKs to meteroid 0.1.0 ([#15](https://github.com/meteroid-oss/meteroid-csharp/issues/15)) ([3562010](https://github.com/meteroid-oss/meteroid-csharp/commit/356201060d8678f159339f737ac201160fd05b15))
* **api:** update the API definitions ([3562010](https://github.com/meteroid-oss/meteroid-csharp/commit/356201060d8678f159339f737ac201160fd05b15))


### Bug Fixes

* **api:** update SDKs to meteroid 0.1.0 ([#13](https://github.com/meteroid-oss/meteroid-csharp/issues/13)) ([f11d42e](https://github.com/meteroid-oss/meteroid-csharp/commit/f11d42e1d8e656393d83687728d6ff83c2cce8bf))

## [0.30.0](https://github.com/meteroid-oss/meteroid-csharp/compare/v0.29.0...v0.30.0) (2026-10-09)


### ⚠ BREAKING CHANGES

* **api:** update SDKs to meteroid 0.1.0 ([#11](https://github.com/meteroid-oss/meteroid-csharp/issues/11))
* **api:** `POST /api/v1/events/ingest`: the `events/items/timestamp` request property `type/format` changed from `string` to `string, null/date-time`

### Features

* **api:** `POST /api/v1/events/ingest`: the `events/items/timestamp` request property `type/format` changed from `string` to `string, null/date-time` ([ebec009](https://github.com/meteroid-oss/meteroid-csharp/commit/ebec0097aff766abf360e03e873c7d602697432d))
* **api:** add `DELETE /api/v1/webhooks/endpoints/{endpoint_id}` ([ebec009](https://github.com/meteroid-oss/meteroid-csharp/commit/ebec0097aff766abf360e03e873c7d602697432d))
* **api:** update `GET /api/v1/plans` and 1029 more ([ebec009](https://github.com/meteroid-oss/meteroid-csharp/commit/ebec0097aff766abf360e03e873c7d602697432d))
* **api:** update SDKs to meteroid 0.1.0 ([#11](https://github.com/meteroid-oss/meteroid-csharp/issues/11)) ([ebec009](https://github.com/meteroid-oss/meteroid-csharp/commit/ebec0097aff766abf360e03e873c7d602697432d))

## [0.29.0](https://github.com/meteroid-oss/meteroid-csharp/compare/v0.28.0...v0.29.0) (2026-10-08)


### ⚠ BREAKING CHANGES

* **api:** update SDKs to meteroid 0.1.0 ([#9](https://github.com/meteroid-oss/meteroid-csharp/issues/9))

### Features

* **api:** update SDKs to meteroid 0.1.0 ([#9](https://github.com/meteroid-oss/meteroid-csharp/issues/9)) ([b511641](https://github.com/meteroid-oss/meteroid-csharp/commit/b5116412337cb8bf3e15d484864a1713da838af4))

## [0.28.0](https://github.com/meteroid-oss/meteroid-csharp/compare/v0.27.1...v0.28.0) (2026-10-07)


### ⚠ BREAKING CHANGES

* **api:** update SDKs to meteroid 0.1.0 ([#7](https://github.com/meteroid-oss/meteroid-csharp/issues/7))

### Features

* **api:** update SDKs to meteroid 0.1.0 ([#7](https://github.com/meteroid-oss/meteroid-csharp/issues/7)) ([a121b1a](https://github.com/meteroid-oss/meteroid-csharp/commit/a121b1a76a849d57dc2bfa679c096621cbfcbea3))

## [0.27.1](https://github.com/meteroid-oss/meteroid-csharp/compare/v0.27.0...v0.27.1) (2026-10-06)


### Bug Fixes

* **api:** update SDKs to meteroid 0.1.0 ([#3](https://github.com/meteroid-oss/meteroid-csharp/issues/3)) ([2ce8fc7](https://github.com/meteroid-oss/meteroid-csharp/commit/2ce8fc7e5923bc8ecf6e35c5574bf036d165b025))

## 0.27.0 (2026-10-06)


### Features

* **api:** update SDKs to meteroid 0.1.0 ([#1](https://github.com/meteroid-oss/meteroid-csharp/issues/1)) ([bd686b6](https://github.com/meteroid-oss/meteroid-csharp/commit/bd686b60d86d265f20654e362f3b09cb1ba06b22))
