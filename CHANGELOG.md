<!-- This file is generated, please add to it using `knope document-change` in the client-library-templates repo -->
# Changelog

## 11.9.1 (2026-12-22)

### Fixes

#### Custom rate limits on Outbound Payment endpoints lifted

Outbound Payment POST endpoints no longer share a limit of 300 requests per minute, and the other Outbound Payment endpoints are no longer limited to 500 requests per minute. All of them follow the [default API rate limit](https://docs.gocardless.com/docs/api-reference/limits).

## 11.9.0 (2026-12-21)

### Features

#### Add `pending_migration` mandate status

Mandates migrated to GoCardless now have the status `pending_migration` while they wait for submission. You can filter for them with `GET /mandates?status=pending_migration`.

## 11.8.0 (2026-12-18)

### Features

- Add `payment_held_for_screening` and `refund_held_for_screening` scenario simulators for testing the payer date of birth request flow in the sandbox

## 11.7.0 (2026-12-16)

### Features

- add mandate_reference to mandate import entries

## 11.6.2 (2026-12-15)

### Fixes

- Clarify which schemes support custom payment references, and that extra `redirect_uri` query parameters on bank authorisations are internal

## 11.6.1 (2026-12-09)

### Fixes

#### Reject an empty webhook secret when verifying webhook signatures

Previously, verifying a webhook with an empty secret (for example because the environment
variable holding it was set but empty) computed the HMAC with an empty key, which anyone
can do, so a forged webhook would be accepted. An empty secret is now rejected with an error.

## 11.6.0 (2026-12-04)

### Features

- Add `POST /customers/{id}/date_of_birth` to submit a customer's date of birth in response to a `request_for_information_required` event

## 11.5.1 (2026-12-04)

### Fixes

- Correct Payer Name Verification wording for Collect bank account details and Bank Details Lookups, and document sandbox behaviour

## 11.5.0 (2026-11-18)

### Features

- Add `Bacs` in the Outbound Payment scheme enum

## 11.4.0 (2026-11-17)

### Features

- Add `mandate_cancelled` scenario simulator for ACH, Autogiro, Bacs, BECS, Betalingsservice, PAD and SEPA mandates

## 11.3.0 (2026-11-11)

### Features

#### Add `resources.mandate` to billing requests

Billing requests now include the created mandate's `id` and `reference` in `resources.mandate` once the mandate request has been fulfilled. Before then, `resources.mandate` is not present.

This means you no longer need a follow-up `GET /mandates/{id}` just to read the mandate reference, for example after calling `POST /billing_requests/create_with_actions` with auto-fulfilment.

This is backward compatible - existing integrations are unaffected.

## 11.2.0 (2026-11-10)

### Features

- Add `mandate_submitted` scenario simulator for Bacs, Autogiro and Betalingsservice mandates, and allow `mandate_activated` to run on `submitted` mandates

## 11.1.0 (2026-11-05)

### Features

#### Add `status` field to institutions

The `status` of an institution (`enabled`, `disabled` or `temporarily_disabled`) is now documented on the institution resource and exposed in the client libraries. The API already returned this field, so integrations calling the API directly are unaffected.

## 11.0.2 (2026-11-03)

### Fixes

- Document that `currency` must be `EUR` to use a GB IBAN for SEPA Core when creating a customer bank account

## 11.0.1 (2026-11-02)

### Fixes

#### Include README in the NuGet package and replace deprecated metadata

The NuGet package now ships with the repository README, so nuget.org no longer warns that the package is missing a README. The deprecated `PackageLicenseUrl` and `PackageIconUrl` properties are replaced with `PackageLicenseExpression` (MIT) and an embedded `PackageIcon`, clearing the NU5125 and NU5048 pack warnings.

## 11.0.0 (2026-11-02)

### Breaking Changes

#### Type `BillingRequestPaymentRequest.Amount` as `int?` in responses

The `Amount` property on the `BillingRequestPaymentRequest` class returned as part of a `BillingRequest` was typed as `string` in earlier versions. The API always returns this value as an integer in minor units (e.g. `19269` for 192.69 in GBP), so it is now typed as `int?`, consistent with other amount properties.

This is a breaking change: code that reads `BillingRequest.PaymentRequest.Amount` as a string needs to be updated to use the integer value.

Creating a billing request is unaffected: `BillingRequestCreateRequest.PaymentRequest.Amount` was already `int?`.

#### Type enum properties as enums instead of strings

Some properties that the API schema defines as enums were typed as `string` in earlier versions, to avoid breaking backwards compatibility when a bug in v1 typing was fixed. These special cases have been removed, so these properties now use their generated enum types (for example `BillingRequest.Status`, `Subscription.Status`, `Block.BlockType`, `Mandate.ConsentType`).

This is a breaking change: code that compares these properties to string literals, or assigns strings to them, needs to be updated to use the enum values instead.

Affected properties: `BankAuthorisation.AuthorisationType`, `BillingRequest.Status`, `BillingRequestAction` (`InstitutionGuessStatus`, `Status`, `Type`), `BillingRequestActionBankAuthorisation` (`Adapter`, `AuthorisationType`), `Block` (`BlockType`, `ReasonType`), `CustomerNotification` (`ActionTaken`, `Type`), `Institution.Status`, `Mandate.ConsentType`, `MandateImportEntry.RecordType`, `Subscription.Status`, and the equivalent properties on the `BillingRequestWithAction*` types.

## 10.16.0 (2026-10-29)

### Features

#### Add account_information_request to billing_request

Add `account_information_request` field on billing requests, in both create and
response, and the `links.account_information_request` ID.

## 10.15.1 (2026-10-29)

### Fixes

- Update documentation links for new docs site

## 10.15.0 (2026-10-28)

### Features

#### Use Billing Requests instead of Redirect Flows and Payer Authorisations

Redirect Flows and Payer Authorisations are legacy APIs and cannot be used by new integrators. If you use `RedirectFlowService` and `PayerAuthorisationService`, migrate to [Billing Requests](https://developer.gocardless.com/api-reference/#billing-requests), which cover the same flows (and more) through a single API. The [integration planner](https://docs.gocardless.com/docs/collect-payments/integration-planner) is a good place to start.

The legacy methods are now marked as deprecated with `[Obsolete]` attributes. Behaviour is unchanged. The compiler will emit warning CS0618 on calls to these methods (an error for projects that treat warnings as errors).

## 10.14.0 (2026-10-27)

### Features

#### Add `include` parameter to payments

Includes linked resources in the response. Use `customer` to embed customer details, or `mandate` to embed mandate details.

### Fixes

#### Correct `day_of_month` documentation for subscriptions and plans

For subscriptions and plans, values `1`-`31` or `-1` are accepted, not just `1`-`28`.

`1`-`28` applies to payout intervals, creditors and mandate caps.

## 10.13.3 (2026-10-26)

### Fixes

#### Document the default request timeout

Requests made without your own `HttpClient` use `GoCardlessClient.DefaultHttpClient`, which times out after 100 seconds, the .NET `HttpClient` default. This was previously undocumented; the README and the property's documentation comment now describe it, and a test guards against it becoming unlimited. To use a different timeout, pass your own `HttpClient` to `GoCardlessClient.Create`:

```csharp
var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
var client = GoCardlessClient.Create(accessToken, Environment.SANDBOX, httpClient);
```

Timed out requests that are idempotent are retried up to 2 more times before the error is raised.

## 10.13.2 (2026-10-23)

### Fixes

- Avoid potential error if idempotencyKey is not provided

## 10.13.1 (2026-10-23)

### Fixes

#### Validate idempotency keys

The client now rejects an `IdempotencyKey` containing control characters (including CR and LF) by throwing an `ArgumentException` before any request is sent. The `Idempotency-Key` header is now added with validation enabled, and is omitted when the key is empty.

## 10.13.0 (2026-10-12)

### Features

#### Add `include` parameter to mandates

Includes linked resources in the response. Use `customer` to embed customer details, or `bank_account` to embed bank account details.

## 10.12.2 (2026-10-07)

### Fixes

- Remove unused definitions from schema

## 10.12.1 (2026-10-06)

### Fixes

#### Fix Institutions include_disabled request param to a string enum

This field is only used in request parameters on GET requests. Parameters on
GET requests are querystrings and can only ever be strings.

Therefore any attempt was rejected with "One of your parameters was incorrectly
typed" - "\"true\" is not a boolean.".

This string enum "true" or "false" is our general pattern for parameters like this.

## 10.12.0 (2026-10-06)

### Features

#### Add previously undocumented fields to billing_request

Add `payment_request.retry_if_possible` - On failure, automatically retry payments using intelligent retries.
Add `actions.available_country_codes` - list of currencies the current mandate supports

## 10.11.0 (2026-10-06)

### Features

- Updates the public institutions API to allow merchants to provide the include_disabled query param and see institution status per feature

## 10.10.3 (2026-10-06)

### Fixes

#### Document `required` fields on several API resource responses

Several resource response schemas were missing `required` field lists,
even though the fields are always present in the actual response.
Added accurate `required` arrays (and fixed a few hardcoded docs
examples that predated them) for: `payment`, `bank_details_lookup`,
`billing_request_template`, `currency_exchange_rate`, `mandate_import`,
`mandate_import_entry`, `negative_balance_limit`, `payer_authorisation`,
`payout`, `payout_item`, `refund`, `scenario_simulator`,
`scheme_identifier`, `tax_rate`, `verification_detail` and `logo`.

This is a documentation-only change; API behaviour is unchanged.

## 10.10.2 (2026-10-06)

### Fixes

#### Stop the generated idempotency key persisting in caller-owned state

The generated `Idempotency-Key` was written into state owned by the caller: the
headers dictionary in Python, and the request object in .NET. An application that
reused either across independent create calls — a module-level custom-header
template, or one request object in a loop — sent the first call's key every time.
The API answers each repeat with `409 idempotent_creation_conflict`, which these
clients resolve by default by returning the resource the first call created, so
later creates returned the wrong resource with no error.

The key is now generated per call without touching the caller's own objects, and
remains stable across network retries of the same call.

## 10.10.1 (2026-10-06)

### Fixes

#### Compare webhook signatures in constant time

The webhook parser compared the computed HMAC with the signature from the request
header using string inequality, which returns at the first differing character. That
leaks how many leading characters matched, making signature verification a
per-character oracle for forging a signature.

The comparison is now constant time, matching every other GoCardless client library.

## 10.10.0 (2026-10-06)

### Features

#### Reject request paths that would leave the configured base URL

The low-level request path was joined onto the configured base URL with a resolving
join, which follows a path the way a browser follows a link. An absolute URL
(`https://host/x`) or a scheme-relative one (`//host/x`) replaced the configured
origin outright while the Authorization header was still attached, so an application
that passed untrusted input as a path could send its API token to a host of someone
else's choosing.

A path that is not a relative reference is now rejected before the join. Paths
containing dot segments remain valid: they resolve against the base URL and cannot
leave its origin.

#### Reject URL parameters that could change which endpoint is addressed

A URL parameter is a single path segment — a resource identity — but the escaping
applied to one varied by language, and in Go, Node, PHP and .NET there was none at
all. A value carrying path syntax could move a request to an endpoint the caller
never asked for: `find("../mandates")` reached the mandates collection, and
`find("?limit=500")` injected a query parameter.

Escaping alone cannot fix this, because `.` and `..` are dot segments that a path
resolver strips whether or not they are encoded, and an empty value addresses the
collection rather than one resource. Values that could change which endpoint is
addressed are therefore rejected rather than escaped: `/`, `?`, `#`, control
characters, `.`, `..` and the empty string now raise an error instead of producing a
request that quietly 404s. Everything else is escaped as before.

No valid GoCardless resource identity contains any of these characters, so correct
code is unaffected. Ruby and Java previously encoded `/` as `%2F` and sent the
request; they now raise.

## 10.9.0 (2026-10-05)

### Features

- Fixed postal_code and country_code fields on Scheme Identifiers to correctly allow null values.

## 10.8.0 (2026-10-02)

### Features

- Fixed response_body_truncated, response_headers_content_truncated, and response_headers_count_truncated fields on Webhooks to correctly allow null values.

## 10.7.0 (2026-10-02)

### Features

- Fixed the email field in merchant_contact_details on Billing Request Flows to correctly allow null values.

## 10.6.1 (2026-10-02)

### Fixes

- Fixed the url field on Bank Authorisations to correctly allow null values.

## 10.6.0 (2026-10-01)

### Features

- Made account_number_ending nullable across all resources that reference this shared definition

## 10.5.0 (2026-10-01)

### Features

- Added `language` and `phone_number` properties to prefilled_customer in Billing Request Flows.

## 10.4.0 (2026-10-01)

### Features

#### Fixes to mandate property definitions

* Add missing `consent_parameters` properties: `id`, `scheme`, `currency`, `fixed_amount_per_payment`
* Make `max_amount_per_period`, `max_payments_per_period` and `end_date` nullable
* Add missing `period_alignment` to `period_alignment` enum

### Fixes

#### Fix `GET /institutions` documentation incorrectly listing `status` and `autocompletes_collect_bank_account` fields

These fields are only returned by `GET /billing_requests/{identity}/institutions`, not by the top-level `GET /institutions` endpoint. This is a documentation-only fix; API behaviour is unchanged.

## 10.3.6 (2026-10-01)

### Fixes

#### Correct supported type list for /customer_notifications/{id}/actions/handle

Only `payment_created`, `mandate_created` and `subscription_created` are supported for now, but the enum implied it was more event types.

The enum is unchanged to avoid breaking consumers dependent on the ordering.

## 10.3.5 (2026-09-30)

### Fixes

- Add missing bank_name property to payer_authorisation bank_account schema

## 10.3.4 (2026-09-30)

### Fixes

- Fix nullable metadata reference in billing_request list response schema

## 10.3.3 (2026-09-30)

### Fixes

#### Refine types for billing_request amount fields

The API and client libraries accept string or integer for amount-type fields.
We only emit those same fields as integer.
However, the schema incorrectly specified string or integer for the response as well as the request.

## 10.3.2 (2026-09-30)

### Fixes

- Prune unused definitions from the schema

## 10.3.1 (2026-09-29)

### Fixes

- Add missing institution properties to billing_request schema

## 10.3.0 (2026-09-29)

### Features

#### Add `payer_name_verification_result` to bank details lookups

Bank details lookups now return a `payer_name_verification_result` field when an `account_holder_name` is supplied and a payer name verification check is performed. It can be `full`, `close`, `cannot_perform_verification` or `null`

## 10.2.0 (2026-09-25)

### Features

#### Add `interval` param to `GET /reporting/metrics` for aggregating results by day, week, or month

You can now pass `interval` (`daily`, `weekly`, or `monthly`) when fetching metrics to have values aggregated over that period, instead of only receiving a single value for the full `start_date`/`end_date` range.

## 10.1.2 (2026-09-22)

### Fixes

- Fix example values for a small number of fields to comply with the schema

## 10.1.1 (2026-09-22)

### Fixes

- Fix schema definition/component names to avoid losing types in openapi schema

## 10.1.0 (2026-09-17)

### Features

- Add "reference" to Create Bank Account Holder Verification

## 10.0.4 (2026-09-16)

### Fixes

- Clean up docs and use a shared definition of event `include` and `resource_type` enums

## 10.0.3 (2026-09-14)

### Fixes

#### Fix nullable field declarations and missing properties across multiple resources

Adds `null` to type declarations for fields that legitimately return nil across redirect_flows, webhooks, scheme_identifiers, customer_bank_accounts, outbound_payments, and billing_request_with_actions. Also adds the missing `period_alignment` property to mandate consent_parameters.

## 10.0.2 (2026-09-14)

### Fixes

#### Add missing enum values to schema definitions

Adds `sepa_credit_transfer` and `sepa_instant_credit_transfer` to the complete scheme enum, adds hosted payment flow sources to the event source/type enum, and makes `creditor_type` nullable for legacy creditors.

## 10.0.1 (2026-09-14)

### Fixes

- Bump crank dependency to v7.2.0 for oneOf schema support

## 10.0.0 (2026-09-14)

### Breaking Changes

#### Add typed nullable references for billing request template fields

`mandate_request_verify`, `mandate_currency`, and `payment_currency` on
`billing_request_template` are now generated as typed nullable fields instead
of untyped objects. For example, `mandate_request_verify` is now typed as
`MandateRequestVerify` (or the language equivalent) rather than a generic
object type.

This is a breaking change — code that accesses these fields using untyped
patterns (e.g. casting from `Object` in Java) will need to be updated to
use the new typed accessors.

## 9.10.0 (2026-09-11)

### Features

#### Use specific sub-endpoints URLs for create /instalment_schedules: with_schedule and with_dates

The two variants for creating an instalment_schedule were surfaced as separate functions. However, they both went to the same URL and endpoint on the backend.

This created some bugs in generating our openapi schema and therefore our API reference documentation.

Therefore, we've added specific URLs for each endpoint aliased to the original one: `POST /instalment_schedules/with_dates` or `POST /instalment_schedules/with_schedule`.

The existing POST /instalment_schedules endpoint is unchanged and will remain available for the foreseeable future.

Client libraries will now use the specific endpoint matching the method - if you are stubbing the HTTP call you may need to update those stubs.

## 9.9.5 (2026-09-09)

### Fixes

- Add remember_me to ui_components bootstrap endpoint

## 9.9.4 (2026-09-08)

### Fixes

#### Remove incorrect Pro/Enterprise restriction from mandate and customer bank account endpoints

The "Create a mandate", "Reinstate a mandate", and "Create a customer bank account" endpoints incorrectly stated they were restricted to GoCardless Pro and Enterprise accounts. Custom payment pages are available to any merchant — they are not package-restricted.

## 9.9.3 (2026-09-07)

### Fixes

- Update code samples to match change to integer types for amounts etc

## 9.9.2 (2026-09-04)

### Fixes

#### Define common titles for common types

The intention is to make it possible to define common types in generated code.
Instead of ~37 different currency enum types which are all equivalent, we could have one.

## 9.9.1 (2026-09-02)

### Fixes

- Fix typo in Mandate next_possible_standard_ach_charge_date description

## 9.9.0 (2026-09-01)

### Features

#### Add `app_connected_organisations` export type

Exports can now be created with `resource_type: app_connected_organisations`, allowing connected merchant details to be exported.

## 9.8.4 (2026-08-27)

### Fixes

- Fix typo in subscription status description

## 9.8.3 (2026-08-13)

### Fixes

- Fix typo in mandate_import_entry status description

## 9.8.2 (2026-08-13)

### Fixes

- Fix typo in mandate_import_entry status description

## 9.8.1 (2026-08-13)

### Fixes

- Fix typo in mandate_import_entry status description

## 9.8.0

Start of changelog tracking with Knope. See [GitHub releases](https://github.com/gocardless/gocardless-dotnet/releases) for the history of earlier versions.
