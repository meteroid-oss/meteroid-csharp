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

/// <summary>The <c>events</c> operations, as <see cref="IMeteroidClient.Events"/> exposes them; mock it in tests.</summary>
public interface IEventsApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    IEventsApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Ingest events
    /// </summary>
    /// <remarks>
    /// <para>
    /// 1 to 500 events a request, the body 1 MB at most. Properties are stored as text (<c>1048576</c>,
    /// <c>true</c>).
    /// </para>
    /// <para>
    /// Events are deduplicated by <c>event_id</c> and <c>customer</c> for 35 days: the first copy is kept,
    /// later ones are ignored even if they differ. An event dated in an invoiced period is stored
    /// but never billed.
    /// </para>
    /// <para>
    /// One rejected event refuses the whole batch (<c>422 validation_failed</c>, each at its pointer in
    /// <c>errors</c>, like <c>/events/3/customer</c>); resending the fixed batch is safe. With
    /// <c>allow_partial_failures</c>, the others are ingested and <c>rejected</c> lists the refused ones.
    /// </para>
    /// </remarks>
    /// <param name="ingestEvents">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ConflictException">409: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ApiException">413: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<IngestEventsResult> IngestAsync(
        IngestEvents ingestEvents,
        EventsIngestOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Ingest Segment events
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// For Segment's Webhooks (Actions) destination: one <c>track</c> event or up to 4,000, the body
    /// 1 MB at most. <c>messageId</c> is the <c>event_id</c>, <c>event</c> the code, and the customer the alias in
    /// <c>context.groupId</c> (or <c>groupId</c>), or in <c>userId</c> with <c>customer=user</c>. Timestamps follow
    /// <c>/events/ingest</c>.
    /// </para>
    /// <para>
    /// <c>rejected</c> lists refused events at their pointer (<c>/3/userId</c>). A <c>429</c> ingests nothing;
    /// after a <c>503</c>, <c>detail</c> names the first event not ingested. Resending is safe: events are
    /// deduplicated by <c>messageId</c> and customer for 35 days. Pick <c>customer</c> once per source, or
    /// the same events are billed again to other customers.
    /// </para>
    /// </remarks>
    /// <param name="segmentTrackEvent">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ConflictException">409: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ApiException">413: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<IngestEventsResult> IngestSegmentAsync(
        List<SegmentTrackEvent> segmentTrackEvent,
        EventsIngestSegmentOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Amend an event
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// Replaces an ingested event's timestamp and properties, asynchronously. To change its code or
    /// customer, void it and send a new one. Only for events ingested in the last 35 days, neither
    /// timestamp in an invoiced period; tenants keeping the last copy of events resend instead. A
    /// just-ingested event can answer <c>404</c>: wait for one change to show before the next (the
    /// latest <c>ingested_at</c> wins).
    /// </para>
    /// </remarks>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="amendEvent">The request body.</param>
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
    Task<EventChange> AmendAsync(
        string id,
        AmendEvent amendEvent,
        EventsAmendOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Void an event
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// Voids an ingested event, asynchronously. Only for events ingested in the last 35 days,
    /// outside an invoiced period; tenants keeping the last copy of events resend instead. A
    /// just-ingested event, or a retried void already applied, can answer <c>404</c>: wait for one
    /// change to show before the next.
    /// </para>
    /// </remarks>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="voidEvent">The request body.</param>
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
    Task<EventChange> VoidAsync(
        string id,
        VoidEvent voidEvent,
        EventsVoidOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>events</c> operations, returning the status and headers of the response with its body.</summary>
public interface IEventsApiWithRawResponse
{
    /// <summary><see cref="IEventsApi.IngestAsync"/>, with the status and headers of the response.</summary>
    /// <param name="ingestEvents">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<IngestEventsResult>> IngestAsync(
        IngestEvents ingestEvents,
        EventsIngestOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IEventsApi.IngestSegmentAsync"/>, with the status and headers of the response.</summary>
    /// <param name="segmentTrackEvent">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<IngestEventsResult>> IngestSegmentAsync(
        List<SegmentTrackEvent> segmentTrackEvent,
        EventsIngestSegmentOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IEventsApi.AmendAsync"/>, with the status and headers of the response.</summary>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="amendEvent">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<EventChange>> AmendAsync(
        string id,
        AmendEvent amendEvent,
        EventsAmendOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IEventsApi.VoidAsync"/>, with the status and headers of the response.</summary>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="voidEvent">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<EventChange>> VoidAsync(
        string id,
        VoidEvent voidEvent,
        EventsVoidOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>events</c> operations. Get it from <see cref="MeteroidClient.Events"/>.</summary>
public sealed partial class EventsApi : IEventsApi
{
    internal EventsApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="IEventsApi.WithRawResponse"/>
    public EventsApiWithRawResponse WithRawResponse { get; }

    IEventsApiWithRawResponse IEventsApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public async Task<IngestEventsResult> IngestAsync(
        IngestEvents ingestEvents,
        EventsIngestOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .IngestAsync(ingestEvents, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<IngestEventsResult> IngestSegmentAsync(
        List<SegmentTrackEvent> segmentTrackEvent,
        EventsIngestSegmentOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .IngestSegmentAsync(segmentTrackEvent, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<EventChange> AmendAsync(
        string id,
        AmendEvent amendEvent,
        EventsAmendOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .AmendAsync(id, amendEvent, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<EventChange> VoidAsync(
        string id,
        VoidEvent voidEvent,
        EventsVoidOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .VoidAsync(id, voidEvent, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>events</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class EventsApiWithRawResponse : IEventsApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal EventsApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<IngestEventsResult>> IngestAsync(
        IngestEvents ingestEvents,
        EventsIngestOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(ingestEvents);

        var request = new ApiRequest(HttpMethod.Post, "/api/v2/events/ingest", "events.ingest");
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("409", MeteroidJsonContext.Default.Problem),
            new("413", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.SetHeader("Idempotency-Key", options?.IdempotencyKey);
        request.SetJsonBody(ingestEvents, MeteroidJsonContext.Default.IngestEvents);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.IngestEventsResult,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<IngestEventsResult>> IngestSegmentAsync(
        List<SegmentTrackEvent> segmentTrackEvent,
        EventsIngestSegmentOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(segmentTrackEvent);

        var request = new ApiRequest(HttpMethod.Post, "/api/v2/events/segment", "events.ingest_segment");
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("409", MeteroidJsonContext.Default.Problem),
            new("413", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.AddQuery("customer", options?.Customer);
        request.AddQuery("allow_backfilling", options?.AllowBackfilling);
        request.SetHeader("Idempotency-Key", options?.IdempotencyKey);
        request.SetJsonBody(segmentTrackEvent, MeteroidJsonContext.Default.JsonListSegmentTrackEvent);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.IngestEventsResult,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<EventChange>> AmendAsync(
        string id,
        AmendEvent amendEvent,
        EventsAmendOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(id);
        ArgumentNullException.ThrowIfNull(amendEvent);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/events/{Uri.EscapeDataString(id)}/amend",
            "events.amend"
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
        request.SetJsonBody(amendEvent, MeteroidJsonContext.Default.AmendEvent);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.EventChange,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<EventChange>> VoidAsync(
        string id,
        VoidEvent voidEvent,
        EventsVoidOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(id);
        ArgumentNullException.ThrowIfNull(voidEvent);

        var request = new ApiRequest(HttpMethod.Post, $"/api/v2/events/{Uri.EscapeDataString(id)}/void", "events.void");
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
        request.SetJsonBody(voidEvent, MeteroidJsonContext.Default.VoidEvent);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.EventChange,
            requestOptions,
            cancellationToken
        );
    }
}
