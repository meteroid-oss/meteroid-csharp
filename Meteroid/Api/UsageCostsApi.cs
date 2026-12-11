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

/// <summary>The <c>usage.costs</c> operations, as <see cref="IUsageApi.Costs"/> exposes them; mock it in tests.</summary>
public interface IUsageCostsApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    IUsageCostsApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Get a customer's usage costs
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// One metric's usage and cost per hour, day or month, split by an event property when asked,
    /// summed across the subscriptions billing it. Per-unit prices and rates by dimension cost
    /// exactly; a price depending on the whole period's usage gives what each bucket adds to it
    /// (<c>exact: false</c>). At most 93 days.
    /// </para>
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
    Task<UsageCosts> ListForCustomerAsync(
        string idOrExternalId,
        UsageCostsApiListForCustomerOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get a subscription's usage costs
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// As a customer's, counting only the events the subscription bills (for a subscription for a
    /// resource, those attributed to it) and only its own billing periods. At most 93 days.
    /// </para>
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
    Task<UsageCosts> ListForSubscriptionAsync(
        string idOrExternalId,
        UsageCostsApiListForSubscriptionOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>usage.costs</c> operations, returning the status and headers of the response with its body.</summary>
public interface IUsageCostsApiWithRawResponse
{
    /// <summary><see cref="IUsageCostsApi.ListForCustomerAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<UsageCosts>> ListForCustomerAsync(
        string idOrExternalId,
        UsageCostsApiListForCustomerOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IUsageCostsApi.ListForSubscriptionAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<UsageCosts>> ListForSubscriptionAsync(
        string idOrExternalId,
        UsageCostsApiListForSubscriptionOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>usage.costs</c> operations. Get it from <see cref="UsageApi.Costs"/>.</summary>
public sealed partial class UsageCostsApi : IUsageCostsApi
{
    internal UsageCostsApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="IUsageCostsApi.WithRawResponse"/>
    public UsageCostsApiWithRawResponse WithRawResponse { get; }

    IUsageCostsApiWithRawResponse IUsageCostsApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public async Task<UsageCosts> ListForCustomerAsync(
        string idOrExternalId,
        UsageCostsApiListForCustomerOptions options,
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
    public async Task<UsageCosts> ListForSubscriptionAsync(
        string idOrExternalId,
        UsageCostsApiListForSubscriptionOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .ListForSubscriptionAsync(idOrExternalId, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>usage.costs</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class UsageCostsApiWithRawResponse : IUsageCostsApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal UsageCostsApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<UsageCosts>> ListForCustomerAsync(
        string idOrExternalId,
        UsageCostsApiListForCustomerOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/usage/costs",
            "usage_costs_api.list_for_customer"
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
        request.AddQuery("metric", options.Metric);
        request.AddQuery("granularity", options.Granularity);
        request.AddQuery("from", options.From);
        request.AddQuery("to", options.To);
        request.AddQuery("group_by", options.GroupBy);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.UsageCosts,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<UsageCosts>> ListForSubscriptionAsync(
        string idOrExternalId,
        UsageCostsApiListForSubscriptionOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/usage/costs",
            "usage_costs_api.list_for_subscription"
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
        request.AddQuery("metric", options.Metric);
        request.AddQuery("granularity", options.Granularity);
        request.AddQuery("from", options.From);
        request.AddQuery("to", options.To);
        request.AddQuery("group_by", options.GroupBy);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.UsageCosts,
            requestOptions,
            cancellationToken
        );
    }
}
