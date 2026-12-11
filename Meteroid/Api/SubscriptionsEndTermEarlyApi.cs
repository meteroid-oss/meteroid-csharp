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

/// <summary>The <c>subscriptions.end_term_early</c> operations, as <see cref="ISubscriptionsApi.EndTermEarly"/> exposes them; mock it in tests.</summary>
public interface ISubscriptionsEndTermEarlyApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    ISubscriptionsEndTermEarlyApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// End a term early
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// Cancels the subscription on a date its contract term does not let it end yet, giving the
    /// reason. A term with an early-termination fee bills it on the final invoice, unless
    /// <c>waive_charges</c>. Refused when the term lets the subscription end then (<c>422</c>): cancel it with
    /// <c>POST …/cancel</c>. An <c>Idempotency-Key</c> is required.
    /// </para>
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="endTermEarlyInput">The request body.</param>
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
    Task<ChangeResult> CreateAsync(
        string idOrExternalId,
        EndTermEarlyInput endTermEarlyInput,
        SubscriptionsEndTermEarlyCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Preview ending a term early
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// What <c>POST …/end-term-early</c> would issue, as <c>POST …/cancel/preview</c> reads a cancellation:
    /// the final invoice and credit note, and what ending the term early bills (<c>early_termination</c>).
    /// </para>
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="endTermEarlyInput">The request body.</param>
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
    Task<ChangePreview> PreviewAsync(
        string idOrExternalId,
        EndTermEarlyInput endTermEarlyInput,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>subscriptions.end_term_early</c> operations, returning the status and headers of the response with its body.</summary>
public interface ISubscriptionsEndTermEarlyApiWithRawResponse
{
    /// <summary><see cref="ISubscriptionsEndTermEarlyApi.CreateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="endTermEarlyInput">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ChangeResult>> CreateAsync(
        string idOrExternalId,
        EndTermEarlyInput endTermEarlyInput,
        SubscriptionsEndTermEarlyCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsEndTermEarlyApi.PreviewAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="endTermEarlyInput">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ChangePreview>> PreviewAsync(
        string idOrExternalId,
        EndTermEarlyInput endTermEarlyInput,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>subscriptions.end_term_early</c> operations. Get it from <see cref="SubscriptionsApi.EndTermEarly"/>.</summary>
public sealed partial class SubscriptionsEndTermEarlyApi : ISubscriptionsEndTermEarlyApi
{
    internal SubscriptionsEndTermEarlyApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="ISubscriptionsEndTermEarlyApi.WithRawResponse"/>
    public SubscriptionsEndTermEarlyApiWithRawResponse WithRawResponse { get; }

    ISubscriptionsEndTermEarlyApiWithRawResponse ISubscriptionsEndTermEarlyApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public async Task<ChangeResult> CreateAsync(
        string idOrExternalId,
        EndTermEarlyInput endTermEarlyInput,
        SubscriptionsEndTermEarlyCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .CreateAsync(idOrExternalId, endTermEarlyInput, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<ChangePreview> PreviewAsync(
        string idOrExternalId,
        EndTermEarlyInput endTermEarlyInput,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .PreviewAsync(idOrExternalId, endTermEarlyInput, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>subscriptions.end_term_early</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class SubscriptionsEndTermEarlyApiWithRawResponse : ISubscriptionsEndTermEarlyApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal SubscriptionsEndTermEarlyApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<ChangeResult>> CreateAsync(
        string idOrExternalId,
        EndTermEarlyInput endTermEarlyInput,
        SubscriptionsEndTermEarlyCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(endTermEarlyInput);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/end-term-early",
            "subscriptions_end_term_early.create"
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
        request.SetJsonBody(endTermEarlyInput, MeteroidJsonContext.Default.EndTermEarlyInput);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.ChangeResult,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<ChangePreview>> PreviewAsync(
        string idOrExternalId,
        EndTermEarlyInput endTermEarlyInput,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(endTermEarlyInput);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/end-term-early/preview",
            "subscriptions_end_term_early.preview"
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
        request.SetJsonBody(endTermEarlyInput, MeteroidJsonContext.Default.EndTermEarlyInput);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.ChangePreview,
            requestOptions,
            cancellationToken
        );
    }
}
