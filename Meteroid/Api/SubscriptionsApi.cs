// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using Meteroid.Models;

namespace Meteroid;

/// <summary>The <c>subscriptions</c> operations, as <see cref="IMeteroidClient.Subscriptions"/> exposes them; mock it in tests.</summary>
public interface ISubscriptionsApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    ISubscriptionsApiWithRawResponse WithRawResponse { get; }

    /// <summary>The <c>amendments</c> operations.</summary>
    ISubscriptionsAmendmentsApi Amendments { get; }

    /// <summary>The <c>coupons</c> operations.</summary>
    ISubscriptionsCouponsApi Coupons { get; }

    /// <summary>The <c>end_term_early</c> operations.</summary>
    ISubscriptionsEndTermEarlyApi EndTermEarly { get; }

    /// <summary>The <c>levels</c> operations.</summary>
    ISubscriptionsLevelsApi Levels { get; }

    /// <summary>The <c>plan_change</c> operations.</summary>
    ISubscriptionsPlanChangeApi PlanChange { get; }

    /// <summary>The <c>quantities</c> operations.</summary>
    ISubscriptionsQuantitiesApi Quantities { get; }

    /// <summary>The <c>scheduled_changes</c> operations.</summary>
    ISubscriptionsScheduledChangesApi ScheduledChanges { get; }

    /// <summary>The <c>timeline</c> operations.</summary>
    ISubscriptionsTimelineApi Timeline { get; }

    /// <summary>The <c>trial</c> operations.</summary>
    ISubscriptionsTrialApi Trial { get; }

    /// <summary>
    /// List subscriptions
    /// </summary>
    /// <remarks>
    /// The tenant's subscriptions, newest first unless <c>order=asc</c>, paged by cursor, without what is
    /// read on a single one (charges, quantities, add-ons, coupons, schedule).
    /// </remarks>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Awaited, the first <see cref="SubscriptionsListPage"/>; enumerated with <c>await foreach</c>,
    /// every item of every page, each page fetched as the enumeration reaches it.</returns>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    AsyncPager<SubscriptionsListPage, SubscriptionSummary> ListAsync(
        SubscriptionsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create a subscription
    /// </summary>
    /// <remarks>
    /// Puts a customer on a plan. It is sold in the customer's currency when the plan sells it, else
    /// in the plan's; a <c>currency</c> sent must match. A refused offer or coupon answers its code
    /// (<c>already_redeemed</c>, <c>not_redeemable</c>, <c>not_eligible</c>, <c>not_applicable</c>…) at <c>/offer</c> or
    /// <c>/coupons/*</c>. A retry with the same <c>Idempotency-Key</c> never creates a second subscription.
    /// </remarks>
    /// <param name="createSubscription">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ConflictException">409: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<Subscription> CreateAsync(
        CreateSubscription createSubscription,
        SubscriptionsCreateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get a subscription
    /// </summary>
    /// <remarks>
    /// By id, or by the external id it was created with.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<Subscription> RetrieveAsync(
        string idOrExternalId,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update a subscription
    /// </summary>
    /// <remarks>
    /// A JSON merge patch: a field left out is unchanged, <c>null</c> clears it. <c>custom_properties</c>
    /// merge; <c>entitlement_overrides</c> is replaced whole; the resource changes only before
    /// activation. An end date inside a billed period is a cancellation on that date. A refused
    /// patch changes nothing. Change the plan, charges and seats through the change endpoints.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="updateSubscription">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ConflictException">409: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<Subscription> UpdateAsync(
        string idOrExternalId,
        UpdateSubscription updateSubscription,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Activate a subscription
    /// </summary>
    /// <remarks>
    /// Starts a subscription created with <c>activation: manual</c>, as its start date would have: it
    /// opens its first period and bills it, unless a free trial defers billing to the trial's end.
    /// The change result names the invoice issued, if any. An <c>Idempotency-Key</c> is required.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ConflictException">409: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<ChangeResult> ActivateAsync(
        string idOrExternalId,
        SubscriptionsActivateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Cancel a subscription
    /// </summary>
    /// <remarks>
    /// <c>immediate</c> (the period settles through now), at <c>period_end</c>, or on a <c>date</c> (today or
    /// later, not after the subscription's end). An immediate cancellation answers the final invoice
    /// and its credit note. A new cancellation replaces a scheduled one; <c>POST …/cancel/revoke</c>
    /// revokes it. An ended subscription is refused (<c>409</c>). Dated before the day its contract term
    /// lets it end, a lock-in refuses it (<c>409</c>); a term
    /// with an early-termination fee bills it on the final invoice and keeps the period billed in
    /// advance.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="cancelSubscription">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ConflictException">409: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<ChangeResult> CancelAsync(
        string idOrExternalId,
        CancelSubscription cancelSubscription,
        SubscriptionsCancelOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Preview a cancellation
    /// </summary>
    /// <remarks>
    /// When the cancellation would take effect, and what it would issue: the invoice settling the
    /// period it ends (what was consumed until then) and the credit note giving back the time billed
    /// in advance after it, each as the facts with the ending laid over them price it. One that
    /// cannot be priced is left out and named in <c>missing</c> (<c>incomplete: true</c>). A cancellation
    /// ending its contract term early reads what that bills (<c>early_termination</c>), its fee and the
    /// milestones it bills on the final invoice.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="cancelSubscription">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ConflictException">409: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<ChangePreview> PreviewCancellationAsync(
        string idOrExternalId,
        CancelSubscription cancelSubscription,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Revoke a cancellation
    /// </summary>
    /// <remarks>
    /// Withdraws the cancellation waiting for its date: the subscription renews again. The same as
    /// <c>DELETE …/scheduled-changes/{id}</c> with the cancellation's id, without listing them first.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ConflictException">409: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<Subscription> RevokeCancellationAsync(
        string idOrExternalId,
        SubscriptionsRevokeCancellationOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// End a subscription's grant
    /// </summary>
    /// <remarks>
    /// <para>
    /// Ends one grant of the subscription's offer now:
    /// - a discount stops applying to invoices finalized from now; issued ones keep it;
    /// - credit ends, the rest lapsing as at expiry;
    /// - an entitlement or a dated add-on's free window ends today.
    /// </para>
    /// <para>
    /// Sends <c>offer.grant_ended</c> once, reason <c>revoked</c>. On a subscription not started, a grant that
    /// applied nothing yet is refused (<c>not_applicable</c>): cancel the subscription instead.
    /// </para>
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ConflictException">409: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<Subscription> EndGrantAsync(
        string idOrExternalId,
        string id,
        SubscriptionsEndGrantOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Apply an offer to a subscription
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// Gives a running subscription (active or in its trial, no cancellation or plan change pending)
    /// a catalog offer's grants now: from today, its discounts from the next period, the period in
    /// course billed as it is. Refused for an offer with a trial, one the subscription has, one the
    /// customer was already given, or discounts that would start after the subscription's end.
    /// </para>
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="applyOffer">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ConflictException">409: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<Subscription> ApplyOfferAsync(
        string idOrExternalId,
        ApplyOffer applyOffer,
        SubscriptionsApplyOfferOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get a subscription's upcoming invoice
    /// </summary>
    /// <remarks>
    /// The next invoice as it would be issued today; nothing is written. It holds the next period's
    /// fixed charges, this period's usage so far, discounts, tax and any scheduled change. Applied
    /// credit is an estimate. For where usage is heading, read the subscription's usage
    /// (<c>projected_costs</c>). Counts towards the usage reads' rate limit.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ConflictException">409: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<UpcomingInvoice> RetrieveUpcomingInvoiceAsync(
        string idOrExternalId,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>subscriptions</c> operations, returning the status and headers of the response with its body.</summary>
