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

/// <summary>The <c>entitlements</c> operations, as <see cref="IMeteroidClient.Entitlements"/> exposes them; mock it in tests.</summary>
public interface IEntitlementsApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    IEntitlementsApiWithRawResponse WithRawResponse { get; }

    /// <summary>The <c>overrides</c> operations.</summary>
    IEntitlementsOverridesApi Overrides { get; }

    /// <summary>
    /// List what a customer may use
    /// </summary>
    /// <remarks>
    /// Every feature, for the customer and for the resource named by <c>resource</c> (a stored
    /// resource's id) or <c>resource[type]</c> and <c>resource[key]</c>. The <c>ETag</c> changes with values, not
    /// usage: send it as <c>If-None-Match</c> for a <c>304</c>. Usage that cannot be read leaves out <c>used</c>,
    /// with the warning <c>usage_unavailable</c>.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<EntitlementSnapshot> ListForCustomerAsync(
        string idOrExternalId,
        EntitlementsListForCustomerOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Check an entitlement
    /// </summary>
    /// <remarks>
    /// Whether the customer may use <c>requested</c> more of a feature now. The customer and the
    /// <c>resource</c>, if named, must both allow. A limit that bills overage never refuses: <c>in_overage</c>
    /// says the request goes past it. If a refusing limit's usage cannot be read, the check refuses
    /// with <c>usage_unavailable</c> (<c>reason_type: unavailable</c>) and a <c>retry_at</c> 30 seconds ahead.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="checkEntitlement">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<EntitlementCheck> CheckAsync(
        string idOrExternalId,
        CheckEntitlement checkEntitlement,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get what a customer may use of a feature
    /// </summary>
    /// <remarks>
    /// One feature of the snapshot (code or id), with the same query and the same warnings; it
    /// carries no <c>ETag</c>.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="feature">The <c>feature</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<CustomerEntitlementRead> RetrieveForCustomerAsync(
        string idOrExternalId,
        string feature,
        EntitlementsRetrieveForCustomerOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Check an entitlement (GET)
    /// </summary>
    /// <remarks>
    /// The <c>GET</c> form of <c>POST …/entitlements/check</c>, its inputs as query parameters: <c>resource</c>
    /// (an id) or <c>resource[type]</c> and <c>resource[key]</c>, and <c>attributes[&lt;type&gt;.&lt;attribute&gt;]=&lt;value&gt;</c>.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="feature">The <c>feature</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<EntitlementCheck> CheckByQueryAsync(
        string idOrExternalId,
        string feature,
        EntitlementsCheckByQueryOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Report usage counted by your app
    /// </summary>
    /// <remarks>
    /// For a limit your app counts: <c>set</c> the count, or <c>add</c> to it, for the customer or one
    /// resource. An <c>Idempotency-Key</c> is required and kept with the count for the tenant's retention
    /// (7 days by default): a retry answers its first count, applying nothing. A report older than
    /// the last <c>set</c> is recorded and changes nothing.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="feature">The <c>feature</c> path parameter.</param>
    /// <param name="reportUsage">The request body.</param>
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
    Task<AppCount> ReportUsageAsync(
        string idOrExternalId,
        string feature,
        ReportUsage reportUsage,
        EntitlementsReportUsageOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get an entitlement
    /// </summary>
    /// <remarks>
    /// The open version of a row, whatever owns it: a feature's defaults, a plan version, an add-on,
    /// a subscription or a customer. A revoked row is not found; its history still reads.
    /// </remarks>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<Entitlement> RetrieveAsync(
        string id,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List an entitlement's history
    /// </summary>
    /// <remarks>
    /// Every version of the row, newest first: each edit revoked the version before it, and a
    /// revoked row's last version carries <c>revoked_at</c> and <c>revoked_by</c>.
    /// </remarks>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Awaited, the first <see cref="EntitlementsListHistoryPage"/>; enumerated with <c>await foreach</c>,
    /// every item of every page, each page fetched as the enumeration reaches it.</returns>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    AsyncPager<EntitlementsListHistoryPage, Entitlement> ListHistoryAsync(
        string id,
        EntitlementsListHistoryOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List what a subscription grants
    /// </summary>
    /// <remarks>
    /// Each feature the subscription includes, with the value deciding at its level (another
    /// subscription's when it decides, this one's own then in <c>own_grant</c>), its policy and its usage,
    /// then the features no subscription includes (defaults and overrides). Not paged: a tenant's
    /// features are its catalog.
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
    Task<SubscriptionEntitlementList> ListForSubscriptionAsync(
        string idOrExternalId,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get what a subscription grants of a feature
    /// </summary>
    /// <remarks>
    /// The feature (code or id) as the subscription's list reads it: one entry per level it is
    /// included at, sorted by resource. A feature the list does not hold is not found.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="feature">The <c>feature</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<SubscriptionEntitlementList> RetrieveForSubscriptionAsync(
        string idOrExternalId,
        string feature,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>entitlements</c> operations, returning the status and headers of the response with its body.</summary>
public interface IEntitlementsApiWithRawResponse
{
    /// <summary>The <c>overrides</c> operations, returning the status and headers of the response with its body.</summary>
    IEntitlementsOverridesApiWithRawResponse Overrides { get; }

    /// <summary><see cref="IEntitlementsApi.ListForCustomerAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<EntitlementSnapshot>> ListForCustomerAsync(
        string idOrExternalId,
        EntitlementsListForCustomerOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IEntitlementsApi.CheckAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="checkEntitlement">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<EntitlementCheck>> CheckAsync(
        string idOrExternalId,
        CheckEntitlement checkEntitlement,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IEntitlementsApi.RetrieveForCustomerAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="feature">The <c>feature</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<CustomerEntitlementRead>> RetrieveForCustomerAsync(
        string idOrExternalId,
        string feature,
        EntitlementsRetrieveForCustomerOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IEntitlementsApi.CheckByQueryAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="feature">The <c>feature</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<EntitlementCheck>> CheckByQueryAsync(
        string idOrExternalId,
        string feature,
        EntitlementsCheckByQueryOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IEntitlementsApi.ReportUsageAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="feature">The <c>feature</c> path parameter.</param>
    /// <param name="reportUsage">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<AppCount>> ReportUsageAsync(
        string idOrExternalId,
        string feature,
        ReportUsage reportUsage,
        EntitlementsReportUsageOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IEntitlementsApi.RetrieveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Entitlement>> RetrieveAsync(
        string id,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>The single request of a page of <see cref="IEntitlementsApi.ListHistoryAsync"/>, with the status and headers of the response.</summary>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<EntitlementHistory>> ListHistoryAsync(
        string id,
        EntitlementsListHistoryOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IEntitlementsApi.ListForSubscriptionAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<SubscriptionEntitlementList>> ListForSubscriptionAsync(
        string idOrExternalId,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IEntitlementsApi.RetrieveForSubscriptionAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="feature">The <c>feature</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<SubscriptionEntitlementList>> RetrieveForSubscriptionAsync(
        string idOrExternalId,
        string feature,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>entitlements</c> operations. Get it from <see cref="MeteroidClient.Entitlements"/>.</summary>
public sealed partial class EntitlementsApi : IEntitlementsApi
{
    internal EntitlementsApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
        Overrides = new(transport);
    }

    /// <inheritdoc cref="IEntitlementsApi.WithRawResponse"/>
    public EntitlementsApiWithRawResponse WithRawResponse { get; }

    IEntitlementsApiWithRawResponse IEntitlementsApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc cref="IEntitlementsApi.Overrides"/>
    public EntitlementsOverridesApi Overrides { get; }

    IEntitlementsOverridesApi IEntitlementsApi.Overrides => Overrides;

    /// <inheritdoc/>
    public async Task<EntitlementSnapshot> ListForCustomerAsync(
        string idOrExternalId,
        EntitlementsListForCustomerOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .ListForCustomerAsync(idOrExternalId, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<EntitlementCheck> CheckAsync(
        string idOrExternalId,
        CheckEntitlement checkEntitlement,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .CheckAsync(idOrExternalId, checkEntitlement, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<CustomerEntitlementRead> RetrieveForCustomerAsync(
        string idOrExternalId,
        string feature,
        EntitlementsRetrieveForCustomerOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RetrieveForCustomerAsync(idOrExternalId, feature, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<EntitlementCheck> CheckByQueryAsync(
        string idOrExternalId,
        string feature,
        EntitlementsCheckByQueryOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .CheckByQueryAsync(idOrExternalId, feature, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<AppCount> ReportUsageAsync(
        string idOrExternalId,
        string feature,
        ReportUsage reportUsage,
        EntitlementsReportUsageOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .ReportUsageAsync(idOrExternalId, feature, reportUsage, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<Entitlement> RetrieveAsync(
        string id,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse.RetrieveAsync(id, requestOptions, cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public AsyncPager<EntitlementsListHistoryPage, Entitlement> ListHistoryAsync(
        string id,
        EntitlementsListHistoryOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(id);
        return Paging.Cursor<EntitlementsListHistoryPage, EntitlementHistory, Entitlement>(
            options?.After,
            (cursor, ct) =>
                WithRawResponse.ListHistoryAsync(id, (options ?? new()) with { After = cursor }, requestOptions, ct),
            (body, items, next) => new(body, items, next),
            body => body.Data,
            body => body.HasMore,
            (body, _) => body.NextCursor,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<SubscriptionEntitlementList> ListForSubscriptionAsync(
        string idOrExternalId,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .ListForSubscriptionAsync(idOrExternalId, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<SubscriptionEntitlementList> RetrieveForSubscriptionAsync(
        string idOrExternalId,
        string feature,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RetrieveForSubscriptionAsync(idOrExternalId, feature, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>entitlements</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class EntitlementsApiWithRawResponse : IEntitlementsApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal EntitlementsApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
        Overrides = new(transport);
    }

    /// <inheritdoc cref="IEntitlementsApiWithRawResponse.Overrides"/>
    public EntitlementsOverridesApiWithRawResponse Overrides { get; }

    IEntitlementsOverridesApiWithRawResponse IEntitlementsApiWithRawResponse.Overrides => Overrides;

    /// <inheritdoc/>
    public Task<ApiResponse<EntitlementSnapshot>> ListForCustomerAsync(
        string idOrExternalId,
        EntitlementsListForCustomerOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/entitlements",
            "entitlements.list_for_customer"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.AddQuery("resource", options?.Resource);
        request.AddQuery("resource[type]", options?.ResourceType);
        request.AddQuery("resource[key]", options?.ResourceKey);
        request.AddStructuredQuery(
            "attributes",
            options?.Attributes,
            MeteroidJsonContext.Default.JsonDictionaryStringString,
            true,
            true
        );
        request.SetHeader("If-None-Match", options?.IfNoneMatch);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.EntitlementSnapshot,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<EntitlementCheck>> CheckAsync(
        string idOrExternalId,
        CheckEntitlement checkEntitlement,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(checkEntitlement);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/entitlements/check",
            "entitlements.check"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.SetJsonBody(checkEntitlement, MeteroidJsonContext.Default.CheckEntitlement);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.EntitlementCheck,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<CustomerEntitlementRead>> RetrieveForCustomerAsync(
        string idOrExternalId,
        string feature,
        EntitlementsRetrieveForCustomerOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentException.ThrowIfNullOrEmpty(feature);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/entitlements/{Uri.EscapeDataString(feature)}",
            "entitlements.retrieve_for_customer"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.AddQuery("resource", options?.Resource);
        request.AddQuery("resource[type]", options?.ResourceType);
        request.AddQuery("resource[key]", options?.ResourceKey);
        request.AddStructuredQuery(
            "attributes",
            options?.Attributes,
            MeteroidJsonContext.Default.JsonDictionaryStringString,
            true,
            true
        );
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.CustomerEntitlementRead,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<EntitlementCheck>> CheckByQueryAsync(
        string idOrExternalId,
        string feature,
        EntitlementsCheckByQueryOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentException.ThrowIfNullOrEmpty(feature);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/entitlements/{Uri.EscapeDataString(feature)}/check",
            "entitlements.check_by_query"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.AddQuery("requested", options?.Requested);
        request.AddQuery("current_count", options?.CurrentCount);
        request.AddQuery("explain", options?.Explain);
        request.AddQuery("resource", options?.Resource);
        request.AddQuery("resource[type]", options?.ResourceType);
        request.AddQuery("resource[key]", options?.ResourceKey);
        request.AddStructuredQuery(
            "attributes",
            options?.Attributes,
            MeteroidJsonContext.Default.JsonDictionaryStringString,
            true,
            true
        );
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.EntitlementCheck,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<AppCount>> ReportUsageAsync(
        string idOrExternalId,
        string feature,
        ReportUsage reportUsage,
        EntitlementsReportUsageOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentException.ThrowIfNullOrEmpty(feature);
        ArgumentNullException.ThrowIfNull(reportUsage);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/entitlements/{Uri.EscapeDataString(feature)}/usage",
            "entitlements.report_usage"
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
        request.SetJsonBody(reportUsage, MeteroidJsonContext.Default.ReportUsage);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.AppCount,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Entitlement>> RetrieveAsync(
        string id,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(id);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/entitlements/{Uri.EscapeDataString(id)}",
            "entitlements.retrieve"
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
            MeteroidJsonContext.Default.Entitlement,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<EntitlementHistory>> ListHistoryAsync(
        string id,
        EntitlementsListHistoryOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(id);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/entitlements/{Uri.EscapeDataString(id)}/history",
            "entitlements.list_history"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.AddQuery("limit", options?.Limit);
        request.AddQuery("after", options?.After);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.EntitlementHistory,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<SubscriptionEntitlementList>> ListForSubscriptionAsync(
        string idOrExternalId,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/entitlements",
            "entitlements.list_for_subscription"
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
            MeteroidJsonContext.Default.SubscriptionEntitlementList,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<SubscriptionEntitlementList>> RetrieveForSubscriptionAsync(
        string idOrExternalId,
        string feature,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentException.ThrowIfNullOrEmpty(feature);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/entitlements/{Uri.EscapeDataString(feature)}",
            "entitlements.retrieve_for_subscription"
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
            MeteroidJsonContext.Default.SubscriptionEntitlementList,
            requestOptions,
            cancellationToken
        );
    }
}

/// <summary>A page of <see cref="EntitlementsApi.ListHistoryAsync"/>: its <see cref="EntitlementHistory"/> body,
/// whose properties it repeats, and the paging members.</summary>
public sealed class EntitlementsListHistoryPage : Page<EntitlementsListHistoryPage, EntitlementHistory, Entitlement>
{
    /// <summary>A page of <paramref name="items"/> from <paramref name="body"/>, for fakes of the operation in tests.</summary>
    /// <param name="body">The decoded response body.</param>
    /// <param name="items">The items of the page.</param>
    /// <param name="next">Fetches the next page; <c>null</c> on the last page.</param>
    public EntitlementsListHistoryPage(
        EntitlementHistory body,
        IReadOnlyList<Entitlement> items,
        Func<CancellationToken, Task<EntitlementsListHistoryPage>>? next = null
    )
        : base(body, items, next) { }

    /// <inheritdoc cref="EntitlementHistory.Data"/>
    public IReadOnlyList<Entitlement> Data => Body.Data;

    /// <inheritdoc cref="EntitlementHistory.HasMore"/>
    public bool HasMore => Body.HasMore;

    /// <inheritdoc cref="EntitlementHistory.NextCursor"/>
    public string? NextCursor => Body.NextCursor;
}
