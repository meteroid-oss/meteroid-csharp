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

/// <summary>The <c>usage.events</c> operations, as <see cref="IUsageApi.Events"/> exposes them; mock it in tests.</summary>
public interface IUsageEventsApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    IUsageEventsApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// List a customer's usage events
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// One metric's events, oldest first, paged by cursor, each with the units it adds and its cost
    /// at the price in force. At most 93 days.
    /// </para>
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Awaited, the first <see cref="UsageEventsListForCustomerPage"/>; enumerated with <c>await foreach</c>,
    /// every item of every page, each page fetched as the enumeration reaches it.</returns>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    AsyncPager<UsageEventsListForCustomerPage, UsageEvent> ListForCustomerAsync(
        string idOrExternalId,
        UsageEventsListForCustomerOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List a subscription's usage events
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// The events of one metric the subscription bills, oldest first, paged by cursor: with a usage
    /// filter, the customer's events matching it; without, those no other subscription's filter
    /// claims. At most 93 days.
    /// </para>
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Awaited, the first <see cref="UsageEventsListForSubscriptionPage"/>; enumerated with <c>await foreach</c>,
    /// every item of every page, each page fetched as the enumeration reaches it.</returns>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    AsyncPager<UsageEventsListForSubscriptionPage, UsageEvent> ListForSubscriptionAsync(
        string idOrExternalId,
        UsageEventsListForSubscriptionOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>usage.events</c> operations, returning the status and headers of the response with its body.</summary>
public interface IUsageEventsApiWithRawResponse
{
    /// <summary>The single request of a page of <see cref="IUsageEventsApi.ListForCustomerAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<UsageEventList>> ListForCustomerAsync(
        string idOrExternalId,
        UsageEventsListForCustomerOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>The single request of a page of <see cref="IUsageEventsApi.ListForSubscriptionAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<UsageEventList>> ListForSubscriptionAsync(
        string idOrExternalId,
        UsageEventsListForSubscriptionOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>usage.events</c> operations. Get it from <see cref="UsageApi.Events"/>.</summary>
public sealed partial class UsageEventsApi : IUsageEventsApi
{
    internal UsageEventsApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="IUsageEventsApi.WithRawResponse"/>
    public UsageEventsApiWithRawResponse WithRawResponse { get; }

    IUsageEventsApiWithRawResponse IUsageEventsApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public AsyncPager<UsageEventsListForCustomerPage, UsageEvent> ListForCustomerAsync(
        string idOrExternalId,
        UsageEventsListForCustomerOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(options);
        return Paging.Cursor<UsageEventsListForCustomerPage, UsageEventList, UsageEvent>(
            options.After,
            (cursor, ct) =>
                WithRawResponse.ListForCustomerAsync(
                    idOrExternalId,
                    options with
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

    /// <inheritdoc/>
    public AsyncPager<UsageEventsListForSubscriptionPage, UsageEvent> ListForSubscriptionAsync(
        string idOrExternalId,
        UsageEventsListForSubscriptionOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(options);
        return Paging.Cursor<UsageEventsListForSubscriptionPage, UsageEventList, UsageEvent>(
            options.After,
            (cursor, ct) =>
                WithRawResponse.ListForSubscriptionAsync(
                    idOrExternalId,
                    options with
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

/// <summary>The <c>usage.events</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class UsageEventsApiWithRawResponse : IUsageEventsApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal UsageEventsApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<UsageEventList>> ListForCustomerAsync(
        string idOrExternalId,
        UsageEventsListForCustomerOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/usage/events",
            "usage_events.list_for_customer"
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
        request.AddQuery("from", options.From);
        request.AddQuery("to", options.To);
        request.AddQuery("limit", options.Limit);
        request.AddQuery("after", options.After);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.UsageEventList,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<UsageEventList>> ListForSubscriptionAsync(
        string idOrExternalId,
        UsageEventsListForSubscriptionOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/usage/events",
            "usage_events.list_for_subscription"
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
        request.AddQuery("from", options.From);
        request.AddQuery("to", options.To);
        request.AddQuery("limit", options.Limit);
        request.AddQuery("after", options.After);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.UsageEventList,
            requestOptions,
            cancellationToken
        );
    }
}

/// <summary>A page of <see cref="UsageEventsApi.ListForCustomerAsync"/>: its <see cref="UsageEventList"/> body,
/// whose properties it repeats, and the paging members.</summary>
public sealed class UsageEventsListForCustomerPage : Page<UsageEventsListForCustomerPage, UsageEventList, UsageEvent>
{
    /// <summary>A page of <paramref name="items"/> from <paramref name="body"/>, for fakes of the operation in tests.</summary>
    /// <param name="body">The decoded response body.</param>
    /// <param name="items">The items of the page.</param>
    /// <param name="next">Fetches the next page; <c>null</c> on the last page.</param>
    public UsageEventsListForCustomerPage(
        UsageEventList body,
        IReadOnlyList<UsageEvent> items,
        Func<CancellationToken, Task<UsageEventsListForCustomerPage>>? next = null
    )
        : base(body, items, next) { }

    /// <inheritdoc cref="UsageEventList.Data"/>
    public IReadOnlyList<UsageEvent> Data => Body.Data;

    /// <inheritdoc cref="UsageEventList.HasMore"/>
    public bool HasMore => Body.HasMore;

    /// <inheritdoc cref="UsageEventList.NextCursor"/>
    public string? NextCursor => Body.NextCursor;
}

/// <summary>A page of <see cref="UsageEventsApi.ListForSubscriptionAsync"/>: its <see cref="UsageEventList"/> body,
/// whose properties it repeats, and the paging members.</summary>
public sealed class UsageEventsListForSubscriptionPage
    : Page<UsageEventsListForSubscriptionPage, UsageEventList, UsageEvent>
{
    /// <summary>A page of <paramref name="items"/> from <paramref name="body"/>, for fakes of the operation in tests.</summary>
    /// <param name="body">The decoded response body.</param>
    /// <param name="items">The items of the page.</param>
    /// <param name="next">Fetches the next page; <c>null</c> on the last page.</param>
    public UsageEventsListForSubscriptionPage(
        UsageEventList body,
        IReadOnlyList<UsageEvent> items,
        Func<CancellationToken, Task<UsageEventsListForSubscriptionPage>>? next = null
    )
        : base(body, items, next) { }

    /// <inheritdoc cref="UsageEventList.Data"/>
    public IReadOnlyList<UsageEvent> Data => Body.Data;

    /// <inheritdoc cref="UsageEventList.HasMore"/>
    public bool HasMore => Body.HasMore;

    /// <inheritdoc cref="UsageEventList.NextCursor"/>
    public string? NextCursor => Body.NextCursor;
}
