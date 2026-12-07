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

/// <summary>The <c>webhooks.events</c> operations, as <see cref="IWebhooksApi.Events"/> exposes them; mock it in tests.</summary>
public interface IWebhooksEventsApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    IWebhooksEventsApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// List events
    /// </summary>
    /// <remarks>
    /// Every payload sent to your v2 endpoints in the last 30 days (<c>WEBHOOK_RETENTION_DAYS</c> when
    /// self-hosted), newest first, exactly as sent: to catch up after an outage. Events no endpoint
    /// subscribed to, v1-only events and test events are not kept. Needs an unrestricted key.
    /// </remarks>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Awaited, the first <see cref="WebhooksEventsListPage"/>; enumerated with <c>await foreach</c>,
    /// every item of every page, each page fetched as the enumeration reaches it.</returns>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    AsyncPager<WebhooksEventsListPage, WebhookEvent> ListAsync(
        WebhooksEventsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get an event
    /// </summary>
    /// <remarks>
    /// Its payload exactly as its endpoints at a v2 version received it, while it is kept. Needs an
    /// unrestricted key.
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
    Task<WebhookEvent> RetrieveAsync(
        string id,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>webhooks.events</c> operations, returning the status and headers of the response with its body.</summary>
public interface IWebhooksEventsApiWithRawResponse
{
    /// <summary>The single request of a page of <see cref="IWebhooksEventsApi.ListAsync"/>, with the status and headers of the response.</summary>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<WebhookEventList>> ListAsync(
        WebhooksEventsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IWebhooksEventsApi.RetrieveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<WebhookEvent>> RetrieveAsync(
        string id,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>webhooks.events</c> operations. Get it from <see cref="WebhooksApi.Events"/>.</summary>
public sealed partial class WebhooksEventsApi : IWebhooksEventsApi
{
    internal WebhooksEventsApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="IWebhooksEventsApi.WithRawResponse"/>
    public WebhooksEventsApiWithRawResponse WithRawResponse { get; }

    IWebhooksEventsApiWithRawResponse IWebhooksEventsApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public AsyncPager<WebhooksEventsListPage, WebhookEvent> ListAsync(
        WebhooksEventsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        return Paging.Cursor<WebhooksEventsListPage, WebhookEventList, WebhookEvent>(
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
    public async Task<WebhookEvent> RetrieveAsync(
        string id,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse.RetrieveAsync(id, requestOptions, cancellationToken).ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>webhooks.events</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class WebhooksEventsApiWithRawResponse : IWebhooksEventsApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal WebhooksEventsApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<WebhookEventList>> ListAsync(
        WebhooksEventsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var request = new ApiRequest(HttpMethod.Get, "/api/v2/webhooks/events", "webhooks_events.list");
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
        request.AddQuery("limit", options?.Limit);
        request.AddQuery("after", options?.After);
        request.AddQuery("type", options?.Type);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.WebhookEventList,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<WebhookEvent>> RetrieveAsync(
        string id,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(id);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/webhooks/events/{Uri.EscapeDataString(id)}",
            "webhooks_events.retrieve"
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
            MeteroidJsonContext.Default.WebhookEvent,
            requestOptions,
            cancellationToken
        );
    }
}

/// <summary>A page of <see cref="WebhooksEventsApi.ListAsync"/>: its <see cref="WebhookEventList"/> body,
/// whose properties it repeats, and the paging members.</summary>
public sealed class WebhooksEventsListPage : Page<WebhooksEventsListPage, WebhookEventList, WebhookEvent>
{
    /// <summary>A page of <paramref name="items"/> from <paramref name="body"/>, for fakes of the operation in tests.</summary>
    /// <param name="body">The decoded response body.</param>
    /// <param name="items">The items of the page.</param>
    /// <param name="next">Fetches the next page; <c>null</c> on the last page.</param>
    public WebhooksEventsListPage(
        WebhookEventList body,
        IReadOnlyList<WebhookEvent> items,
        Func<CancellationToken, Task<WebhooksEventsListPage>>? next = null
    )
        : base(body, items, next) { }

    /// <inheritdoc cref="WebhookEventList.Data"/>
    public IReadOnlyList<WebhookEvent> Data => Body.Data;

    /// <inheritdoc cref="WebhookEventList.HasMore"/>
    public bool HasMore => Body.HasMore;

    /// <inheritdoc cref="WebhookEventList.NextCursor"/>
    public string? NextCursor => Body.NextCursor;
}
