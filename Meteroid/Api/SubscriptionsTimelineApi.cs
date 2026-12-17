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

/// <summary>The <c>subscriptions.timeline</c> operations, as <see cref="ISubscriptionsApi.Timeline"/> exposes them; mock it in tests.</summary>
public interface ISubscriptionsTimelineApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    ISubscriptionsTimelineApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Get a subscription's timeline
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// Its phases, dated add-ons and discounts, its contract term, and the invoices its facts bill
    /// over the next months. A subscription created with phases (its own, its quote's or its plan's
    /// template) lists each of them in order, the one at offset 0 included: from the billing start
    /// (the trial's end when there is one), with its label and every charge price and seat floor it
    /// stated.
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
    Task<Timeline> RetrieveAsync(
        string idOrExternalId,
        SubscriptionsTimelineRetrieveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Edit a subscription's timeline
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// Applies the edits in order in one transaction: all of them or none. Phases start on renewals
    /// (any day when prorated); a phase already started is never rewritten. An <c>Idempotency-Key</c> is
    /// required: an edit adding an add-on would add it twice on a retry. Once applied, an edit whose
    /// timeline cannot be read back answers <c>202</c>.
    /// </para>
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="timelineEdit">The request body.</param>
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
    Task<Timeline> EditAsync(
        string idOrExternalId,
        TimelineEdit timelineEdit,
        SubscriptionsTimelineEditOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Preview a timeline edit
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// What the subscription would bill with the edit applied; nothing is written. Refused as the
    /// edit would be.
    /// </para>
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="timelineEdit">The request body.</param>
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
    Task<TimelinePreview> PreviewAsync(
        string idOrExternalId,
        TimelineEdit timelineEdit,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>subscriptions.timeline</c> operations, returning the status and headers of the response with its body.</summary>
public interface ISubscriptionsTimelineApiWithRawResponse
{
    /// <summary><see cref="ISubscriptionsTimelineApi.RetrieveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Timeline>> RetrieveAsync(
        string idOrExternalId,
        SubscriptionsTimelineRetrieveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsTimelineApi.EditAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="timelineEdit">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Timeline>> EditAsync(
        string idOrExternalId,
        TimelineEdit timelineEdit,
        SubscriptionsTimelineEditOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsTimelineApi.PreviewAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="timelineEdit">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<TimelinePreview>> PreviewAsync(
        string idOrExternalId,
        TimelineEdit timelineEdit,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>subscriptions.timeline</c> operations. Get it from <see cref="SubscriptionsApi.Timeline"/>.</summary>
public sealed partial class SubscriptionsTimelineApi : ISubscriptionsTimelineApi
{
    internal SubscriptionsTimelineApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="ISubscriptionsTimelineApi.WithRawResponse"/>
    public SubscriptionsTimelineApiWithRawResponse WithRawResponse { get; }

    ISubscriptionsTimelineApiWithRawResponse ISubscriptionsTimelineApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public async Task<Timeline> RetrieveAsync(
        string idOrExternalId,
        SubscriptionsTimelineRetrieveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RetrieveAsync(idOrExternalId, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<Timeline> EditAsync(
        string idOrExternalId,
        TimelineEdit timelineEdit,
        SubscriptionsTimelineEditOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .EditAsync(idOrExternalId, timelineEdit, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<TimelinePreview> PreviewAsync(
        string idOrExternalId,
        TimelineEdit timelineEdit,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .PreviewAsync(idOrExternalId, timelineEdit, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>subscriptions.timeline</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class SubscriptionsTimelineApiWithRawResponse : ISubscriptionsTimelineApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal SubscriptionsTimelineApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Timeline>> RetrieveAsync(
        string idOrExternalId,
        SubscriptionsTimelineRetrieveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/timeline",
            "subscriptions_timeline.retrieve"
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
        request.AddQuery("months", options?.Months);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.Timeline,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Timeline>> EditAsync(
        string idOrExternalId,
        TimelineEdit timelineEdit,
        SubscriptionsTimelineEditOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(timelineEdit);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/timeline",
            "subscriptions_timeline.edit"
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
        request.SetJsonBody(timelineEdit, MeteroidJsonContext.Default.TimelineEdit);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.Timeline,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<TimelinePreview>> PreviewAsync(
        string idOrExternalId,
        TimelineEdit timelineEdit,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(timelineEdit);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/timeline/preview",
            "subscriptions_timeline.preview"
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
        request.SetJsonBody(timelineEdit, MeteroidJsonContext.Default.TimelineEdit);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.TimelinePreview,
            requestOptions,
            cancellationToken
        );
    }
}
