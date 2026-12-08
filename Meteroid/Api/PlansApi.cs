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

/// <summary>The <c>plans</c> operations, as <see cref="IMeteroidClient.Plans"/> exposes them; mock it in tests.</summary>
public interface IPlansApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    IPlansApiWithRawResponse WithRawResponse { get; }

    /// <summary>The <c>draft</c> operations.</summary>
    IPlansDraftApi Draft { get; }

    /// <summary>The <c>entitlements</c> operations.</summary>
    IPlansEntitlementsApi Entitlements { get; }

    /// <summary>
    /// List plans
    /// </summary>
    /// <remarks>
    /// The tenant's plans newest first unless <c>order=asc</c>, paged by cursor, each without its versions
    /// (read one with <c>GET /plans/{id_or_code}</c>). Archived plans are left out unless <c>status=archived</c>.
    /// </remarks>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Awaited, the first <see cref="PlansListPage"/>; enumerated with <c>await foreach</c>,
    /// every item of every page, each page fetched as the enumeration reaches it.</returns>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    AsyncPager<PlansListPage, Plan> ListAsync(
        PlansListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create a plan
    /// </summary>
    /// <remarks>
    /// The plan with its first version, a draft, in one transaction. Publish it with
    /// <c>POST /api/v2/plans/{id_or_code}/draft/publish</c>.
    /// </remarks>
    /// <param name="createPlan">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ConflictException">409: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<Plan> CreateAsync(
        CreatePlan createPlan,
        PlansCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get a plan
    /// </summary>
    /// <remarks>
    /// The plan's live fields with one of its versions: the active one by default (the draft of a
    /// plan never published), <c>?version=draft</c>, or <c>?version=&lt;number&gt;</c>.
    /// </remarks>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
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
    Task<Plan> RetrieveAsync(
        string idOrCode,
        PlansRetrieveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update a plan
    /// </summary>
    /// <remarks>
    /// A JSON merge patch of its live fields: name, description, what it is sold for, listing and
    /// start offer, written together or not at all. Versions are written through the draft, the status by <c>…/archive</c> and <c>…/unarchive</c>.
    /// </remarks>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="updatePlan">The request body.</param>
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
    Task<Plan> UpdateAsync(
        string idOrCode,
        UpdatePlan updatePlan,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Archive a plan
    /// </summary>
    /// <remarks>
    /// No longer sold, and off the self-serve ladder; its subscriptions keep it.
    /// </remarks>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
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
    Task<Plan> ArchiveAsync(
        string idOrCode,
        PlansArchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Unarchive a plan
    /// </summary>
    /// <remarks>
    /// Sold again; it does not return to the self-serve ladder by itself.
    /// </remarks>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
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
    Task<Plan> UnarchiveAsync(
        string idOrCode,
        PlansUnarchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List a plan's versions
    /// </summary>
    /// <remarks>
    /// Every version of the plan, newest first unless <c>order=asc</c>, paged by cursor: the published
    /// ones and the draft, each without its charges.
    /// </remarks>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Awaited, the first <see cref="PlansListVersionsPage"/>; enumerated with <c>await foreach</c>,
    /// every item of every page, each page fetched as the enumeration reaches it.</returns>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    AsyncPager<PlansListVersionsPage, PlanVersionSummary> ListVersionsAsync(
        string idOrCode,
        PlansListVersionsOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>plans</c> operations, returning the status and headers of the response with its body.</summary>
public interface IPlansApiWithRawResponse
{
    /// <summary>The <c>draft</c> operations, returning the status and headers of the response with its body.</summary>
    IPlansDraftApiWithRawResponse Draft { get; }

    /// <summary>The <c>entitlements</c> operations, returning the status and headers of the response with its body.</summary>
    IPlansEntitlementsApiWithRawResponse Entitlements { get; }

    /// <summary>The single request of a page of <see cref="IPlansApi.ListAsync"/>, with the status and headers of the response.</summary>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<PlanList>> ListAsync(
        PlansListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IPlansApi.CreateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="createPlan">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Plan>> CreateAsync(
        CreatePlan createPlan,
        PlansCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IPlansApi.RetrieveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Plan>> RetrieveAsync(
        string idOrCode,
        PlansRetrieveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IPlansApi.UpdateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="updatePlan">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Plan>> UpdateAsync(
        string idOrCode,
        UpdatePlan updatePlan,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IPlansApi.ArchiveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Plan>> ArchiveAsync(
        string idOrCode,
        PlansArchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IPlansApi.UnarchiveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Plan>> UnarchiveAsync(
        string idOrCode,
        PlansUnarchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>The single request of a page of <see cref="IPlansApi.ListVersionsAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<PlanVersionList>> ListVersionsAsync(
        string idOrCode,
        PlansListVersionsOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>plans</c> operations. Get it from <see cref="MeteroidClient.Plans"/>.</summary>
public sealed partial class PlansApi : IPlansApi
{
    internal PlansApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
        Draft = new(transport);
        Entitlements = new(transport);
    }

    /// <inheritdoc cref="IPlansApi.WithRawResponse"/>
    public PlansApiWithRawResponse WithRawResponse { get; }

    IPlansApiWithRawResponse IPlansApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc cref="IPlansApi.Draft"/>
    public PlansDraftApi Draft { get; }

    IPlansDraftApi IPlansApi.Draft => Draft;

    /// <inheritdoc cref="IPlansApi.Entitlements"/>
    public PlansEntitlementsApi Entitlements { get; }

    IPlansEntitlementsApi IPlansApi.Entitlements => Entitlements;

    /// <inheritdoc/>
    public AsyncPager<PlansListPage, Plan> ListAsync(
        PlansListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        return Paging.Cursor<PlansListPage, PlanList, Plan>(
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
    public async Task<Plan> CreateAsync(
        CreatePlan createPlan,
        PlansCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .CreateAsync(createPlan, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<Plan> RetrieveAsync(
        string idOrCode,
        PlansRetrieveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RetrieveAsync(idOrCode, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<Plan> UpdateAsync(
        string idOrCode,
        UpdatePlan updatePlan,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .UpdateAsync(idOrCode, updatePlan, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<Plan> ArchiveAsync(
        string idOrCode,
        PlansArchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .ArchiveAsync(idOrCode, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<Plan> UnarchiveAsync(
        string idOrCode,
        PlansUnarchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .UnarchiveAsync(idOrCode, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public AsyncPager<PlansListVersionsPage, PlanVersionSummary> ListVersionsAsync(
        string idOrCode,
        PlansListVersionsOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);
        return Paging.Cursor<PlansListVersionsPage, PlanVersionList, PlanVersionSummary>(
            options?.After,
            (cursor, ct) =>
                WithRawResponse.ListVersionsAsync(
                    idOrCode,
                    (options ?? new()) with
                    {
                        After = cursor,
                    },
                    requestOptions,
                    ct
                ),
            (body, items, next) => new(body, items, next),
            body => body.Data,
            body => body.HasMore,
            (body, _) => body.NextCursor,
            cancellationToken
        );
    }
}

/// <summary>The <c>plans</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class PlansApiWithRawResponse : IPlansApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal PlansApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
        Draft = new(transport);
        Entitlements = new(transport);
    }

    /// <inheritdoc cref="IPlansApiWithRawResponse.Draft"/>
    public PlansDraftApiWithRawResponse Draft { get; }

    IPlansDraftApiWithRawResponse IPlansApiWithRawResponse.Draft => Draft;

    /// <inheritdoc cref="IPlansApiWithRawResponse.Entitlements"/>
    public PlansEntitlementsApiWithRawResponse Entitlements { get; }

    IPlansEntitlementsApiWithRawResponse IPlansApiWithRawResponse.Entitlements => Entitlements;

    /// <inheritdoc/>
    public Task<ApiResponse<PlanList>> ListAsync(
        PlansListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var request = new ApiRequest(HttpMethod.Get, "/api/v2/plans", "plans.list");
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
        request.AddQuery("family", options?.Family);
        request.AddQuery("status", options?.Status);
        request.AddQuery("include_archived", options?.IncludeArchived);
        request.AddQuery("limit", options?.Limit);
        request.AddQuery("after", options?.After);
        request.AddQuery("order", options?.Order);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.PlanList,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Plan>> CreateAsync(
        CreatePlan createPlan,
        PlansCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(createPlan);

        var request = new ApiRequest(HttpMethod.Post, "/api/v2/plans", "plans.create");
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("409", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.SetHeader("Idempotency-Key", options?.IdempotencyKey);
        request.SetJsonBody(createPlan, MeteroidJsonContext.Default.CreatePlan);
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.Plan, requestOptions, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Plan>> RetrieveAsync(
        string idOrCode,
        PlansRetrieveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/plans/{Uri.EscapeDataString(idOrCode)}",
            "plans.retrieve"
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
        request.AddQuery("version", options?.Version);
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.Plan, requestOptions, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Plan>> UpdateAsync(
        string idOrCode,
        UpdatePlan updatePlan,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);
        ArgumentNullException.ThrowIfNull(updatePlan);

        var request = new ApiRequest(
            HttpMethod.Patch,
            $"/api/v2/plans/{Uri.EscapeDataString(idOrCode)}",
            "plans.update"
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
        request.SetJsonBody(updatePlan, MeteroidJsonContext.Default.UpdatePlan);
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.Plan, requestOptions, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Plan>> ArchiveAsync(
        string idOrCode,
        PlansArchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/plans/{Uri.EscapeDataString(idOrCode)}/archive",
            "plans.archive"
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
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.Plan, requestOptions, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Plan>> UnarchiveAsync(
        string idOrCode,
        PlansUnarchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/plans/{Uri.EscapeDataString(idOrCode)}/unarchive",
            "plans.unarchive"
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
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.Plan, requestOptions, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ApiResponse<PlanVersionList>> ListVersionsAsync(
        string idOrCode,
        PlansListVersionsOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/plans/{Uri.EscapeDataString(idOrCode)}/versions",
            "plans.list_versions"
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
        request.AddQuery("order", options?.Order);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.PlanVersionList,
            requestOptions,
            cancellationToken
        );
    }
}

/// <summary>A page of <see cref="PlansApi.ListAsync"/>: its <see cref="PlanList"/> body,
/// whose properties it repeats, and the paging members.</summary>
public sealed class PlansListPage : Page<PlansListPage, PlanList, Plan>
{
    /// <summary>A page of <paramref name="items"/> from <paramref name="body"/>, for fakes of the operation in tests.</summary>
    /// <param name="body">The decoded response body.</param>
    /// <param name="items">The items of the page.</param>
    /// <param name="next">Fetches the next page; <c>null</c> on the last page.</param>
    public PlansListPage(
        PlanList body,
        IReadOnlyList<Plan> items,
        Func<CancellationToken, Task<PlansListPage>>? next = null
    )
        : base(body, items, next) { }

    /// <inheritdoc cref="PlanList.Data"/>
    public IReadOnlyList<Plan> Data => Body.Data;

    /// <inheritdoc cref="PlanList.HasMore"/>
    public bool HasMore => Body.HasMore;

    /// <inheritdoc cref="PlanList.NextCursor"/>
    public string? NextCursor => Body.NextCursor;
}

/// <summary>A page of <see cref="PlansApi.ListVersionsAsync"/>: its <see cref="PlanVersionList"/> body,
/// whose properties it repeats, and the paging members.</summary>
public sealed class PlansListVersionsPage : Page<PlansListVersionsPage, PlanVersionList, PlanVersionSummary>
{
    /// <summary>A page of <paramref name="items"/> from <paramref name="body"/>, for fakes of the operation in tests.</summary>
    /// <param name="body">The decoded response body.</param>
    /// <param name="items">The items of the page.</param>
    /// <param name="next">Fetches the next page; <c>null</c> on the last page.</param>
    public PlansListVersionsPage(
        PlanVersionList body,
        IReadOnlyList<PlanVersionSummary> items,
        Func<CancellationToken, Task<PlansListVersionsPage>>? next = null
    )
        : base(body, items, next) { }

    /// <inheritdoc cref="PlanVersionList.Data"/>
    public IReadOnlyList<PlanVersionSummary> Data => Body.Data;

    /// <inheritdoc cref="PlanVersionList.HasMore"/>
    public bool HasMore => Body.HasMore;

    /// <inheritdoc cref="PlanVersionList.NextCursor"/>
    public string? NextCursor => Body.NextCursor;
}