public interface ISubscriptionsApiWithRawResponse
{
    /// <summary>The <c>amendments</c> operations, returning the status and headers of the response with its body.</summary>
    ISubscriptionsAmendmentsApiWithRawResponse Amendments { get; }

    /// <summary>The <c>coupons</c> operations, returning the status and headers of the response with its body.</summary>
    ISubscriptionsCouponsApiWithRawResponse Coupons { get; }

    /// <summary>The <c>end_term_early</c> operations, returning the status and headers of the response with its body.</summary>
    ISubscriptionsEndTermEarlyApiWithRawResponse EndTermEarly { get; }

    /// <summary>The <c>levels</c> operations, returning the status and headers of the response with its body.</summary>
    ISubscriptionsLevelsApiWithRawResponse Levels { get; }

    /// <summary>The <c>plan_change</c> operations, returning the status and headers of the response with its body.</summary>
    ISubscriptionsPlanChangeApiWithRawResponse PlanChange { get; }

    /// <summary>The <c>quantities</c> operations, returning the status and headers of the response with its body.</summary>
    ISubscriptionsQuantitiesApiWithRawResponse Quantities { get; }

    /// <summary>The <c>scheduled_changes</c> operations, returning the status and headers of the response with its body.</summary>
    ISubscriptionsScheduledChangesApiWithRawResponse ScheduledChanges { get; }

