// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What went wrong. New codes may be added without a new <c>Meteroid-Version</c>: read a code you do
/// not know by its HTTP status.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item><description><c>invalid_request</c>: 400. The request could not be read: malformed JSON, a wrong type, an unknown parameter value.</description></item>
/// <item><description><c>validation_failed</c>: 422. The request was read but a field or parameter is refused: see <c>errors</c>.</description></item>
/// <item><description><c>not_expressible</c>: 422. The model cannot express what was asked (a flat price on seats, arrears seats…); <c>errors</c> names the field.</description></item>
/// <item><description><c>not_found</c>: 404. The resource, or one the request names, does not exist.</description></item>
/// <item><description><c>code_taken</c>: 409. The <c>code</c> or <c>external_id</c> is used by another resource of the same kind.</description></item>
/// <item><description><c>already_exists</c>: 409. The resource already exists.</description></item>
/// <item><description><c>conflict</c>: 409. The resource's state refuses the change: read <c>detail</c>.</description></item>
/// <item><description><c>invoice_not_draft</c>: 409. Only a draft takes this; the invoice is issued, paid, void or written off. Correct an issued invoice with a credit note.</description></item>
/// <item><description><c>invoice_not_finalized</c>: 409. Only an issued invoice takes this: finalize the draft first.</description></item>
/// <item><description><c>customer_has_live_subscriptions</c>: 409. The customer has an active, trialing or pending subscription: cancel it before archiving the customer.</description></item>
/// <item><description><c>subscription_ended</c>: 409. The subscription is cancelled, completed or aborted: it takes no more changes.</description></item>
/// <item><description><c>subscription_change_pending</c>: 409. A change is already scheduled, or a plan change awaits payment: revoke it, or let its checkout complete or expire.</description></item>
/// <item><description><c>plan_not_published</c>: 409. The plan has no published version, or the version asked is its draft: publish it (<c>POST /api/v2/plans/{id_or_code}/draft/publish</c>).</description></item>
/// <item><description><c>no_draft</c>: 409. The plan has no draft.</description></item>
/// <item><description><c>resource_required</c>: 422. The feature applies per resource and the request names none.</description></item>
/// <item><description><c>stale_set</c>: 409. The count <c>set</c> is older than the operations kept: later adds are unknown.</description></item>
/// <item><description><c>key_taken</c>: 409. A resource type's key is held by another type.</description></item>
/// <item><description><c>resource_limit_reached</c>: 409. The customer holds as many stored resources of the type as allowed.</description></item>
/// <item><description><c>credit_rule_disagreement</c>: 422. Features counted from one credit unit choose alike what usage past zero in the unit does: the request's choice is not another feature's.</description></item>
/// <item><description><c>credit_overage_unpriced</c>: 422. Usage past zero in a credit unit would be invoiced at no money: it has no overage price and the credit unit no value in its currency. Set either, or deny access at zero.</description></item>
/// <item><description><c>credit_deny_needs_enterprise</c>: 422. Deny access at zero on a limit counted from credits needs the Enterprise edition.</description></item>
/// <item><description><c>when_refused</c>: 422. The change cannot take effect at <c>when</c>: an immediate downgrade, a date where only now or the period's end are allowed…</description></item>
/// <item><description><c>payment_declined</c>: 402. The provider declined the charge; nothing was charged. <c>detail</c> says why, fit to show the customer. The same payment method fails again: ask for another.</description></item>
/// <item><description><c>idempotency_key_reused</c>: 422. The <c>Idempotency-Key</c> was used with another request: use a new key.</description></item>
/// <item><description><c>idempotency_request_in_progress</c>: 409. The first request with this <c>Idempotency-Key</c> is still running: retry shortly.</description></item>
/// <item><description><c>idempotency_response_lost</c>: 409. The first request with this <c>Idempotency-Key</c> was applied but its response was lost. Read the resource for its result.</description></item>
/// <item><description><c>idempotency_response_not_kept</c>: 409. The first request with this <c>Idempotency-Key</c> was applied, but its response was not kept: it held a secret, or was larger than 512 KB. Read the resource by the problem's <c>id</c> (a secret has a read of its own); it never runs again.</description></item>
/// <item><description><c>idempotency_key_required</c>: 400. The operation moves money and requires an <c>Idempotency-Key</c>.</description></item>
/// <item><description><c>unsupported_version</c>: 400. <c>Meteroid-Version</c> is not a date from the first version to the latest.</description></item>
/// <item><description><c>unauthorized</c>: 401. The API key is missing, unknown or revoked.</description></item>
/// <item><description><c>token_expired</c>: 401. The client API's customer token is genuine but expired: mint another.</description></item>
/// <item><description><c>forbidden</c>: 403. The credentials may not do this: a scope, delegated access, an express organization.</description></item>
/// <item><description><c>feature_not_available</c>: 403. The feature is not in the organization's plan or edition, or is turned off.</description></item>
/// <item><description><c>rate_limited</c>: 429. Too many requests: retry after <c>Retry-After</c>.</description></item>
/// <item><description><c>payload_too_large</c>: 413. The request body is too large.</description></item>
/// <item><description><c>method_not_allowed</c>: 405. The path does not take this method.</description></item>
/// <item><description><c>unsupported_media_type</c>: 415. The body's <c>Content-Type</c> is not one the operation takes.</description></item>
/// <item><description><c>unavailable</c>: 503. A service the request needs is unavailable: retry later.</description></item>
/// <item><description><c>not_implemented</c>: 501. Not implemented in this deployment.</description></item>
/// <item><description><c>internal_error</c>: 500. Something failed on Meteroid's side: quote the <c>request_id</c> to support.</description></item>
/// <item><description><c>written_not_read_back</c>: 500. The write was made, but reading its result back failed: read the resource by the problem's <c>id</c> (when the write named one); a retry with the same <c>Idempotency-Key</c> answers this again and never writes twice.</description></item>
/// </list>
/// </remarks>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<ProblemCode>))]
public readonly partial record struct ProblemCode(string Value) : IStringEnum<ProblemCode>
{
    /// <summary>
    /// 400. The request could not be read: malformed JSON, a wrong type, an unknown parameter value.
    /// </summary>
    public static ProblemCode InvalidRequest { get; } = new("invalid_request");

    /// <summary>
    /// 422. The request was read but a field or parameter is refused: see <c>errors</c>.
    /// </summary>
    public static ProblemCode ValidationFailed { get; } = new("validation_failed");

    /// <summary>
    /// 422. The model cannot express what was asked (a flat price on seats, arrears seats…); <c>errors</c> names the field.
    /// </summary>
    public static ProblemCode NotExpressible { get; } = new("not_expressible");

    /// <summary>
    /// 404. The resource, or one the request names, does not exist.
    /// </summary>
    public static ProblemCode NotFound { get; } = new("not_found");

    /// <summary>
    /// 409. The <c>code</c> or <c>external_id</c> is used by another resource of the same kind.
    /// </summary>
    public static ProblemCode CodeTaken { get; } = new("code_taken");

    /// <summary>
    /// 409. The resource already exists.
    /// </summary>
    public static ProblemCode AlreadyExists { get; } = new("already_exists");

    /// <summary>
    /// 409. The resource's state refuses the change: read <c>detail</c>.
    /// </summary>
    public static ProblemCode Conflict { get; } = new("conflict");

    /// <summary>
    /// 409. Only a draft takes this; the invoice is issued, paid, void or written off. Correct an issued invoice with a credit note.
    /// </summary>
    public static ProblemCode InvoiceNotDraft { get; } = new("invoice_not_draft");

    /// <summary>
    /// 409. Only an issued invoice takes this: finalize the draft first.
    /// </summary>
    public static ProblemCode InvoiceNotFinalized { get; } = new("invoice_not_finalized");

    /// <summary>
    /// 409. The customer has an active, trialing or pending subscription: cancel it before archiving the customer.
    /// </summary>
    public static ProblemCode CustomerHasLiveSubscriptions { get; } = new("customer_has_live_subscriptions");

    /// <summary>
    /// 409. The subscription is cancelled, completed or aborted: it takes no more changes.
    /// </summary>
    public static ProblemCode SubscriptionEnded { get; } = new("subscription_ended");

    /// <summary>
    /// 409. A change is already scheduled, or a plan change awaits payment: revoke it, or let its checkout complete or expire.
    /// </summary>
    public static ProblemCode SubscriptionChangePending { get; } = new("subscription_change_pending");

    /// <summary>
    /// 409. The plan has no published version, or the version asked is its draft: publish it (<c>POST /api/v2/plans/{id_or_code}/draft/publish</c>).
    /// </summary>
    public static ProblemCode PlanNotPublished { get; } = new("plan_not_published");

    /// <summary>
    /// 409. The plan has no draft.
    /// </summary>
    public static ProblemCode NoDraft { get; } = new("no_draft");

    /// <summary>
    /// 422. The feature applies per resource and the request names none.
    /// </summary>
    public static ProblemCode ResourceRequired { get; } = new("resource_required");

    /// <summary>
    /// 409. The count <c>set</c> is older than the operations kept: later adds are unknown.
    /// </summary>
    public static ProblemCode StaleSet { get; } = new("stale_set");

    /// <summary>
    /// 409. A resource type's key is held by another type.
    /// </summary>
    public static ProblemCode KeyTaken { get; } = new("key_taken");

    /// <summary>
    /// 409. The customer holds as many stored resources of the type as allowed.
    /// </summary>
    public static ProblemCode ResourceLimitReached { get; } = new("resource_limit_reached");

    /// <summary>
    /// 422. Features counted from one credit unit choose alike what usage past zero in the unit does: the request's choice is not another feature's.
    /// </summary>
    public static ProblemCode CreditRuleDisagreement { get; } = new("credit_rule_disagreement");

    /// <summary>
    /// 422. Usage past zero in a credit unit would be invoiced at no money: it has no overage price and the credit unit no value in its currency. Set either, or deny access at zero.
    /// </summary>
    public static ProblemCode CreditOverageUnpriced { get; } = new("credit_overage_unpriced");

    /// <summary>
    /// 422. Deny access at zero on a limit counted from credits needs the Enterprise edition.
    /// </summary>
    public static ProblemCode CreditDenyNeedsEnterprise { get; } = new("credit_deny_needs_enterprise");

    /// <summary>
    /// 422. The change cannot take effect at <c>when</c>: an immediate downgrade, a date where only now or the period's end are allowed…
    /// </summary>
    public static ProblemCode WhenRefused { get; } = new("when_refused");

    /// <summary>
    /// 402. The provider declined the charge; nothing was charged. <c>detail</c> says why, fit to show the customer. The same payment method fails again: ask for another.
    /// </summary>
    public static ProblemCode PaymentDeclined { get; } = new("payment_declined");

    /// <summary>
    /// 422. The <c>Idempotency-Key</c> was used with another request: use a new key.
    /// </summary>
    public static ProblemCode IdempotencyKeyReused { get; } = new("idempotency_key_reused");

    /// <summary>
    /// 409. The first request with this <c>Idempotency-Key</c> is still running: retry shortly.
    /// </summary>
    public static ProblemCode IdempotencyRequestInProgress { get; } = new("idempotency_request_in_progress");

    /// <summary>
    /// 409. The first request with this <c>Idempotency-Key</c> was applied but its response was lost. Read the resource for its result.
    /// </summary>
    public static ProblemCode IdempotencyResponseLost { get; } = new("idempotency_response_lost");

    /// <summary>
    /// 409. The first request with this <c>Idempotency-Key</c> was applied, but its response was not kept: it held a secret, or was larger than 512 KB. Read the resource by the problem's <c>id</c> (a secret has a read of its own); it never runs again.
    /// </summary>
    public static ProblemCode IdempotencyResponseNotKept { get; } = new("idempotency_response_not_kept");

    /// <summary>
    /// 400. The operation moves money and requires an <c>Idempotency-Key</c>.
    /// </summary>
    public static ProblemCode IdempotencyKeyRequired { get; } = new("idempotency_key_required");

    /// <summary>
    /// 400. <c>Meteroid-Version</c> is not a date from the first version to the latest.
    /// </summary>
    public static ProblemCode UnsupportedVersion { get; } = new("unsupported_version");

    /// <summary>
    /// 401. The API key is missing, unknown or revoked.
    /// </summary>
    public static ProblemCode Unauthorized { get; } = new("unauthorized");

    /// <summary>
    /// 401. The client API's customer token is genuine but expired: mint another.
    /// </summary>
    public static ProblemCode TokenExpired { get; } = new("token_expired");

    /// <summary>
    /// 403. The credentials may not do this: a scope, delegated access, an express organization.
    /// </summary>
    public static ProblemCode Forbidden { get; } = new("forbidden");

    /// <summary>
    /// 403. The feature is not in the organization's plan or edition, or is turned off.
    /// </summary>
    public static ProblemCode FeatureNotAvailable { get; } = new("feature_not_available");

    /// <summary>
    /// 429. Too many requests: retry after <c>Retry-After</c>.
    /// </summary>
    public static ProblemCode RateLimited { get; } = new("rate_limited");

    /// <summary>
    /// 413. The request body is too large.
    /// </summary>
    public static ProblemCode PayloadTooLarge { get; } = new("payload_too_large");

    /// <summary>
    /// 405. The path does not take this method.
    /// </summary>
    public static ProblemCode MethodNotAllowed { get; } = new("method_not_allowed");

    /// <summary>
    /// 415. The body's <c>Content-Type</c> is not one the operation takes.
    /// </summary>
    public static ProblemCode UnsupportedMediaType { get; } = new("unsupported_media_type");

    /// <summary>
    /// 503. A service the request needs is unavailable: retry later.
    /// </summary>
    public static ProblemCode Unavailable { get; } = new("unavailable");

    /// <summary>
    /// 501. Not implemented in this deployment.
    /// </summary>
    public static ProblemCode NotImplemented { get; } = new("not_implemented");

    /// <summary>
    /// 500. Something failed on Meteroid's side: quote the <c>request_id</c> to support.
    /// </summary>
    public static ProblemCode InternalError { get; } = new("internal_error");

    /// <summary>
    /// 500. The write was made, but reading its result back failed: read the resource by the problem's <c>id</c> (when the write named one); a retry with the same <c>Idempotency-Key</c> answers this again and never writes twice.
    /// </summary>
    public static ProblemCode WrittenNotReadBack { get; } = new("written_not_read_back");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "invalid_request"
                or "validation_failed"
                or "not_expressible"
                or "not_found"
                or "code_taken"
                or "already_exists"
                or "conflict"
                or "invoice_not_draft"
                or "invoice_not_finalized"
                or "customer_has_live_subscriptions"
                or "subscription_ended"
                or "subscription_change_pending"
                or "plan_not_published"
                or "no_draft"
                or "resource_required"
                or "stale_set"
                or "key_taken"
                or "resource_limit_reached"
                or "credit_rule_disagreement"
                or "credit_overage_unpriced"
                or "credit_deny_needs_enterprise"
                or "when_refused"
                or "payment_declined"
                or "idempotency_key_reused"
                or "idempotency_request_in_progress"
                or "idempotency_response_lost"
                or "idempotency_response_not_kept"
                or "idempotency_key_required"
                or "unsupported_version"
                or "unauthorized"
                or "token_expired"
                or "forbidden"
                or "feature_not_available"
                or "rate_limited"
                or "payload_too_large"
                or "method_not_allowed"
                or "unsupported_media_type"
                or "unavailable"
                or "not_implemented"
                or "internal_error"
                or "written_not_read_back";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary>
        /// 400. The request could not be read: malformed JSON, a wrong type, an unknown parameter value.
        /// </summary>
        public const string InvalidRequest = "invalid_request";

        /// <summary>
        /// 422. The request was read but a field or parameter is refused: see <c>errors</c>.
        /// </summary>
        public const string ValidationFailed = "validation_failed";

        /// <summary>
        /// 422. The model cannot express what was asked (a flat price on seats, arrears seats…); <c>errors</c> names the field.
        /// </summary>
        public const string NotExpressible = "not_expressible";

        /// <summary>
        /// 404. The resource, or one the request names, does not exist.
        /// </summary>
        public const string NotFound = "not_found";

        /// <summary>
        /// 409. The <c>code</c> or <c>external_id</c> is used by another resource of the same kind.
        /// </summary>
        public const string CodeTaken = "code_taken";

        /// <summary>
        /// 409. The resource already exists.
        /// </summary>
        public const string AlreadyExists = "already_exists";

        /// <summary>
        /// 409. The resource's state refuses the change: read <c>detail</c>.
        /// </summary>
        public const string Conflict = "conflict";

        /// <summary>
        /// 409. Only a draft takes this; the invoice is issued, paid, void or written off. Correct an issued invoice with a credit note.
        /// </summary>
        public const string InvoiceNotDraft = "invoice_not_draft";

        /// <summary>
        /// 409. Only an issued invoice takes this: finalize the draft first.
        /// </summary>
        public const string InvoiceNotFinalized = "invoice_not_finalized";

        /// <summary>
        /// 409. The customer has an active, trialing or pending subscription: cancel it before archiving the customer.
        /// </summary>
        public const string CustomerHasLiveSubscriptions = "customer_has_live_subscriptions";

        /// <summary>
        /// 409. The subscription is cancelled, completed or aborted: it takes no more changes.
        /// </summary>
        public const string SubscriptionEnded = "subscription_ended";

        /// <summary>
        /// 409. A change is already scheduled, or a plan change awaits payment: revoke it, or let its checkout complete or expire.
        /// </summary>
        public const string SubscriptionChangePending = "subscription_change_pending";

        /// <summary>
        /// 409. The plan has no published version, or the version asked is its draft: publish it (<c>POST /api/v2/plans/{id_or_code}/draft/publish</c>).
        /// </summary>
        public const string PlanNotPublished = "plan_not_published";

        /// <summary>
        /// 409. The plan has no draft.
        /// </summary>
        public const string NoDraft = "no_draft";

        /// <summary>
        /// 422. The feature applies per resource and the request names none.
        /// </summary>
        public const string ResourceRequired = "resource_required";

        /// <summary>
        /// 409. The count <c>set</c> is older than the operations kept: later adds are unknown.
        /// </summary>
        public const string StaleSet = "stale_set";

        /// <summary>
        /// 409. A resource type's key is held by another type.
        /// </summary>
        public const string KeyTaken = "key_taken";

        /// <summary>
        /// 409. The customer holds as many stored resources of the type as allowed.
        /// </summary>
        public const string ResourceLimitReached = "resource_limit_reached";

        /// <summary>
        /// 422. Features counted from one credit unit choose alike what usage past zero in the unit does: the request's choice is not another feature's.
        /// </summary>
        public const string CreditRuleDisagreement = "credit_rule_disagreement";

        /// <summary>
        /// 422. Usage past zero in a credit unit would be invoiced at no money: it has no overage price and the credit unit no value in its currency. Set either, or deny access at zero.
        /// </summary>
        public const string CreditOverageUnpriced = "credit_overage_unpriced";

        /// <summary>
        /// 422. Deny access at zero on a limit counted from credits needs the Enterprise edition.
        /// </summary>
        public const string CreditDenyNeedsEnterprise = "credit_deny_needs_enterprise";

        /// <summary>
        /// 422. The change cannot take effect at <c>when</c>: an immediate downgrade, a date where only now or the period's end are allowed…
        /// </summary>
        public const string WhenRefused = "when_refused";

        /// <summary>
        /// 402. The provider declined the charge; nothing was charged. <c>detail</c> says why, fit to show the customer. The same payment method fails again: ask for another.
        /// </summary>
        public const string PaymentDeclined = "payment_declined";

        /// <summary>
        /// 422. The <c>Idempotency-Key</c> was used with another request: use a new key.
        /// </summary>
        public const string IdempotencyKeyReused = "idempotency_key_reused";

        /// <summary>
        /// 409. The first request with this <c>Idempotency-Key</c> is still running: retry shortly.
        /// </summary>
        public const string IdempotencyRequestInProgress = "idempotency_request_in_progress";

        /// <summary>
        /// 409. The first request with this <c>Idempotency-Key</c> was applied but its response was lost. Read the resource for its result.
        /// </summary>
        public const string IdempotencyResponseLost = "idempotency_response_lost";

        /// <summary>
        /// 409. The first request with this <c>Idempotency-Key</c> was applied, but its response was not kept: it held a secret, or was larger than 512 KB. Read the resource by the problem's <c>id</c> (a secret has a read of its own); it never runs again.
        /// </summary>
        public const string IdempotencyResponseNotKept = "idempotency_response_not_kept";

        /// <summary>
        /// 400. The operation moves money and requires an <c>Idempotency-Key</c>.
        /// </summary>
        public const string IdempotencyKeyRequired = "idempotency_key_required";

        /// <summary>
        /// 400. <c>Meteroid-Version</c> is not a date from the first version to the latest.
        /// </summary>
        public const string UnsupportedVersion = "unsupported_version";

        /// <summary>
        /// 401. The API key is missing, unknown or revoked.
        /// </summary>
        public const string Unauthorized = "unauthorized";

        /// <summary>
        /// 401. The client API's customer token is genuine but expired: mint another.
        /// </summary>
        public const string TokenExpired = "token_expired";

        /// <summary>
        /// 403. The credentials may not do this: a scope, delegated access, an express organization.
        /// </summary>
        public const string Forbidden = "forbidden";

        /// <summary>
        /// 403. The feature is not in the organization's plan or edition, or is turned off.
        /// </summary>
        public const string FeatureNotAvailable = "feature_not_available";

        /// <summary>
        /// 429. Too many requests: retry after <c>Retry-After</c>.
        /// </summary>
        public const string RateLimited = "rate_limited";

        /// <summary>
        /// 413. The request body is too large.
        /// </summary>
        public const string PayloadTooLarge = "payload_too_large";

        /// <summary>
        /// 405. The path does not take this method.
        /// </summary>
        public const string MethodNotAllowed = "method_not_allowed";

        /// <summary>
        /// 415. The body's <c>Content-Type</c> is not one the operation takes.
        /// </summary>
        public const string UnsupportedMediaType = "unsupported_media_type";

        /// <summary>
        /// 503. A service the request needs is unavailable: retry later.
        /// </summary>
        public const string Unavailable = "unavailable";

        /// <summary>
        /// 501. Not implemented in this deployment.
        /// </summary>
        public const string NotImplemented = "not_implemented";

        /// <summary>
        /// 500. Something failed on Meteroid's side: quote the <c>request_id</c> to support.
        /// </summary>
        public const string InternalError = "internal_error";

        /// <summary>
        /// 500. The write was made, but reading its result back failed: read the resource by the problem's <c>id</c> (when the write named one); a retry with the same <c>Idempotency-Key</c> answers this again and never writes twice.
        /// </summary>
        public const string WrittenNotReadBack = "written_not_read_back";
    }

    static ProblemCode IStringEnum<ProblemCode>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator ProblemCode(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
