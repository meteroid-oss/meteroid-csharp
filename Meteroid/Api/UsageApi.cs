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

/// <summary>The <c>usage</c> operations, as <see cref="IMeteroidClient.Usage"/> exposes them; mock it in tests.</summary>
public interface IUsageApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    IUsageApiWithRawResponse WithRawResponse { get; }

    /// <summary>The <c>costs</c> operations.</summary>
    IUsageCostsApi Costs { get; }

    /// <summary>The <c>events</c> operations.</summary>
    IUsageEventsApi Events { get; }

    /// <summary>
    /// Get a customer's usage
    /// </summary>
    /// <remarks>
    /// Its usage of each live metric (or of <c>metric</c>) over <c>[from, to)</c>, across its subscriptions,
    /// split by the metric's dimensions; 366 days at most. Counts towards the usage reads' rate limit.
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
    Task<UsageReport> RetrieveForCustomerAsync(
        string idOrExternalId,
        UsageRetrieveForCustomerOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get a customer's unattributed usage
    /// </summary>
    /// <remarks>
    /// Its usage no subscription bills: while only subscriptions for resources price a metric (none
    /// for the customer itself), the events attributed to none of their resources.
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
    Task<UnattributedUsage> RetrieveUnattributedAsync(
        string idOrExternalId,
        UsageRetrieveUnattributedOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get a subscription's usage
    /// </summary>
    /// <remarks>
    /// Usage of each metric it bills over <c>[from, to)</c>, the current period by default. For the
    /// current period it also carries, in beta, the costs so far and where the period is heading
    /// (<c>projected_quantity</c>, <c>projected_costs</c>, <c>projected_totals</c>). That reading, quantities
    /// included, is shared for up to 30 seconds (<c>computed_at</c>); sending events drops it, but
    /// metering takes a few seconds to count them. To poll for events just sent, pass <c>from</c> and
    /// <c>to</c>: a range is read afresh each time. Counts towards the usage reads' rate limit.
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
    Task<UsageReport> RetrieveForSubscriptionAsync(
        string idOrExternalId,
        UsageRetrieveForSubscriptionOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Estimate an event's fee
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// What the event would add to the subscription's next invoice if ingested now, given this
    /// period's usage; nothing is written. With tiers, volumes or packages, it is what the period's
    /// price gains with the event. Before discounts, credits and tax. Counts towards the usage reads'
    /// rate limit.
    /// </para>
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="estimateUsage">The request body.</param>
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
    Task<UsageEstimate> EstimateAsync(
        string idOrExternalId,
        EstimateUsage estimateUsage,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get the usage summary
    /// </summary>
    /// <remarks>
    /// The tenant's usage of each live metric (or of <c>metric</c>) over <c>[from, to)</c>, all customers
    /// together; 366 days at most. Counts towards the usage reads' rate limit.
    /// </remarks>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<UsageReport> RetrieveSummaryAsync(
        UsageRetrieveSummaryOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>usage</c> operations, returning the status and headers of the response with its body.</summary>
public interface IUsageApiWithRawResponse
{
    /// <summary>The <c>costs</c> operations, returning the status and headers of the response with its body.</summary>
    IUsageCostsApiWithRawResponse Costs { get; }

    /// <summary>The <c>events</c> operations, returning the status and headers of the response with its body.</summary>
    IUsageEventsApiWithRawResponse Events { get; }

    /// <summary><see cref="IUsageApi.RetrieveForCustomerAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<UsageReport>> RetrieveForCustomerAsync(
        string idOrExternalId,
        UsageRetrieveForCustomerOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IUsageApi.RetrieveUnattributedAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<UnattributedUsage>> RetrieveUnattributedAsync(
        string idOrExternalId,
        UsageRetrieveUnattributedOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IUsageApi.RetrieveForSubscriptionAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<UsageReport>> RetrieveForSubscriptionAsync(
        string idOrExternalId,
        UsageRetrieveForSubscriptionOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IUsageApi.EstimateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="estimateUsage">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<UsageEstimate>> EstimateAsync(
        string idOrExternalId,
        EstimateUsage estimateUsage,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IUsageApi.RetrieveSummaryAsync"/>, with the status and headers of the response.</summary>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<UsageReport>> RetrieveSummaryAsync(
        UsageRetrieveSummaryOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>usage</c> operations. Get it from <see cref="MeteroidClient.Usage"/>.</summary>
public sealed partial class UsageApi : IUsageApi
{
    internal UsageApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
        Costs = new(transport);
        Events = new(transport);
    }

    /// <inheritdoc cref="IUsageApi.WithRawResponse"/>
    public UsageApiWithRawResponse WithRawResponse { get; }

    IUsageApiWithRawResponse IUsageApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc cref="IUsageApi.Costs"/>
    public UsageCostsApi Costs { get; }

    IUsageCostsApi IUsageApi.Costs => Costs;

    /// <inheritdoc cref="IUsageApi.Events"/>
    public UsageEventsApi Events { get; }

    IUsageEventsApi IUsageApi.Events => Events;

    /// <inheritdoc/>
    public async Task<UsageReport> RetrieveForCustomerAsync(
        string idOrExternalId,
        UsageRetrieveForCustomerOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RetrieveForCustomerAsync(idOrExternalId, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<UnattributedUsage> RetrieveUnattributedAsync(
        string idOrExternalId,
        UsageRetrieveUnattributedOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RetrieveUnattributedAsync(idOrExternalId, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<UsageReport> RetrieveForSubscriptionAsync(
        string idOrExternalId,
        UsageRetrieveForSubscriptionOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RetrieveForSubscriptionAsync(idOrExternalId, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<UsageEstimate> EstimateAsync(
        string idOrExternalId,
        EstimateUsage estimateUsage,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .EstimateAsync(idOrExternalId, estimateUsage, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<UsageReport> RetrieveSummaryAsync(
        UsageRetrieveSummaryOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RetrieveSummaryAsync(options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>usage</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class UsageApiWithRawResponse : IUsageApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal UsageApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
        Costs = new(transport);
        Events = new(transport);
    }

    /// <inheritdoc cref="IUsageApiWithRawResponse.Costs"/>
    public UsageCostsApiWithRawResponse Costs { get; }

    IUsageCostsApiWithRawResponse IUsageApiWithRawResponse.Costs => Costs;

    /// <inheritdoc cref="IUsageApiWithRawResponse.Events"/>
    public UsageEventsApiWithRawResponse Events { get; }

    IUsageEventsApiWithRawResponse IUsageApiWithRawResponse.Events => Events;

    /// <inheritdoc/>
    public Task<ApiResponse<UsageReport>> RetrieveForCustomerAsync(
        string idOrExternalId,
        UsageRetrieveForCustomerOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/usage",
            "usage.retrieve_for_customer"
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
        request.AddQuery("from", options.From);
        request.AddQuery("to", options.To);
        request.AddQuery("metric", options.Metric);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.UsageReport,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<UnattributedUsage>> RetrieveUnattributedAsync(
        string idOrExternalId,
        UsageRetrieveUnattributedOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/usage/unattributed",
            "usage.retrieve_unattributed"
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
        request.AddQuery("from", options?.From);
        request.AddQuery("to", options?.To);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.UnattributedUsage,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<UsageReport>> RetrieveForSubscriptionAsync(
        string idOrExternalId,
        UsageRetrieveForSubscriptionOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/usage",
            "usage.retrieve_for_subscription"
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
        request.AddQuery("from", options?.From);
        request.AddQuery("to", options?.To);
        request.AddQuery("metric", options?.Metric);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.UsageReport,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<UsageEstimate>> EstimateAsync(
        string idOrExternalId,
        EstimateUsage estimateUsage,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(estimateUsage);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/usage/estimate",
            "usage.estimate"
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
        request.SetJsonBody(estimateUsage, MeteroidJsonContext.Default.EstimateUsage);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.UsageEstimate,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<UsageReport>> RetrieveSummaryAsync(
        UsageRetrieveSummaryOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(HttpMethod.Get, "/api/v2/usage/summary", "usage.retrieve_summary");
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
        request.AddQuery("from", options.From);
        request.AddQuery("to", options.To);
        request.AddQuery("metric", options.Metric);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.UsageReport,
            requestOptions,
            cancellationToken
        );
    }
}