    /// <summary>The <c>timeline</c> operations, returning the status and headers of the response with its body.</summary>
    ISubscriptionsTimelineApiWithRawResponse Timeline { get; }

    /// <summary>The <c>trial</c> operations, returning the status and headers of the response with its body.</summary>
    ISubscriptionsTrialApiWithRawResponse Trial { get; }

    /// <summary>The single request of a page of <see cref="ISubscriptionsApi.ListAsync"/>, with the status and headers of the response.</summary>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<SubscriptionList>> ListAsync(
        SubscriptionsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsApi.CreateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="createSubscription">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Subscription>> CreateAsync(
        CreateSubscription createSubscription,
        SubscriptionsCreateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsApi.RetrieveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Subscription>> RetrieveAsync(
        string idOrExternalId,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsApi.UpdateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="updateSubscription">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Subscription>> UpdateAsync(
        string idOrExternalId,
        UpdateSubscription updateSubscription,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsApi.ActivateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ChangeResult>> ActivateAsync(
        string idOrExternalId,
        SubscriptionsActivateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsApi.CancelAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="cancelSubscription">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ChangeResult>> CancelAsync(
        string idOrExternalId,
        CancelSubscription cancelSubscription,
        SubscriptionsCancelOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsApi.PreviewCancellationAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="cancelSubscription">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ChangePreview>> PreviewCancellationAsync(
        string idOrExternalId,
        CancelSubscription cancelSubscription,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsApi.RevokeCancellationAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Subscription>> RevokeCancellationAsync(
        string idOrExternalId,
        SubscriptionsRevokeCancellationOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsApi.EndGrantAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Subscription>> EndGrantAsync(
        string idOrExternalId,
        string id,
        SubscriptionsEndGrantOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsApi.ApplyOfferAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="applyOffer">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Subscription>> ApplyOfferAsync(
        string idOrExternalId,
        ApplyOffer applyOffer,
        SubscriptionsApplyOfferOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsApi.RetrieveUpcomingInvoiceAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<UpcomingInvoice>> RetrieveUpcomingInvoiceAsync(
        string idOrExternalId,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>subscriptions</c> operations. Get it from <see cref="MeteroidClient.Subscriptions"/>.</summary>
public sealed partial class SubscriptionsApi : ISubscriptionsApi
{
    internal SubscriptionsApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
        Amendments = new(transport);
        Coupons = new(transport);
        EndTermEarly = new(transport);
        Levels = new(transport);
        PlanChange = new(transport);
        Quantities = new(transport);
        ScheduledChanges = new(transport);
        Timeline = new(transport);
        Trial = new(transport);
    }

    /// <inheritdoc cref="ISubscriptionsApi.WithRawResponse"/>
    public SubscriptionsApiWithRawResponse WithRawResponse { get; }

    ISubscriptionsApiWithRawResponse ISubscriptionsApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc cref="ISubscriptionsApi.Amendments"/>
    public SubscriptionsAmendmentsApi Amendments { get; }

    ISubscriptionsAmendmentsApi ISubscriptionsApi.Amendments => Amendments;

    /// <inheritdoc cref="ISubscriptionsApi.Coupons"/>
    public SubscriptionsCouponsApi Coupons { get; }

    ISubscriptionsCouponsApi ISubscriptionsApi.Coupons => Coupons;

    /// <inheritdoc cref="ISubscriptionsApi.EndTermEarly"/>
    public SubscriptionsEndTermEarlyApi EndTermEarly { get; }

    ISubscriptionsEndTermEarlyApi ISubscriptionsApi.EndTermEarly => EndTermEarly;

    /// <inheritdoc cref="ISubscriptionsApi.Levels"/>
    public SubscriptionsLevelsApi Levels { get; }

    ISubscriptionsLevelsApi ISubscriptionsApi.Levels => Levels;

    /// <inheritdoc cref="ISubscriptionsApi.PlanChange"/>
    public SubscriptionsPlanChangeApi PlanChange { get; }

    ISubscriptionsPlanChangeApi ISubscriptionsApi.PlanChange => PlanChange;

    /// <inheritdoc cref="ISubscriptionsApi.Quantities"/>
    public SubscriptionsQuantitiesApi Quantities { get; }

    ISubscriptionsQuantitiesApi ISubscriptionsApi.Quantities => Quantities;

    /// <inheritdoc cref="ISubscriptionsApi.ScheduledChanges"/>
    public SubscriptionsScheduledChangesApi ScheduledChanges { get; }

    ISubscriptionsScheduledChangesApi ISubscriptionsApi.ScheduledChanges => ScheduledChanges;

    /// <inheritdoc cref="ISubscriptionsApi.Timeline"/>
    public SubscriptionsTimelineApi Timeline { get; }

    ISubscriptionsTimelineApi ISubscriptionsApi.Timeline => Timeline;

    /// <inheritdoc cref="ISubscriptionsApi.Trial"/>
    public SubscriptionsTrialApi Trial { get; }

    ISubscriptionsTrialApi ISubscriptionsApi.Trial => Trial;

    /// <inheritdoc/>
    public AsyncPager<SubscriptionsListPage, SubscriptionSummary> ListAsync(
        SubscriptionsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        return Paging.Cursor<SubscriptionsListPage, SubscriptionList, SubscriptionSummary>(
            options?.After,
            (cursor, ct) => WithRawResponse.ListAsync((options ?? new()) with { After = cursor }, requestOptions, ct),
            (body, items, next) => new(body, items, next),
            body => body.Data,
            body => body.HasMore,
            (body, _) => body.NextCursor,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<Subscription> CreateAsync(
        CreateSubscription createSubscription,
        SubscriptionsCreateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .CreateAsync(createSubscription, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<Subscription> RetrieveAsync(
        string idOrExternalId,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RetrieveAsync(idOrExternalId, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<Subscription> UpdateAsync(
        string idOrExternalId,
        UpdateSubscription updateSubscription,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .UpdateAsync(idOrExternalId, updateSubscription, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<ChangeResult> ActivateAsync(
        string idOrExternalId,
        SubscriptionsActivateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .ActivateAsync(idOrExternalId, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<ChangeResult> CancelAsync(
        string idOrExternalId,
        CancelSubscription cancelSubscription,
        SubscriptionsCancelOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .CancelAsync(idOrExternalId, cancelSubscription, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<ChangePreview> PreviewCancellationAsync(
        string idOrExternalId,
        CancelSubscription cancelSubscription,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .PreviewCancellationAsync(idOrExternalId, cancelSubscription, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<Subscription> RevokeCancellationAsync(
        string idOrExternalId,
        SubscriptionsRevokeCancellationOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RevokeCancellationAsync(idOrExternalId, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<Subscription> EndGrantAsync(
        string idOrExternalId,
        string id,
        SubscriptionsEndGrantOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .EndGrantAsync(idOrExternalId, id, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<Subscription> ApplyOfferAsync(
        string idOrExternalId,
        ApplyOffer applyOffer,
        SubscriptionsApplyOfferOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .ApplyOfferAsync(idOrExternalId, applyOffer, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<UpcomingInvoice> RetrieveUpcomingInvoiceAsync(
        string idOrExternalId,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RetrieveUpcomingInvoiceAsync(idOrExternalId, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>subscriptions</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class SubscriptionsApiWithRawResponse : ISubscriptionsApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal SubscriptionsApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
        Amendments = new(transport);
        Coupons = new(transport);
        EndTermEarly = new(transport);
        Levels = new(transport);
        PlanChange = new(transport);
        Quantities = new(transport);
        ScheduledChanges = new(transport);
        Timeline = new(transport);
        Trial = new(transport);
    }

    /// <inheritdoc cref="ISubscriptionsApiWithRawResponse.Amendments"/>
    public SubscriptionsAmendmentsApiWithRawResponse Amendments { get; }

    ISubscriptionsAmendmentsApiWithRawResponse ISubscriptionsApiWithRawResponse.Amendments => Amendments;

    /// <inheritdoc cref="ISubscriptionsApiWithRawResponse.Coupons"/>
    public SubscriptionsCouponsApiWithRawResponse Coupons { get; }

    ISubscriptionsCouponsApiWithRawResponse ISubscriptionsApiWithRawResponse.Coupons => Coupons;

    /// <inheritdoc cref="ISubscriptionsApiWithRawResponse.EndTermEarly"/>
    public SubscriptionsEndTermEarlyApiWithRawResponse EndTermEarly { get; }

    ISubscriptionsEndTermEarlyApiWithRawResponse ISubscriptionsApiWithRawResponse.EndTermEarly => EndTermEarly;

    /// <inheritdoc cref="ISubscriptionsApiWithRawResponse.Levels"/>
    public SubscriptionsLevelsApiWithRawResponse Levels { get; }

    ISubscriptionsLevelsApiWithRawResponse ISubscriptionsApiWithRawResponse.Levels => Levels;

    /// <inheritdoc cref="ISubscriptionsApiWithRawResponse.PlanChange"/>
    public SubscriptionsPlanChangeApiWithRawResponse PlanChange { get; }

    ISubscriptionsPlanChangeApiWithRawResponse ISubscriptionsApiWithRawResponse.PlanChange => PlanChange;

    /// <inheritdoc cref="ISubscriptionsApiWithRawResponse.Quantities"/>
    public SubscriptionsQuantitiesApiWithRawResponse Quantities { get; }

    ISubscriptionsQuantitiesApiWithRawResponse ISubscriptionsApiWithRawResponse.Quantities => Quantities;

    /// <inheritdoc cref="ISubscriptionsApiWithRawResponse.ScheduledChanges"/>
    public SubscriptionsScheduledChangesApiWithRawResponse ScheduledChanges { get; }

    ISubscriptionsScheduledChangesApiWithRawResponse ISubscriptionsApiWithRawResponse.ScheduledChanges =>
        ScheduledChanges;

    /// <inheritdoc cref="ISubscriptionsApiWithRawResponse.Timeline"/>
    public SubscriptionsTimelineApiWithRawResponse Timeline { get; }

    ISubscriptionsTimelineApiWithRawResponse ISubscriptionsApiWithRawResponse.Timeline => Timeline;

    /// <inheritdoc cref="ISubscriptionsApiWithRawResponse.Trial"/>
    public SubscriptionsTrialApiWithRawResponse Trial { get; }

    ISubscriptionsTrialApiWithRawResponse ISubscriptionsApiWithRawResponse.Trial => Trial;

    /// <inheritdoc/>
    public Task<ApiResponse<SubscriptionList>> ListAsync(
        SubscriptionsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var request = new ApiRequest(HttpMethod.Get, "/api/v2/subscriptions", "subscriptions.list");
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.AddQuery("customer", options?.Customer);
        request.AddQuery("plan", options?.Plan);
        request.AddQuery("status", options?.Status);
        request.AddQuery("updated_after", options?.UpdatedAfter);
        request.AddQuery("created_after", options?.CreatedAfter);
        request.AddQuery("created_before", options?.CreatedBefore);
        request.AddQuery("trial", options?.Trial);
        request.AddQuery("trial_ends_within_days", options?.TrialEndsWithinDays);
        request.AddQuery("limit", options?.Limit);
        request.AddQuery("after", options?.After);
        request.AddQuery("order", options?.Order);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.SubscriptionList,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Subscription>> CreateAsync(
        CreateSubscription createSubscription,
        SubscriptionsCreateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(createSubscription);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(HttpMethod.Post, "/api/v2/subscriptions", "subscriptions.create");
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("409", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.SetHeader("Idempotency-Key", options.IdempotencyKey);
        request.SetJsonBody(createSubscription, MeteroidJsonContext.Default.CreateSubscription);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.Subscription,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Subscription>> RetrieveAsync(
        string idOrExternalId,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}",
            "subscriptions.retrieve"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.Subscription,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Subscription>> UpdateAsync(
        string idOrExternalId,
        UpdateSubscription updateSubscription,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(updateSubscription);

        var request = new ApiRequest(
            HttpMethod.Patch,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}",
            "subscriptions.update"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("409", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.SetJsonBody(updateSubscription, MeteroidJsonContext.Default.UpdateSubscription);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.Subscription,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<ChangeResult>> ActivateAsync(
        string idOrExternalId,
        SubscriptionsActivateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/activate",
            "subscriptions.activate"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("409", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.SetHeader("Idempotency-Key", options.IdempotencyKey);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.ChangeResult,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<ChangeResult>> CancelAsync(
        string idOrExternalId,
        CancelSubscription cancelSubscription,
        SubscriptionsCancelOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(cancelSubscription);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/cancel",
            "subscriptions.cancel"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("409", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.SetHeader("Idempotency-Key", options.IdempotencyKey);
        request.SetJsonBody(cancelSubscription, MeteroidJsonContext.Default.CancelSubscription);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.ChangeResult,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<ChangePreview>> PreviewCancellationAsync(
        string idOrExternalId,
        CancelSubscription cancelSubscription,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(cancelSubscription);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/cancel/preview",
            "subscriptions.preview_cancellation"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("409", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.SetJsonBody(cancelSubscription, MeteroidJsonContext.Default.CancelSubscription);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.ChangePreview,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Subscription>> RevokeCancellationAsync(
        string idOrExternalId,
        SubscriptionsRevokeCancellationOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/cancel/revoke",
            "subscriptions.revoke_cancellation"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("409", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.SetHeader("Idempotency-Key", options?.IdempotencyKey);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.Subscription,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Subscription>> EndGrantAsync(
        string idOrExternalId,
        string id,
        SubscriptionsEndGrantOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentException.ThrowIfNullOrEmpty(id);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/grants/{Uri.EscapeDataString(id)}/end",
            "subscriptions.end_grant"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("409", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.SetHeader("Idempotency-Key", options?.IdempotencyKey);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.Subscription,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Subscription>> ApplyOfferAsync(
        string idOrExternalId,
        ApplyOffer applyOffer,
        SubscriptionsApplyOfferOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(applyOffer);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/offers",
            "subscriptions.apply_offer"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("409", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.SetHeader("Idempotency-Key", options.IdempotencyKey);
        request.SetJsonBody(applyOffer, MeteroidJsonContext.Default.ApplyOffer);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.Subscription,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<UpcomingInvoice>> RetrieveUpcomingInvoiceAsync(
        string idOrExternalId,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/upcoming-invoice",
            "subscriptions.retrieve_upcoming_invoice"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("409", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.UpcomingInvoice,
            requestOptions,
            cancellationToken
        );
    }
}

/// <summary>A page of <see cref="SubscriptionsApi.ListAsync"/>: its <see cref="SubscriptionList"/> body,
/// whose properties it repeats, and the paging members.</summary>
public sealed class SubscriptionsListPage : Page<SubscriptionsListPage, SubscriptionList, SubscriptionSummary>
{
    /// <summary>A page of <paramref name="items"/> from <paramref name="body"/>, for fakes of the operation in tests.</summary>
    /// <param name="body">The decoded response body.</param>
    /// <param name="items">The items of the page.</param>
    /// <param name="next">Fetches the next page; <c>null</c> on the last page.</param>
    public SubscriptionsListPage(
        SubscriptionList body,
        IReadOnlyList<SubscriptionSummary> items,
        Func<CancellationToken, Task<SubscriptionsListPage>>? next = null
    )
        : base(body, items, next) { }

    /// <inheritdoc cref="SubscriptionList.Data"/>
    public IReadOnlyList<SubscriptionSummary> Data => Body.Data;

    /// <inheritdoc cref="SubscriptionList.HasMore"/>
    public bool HasMore => Body.HasMore;

    /// <inheritdoc cref="SubscriptionList.NextCursor"/>
    public string? NextCursor => Body.NextCursor;
}
