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

/// <summary>The <c>ai</c> operations, as <see cref="IMeteroidClient.Ai"/> exposes them; mock it in tests.</summary>
public interface IAiApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    IAiApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Ingest LiteLLM logs
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// Bills the calls LiteLLM's generic API logger sends, one <c>llm_tokens</c> event per token class,
    /// keyed by call id and start time so a resent batch bills once. <c>Meteroid-Customer-From</c> picks
    /// the customer's identity, <c>customer_org_alias,team_id</c> by default.
    /// </para>
    /// </remarks>
    /// <param name="body">The request body.</param>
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
    Task<LitellmIngestResult> IngestLitellmLogsAsync(
        List<Dictionary<string, JsonNode>> body,
        AiIngestLitellmLogsOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Export OTLP traces
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// Bills the LLM spans of an OTLP/HTTP trace export, one <c>llm_tokens</c> event per token class,
    /// keyed by request id and span start so a resent batch bills once. The <c>Meteroid-*</c> headers
    /// choose where the customer and request id are read, by default <c>meteroid.customer</c>, then
    /// LiteLLM's organization alias and team id.
    /// </para>
    /// </remarks>
    /// <param name="body">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ConflictException">409: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ApiException">413, 415: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ApiException">413, 415: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<string> ExportTracesAsync(
        string body,
        AiExportTracesOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>ai</c> operations, returning the status and headers of the response with its body.</summary>
public interface IAiApiWithRawResponse
{
    /// <summary><see cref="IAiApi.IngestLitellmLogsAsync"/>, with the status and headers of the response.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<LitellmIngestResult>> IngestLitellmLogsAsync(
        List<Dictionary<string, JsonNode>> body,
        AiIngestLitellmLogsOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IAiApi.ExportTracesAsync"/>, with the status and headers of the response.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<string>> ExportTracesAsync(
        string body,
        AiExportTracesOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>ai</c> operations. Get it from <see cref="MeteroidClient.Ai"/>.</summary>
public sealed partial class AiApi : IAiApi
{
    internal AiApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="IAiApi.WithRawResponse"/>
    public AiApiWithRawResponse WithRawResponse { get; }

    IAiApiWithRawResponse IAiApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public async Task<LitellmIngestResult> IngestLitellmLogsAsync(
        List<Dictionary<string, JsonNode>> body,
        AiIngestLitellmLogsOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .IngestLitellmLogsAsync(body, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<string> ExportTracesAsync(
        string body,
        AiExportTracesOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .ExportTracesAsync(body, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>ai</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class AiApiWithRawResponse : IAiApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal AiApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<LitellmIngestResult>> IngestLitellmLogsAsync(
        List<Dictionary<string, JsonNode>> body,
        AiIngestLitellmLogsOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(body);

        var request = new ApiRequest(HttpMethod.Post, "/api/v2/events/litellm", "ai.ingest_litellm_logs");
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
        request.SetJsonBody(body, MeteroidJsonContext.Default.JsonListDictionaryStringJsonNode);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.LitellmIngestResult,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<string>> ExportTracesAsync(
        string body,
        AiExportTracesOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(body);

        var request = new ApiRequest(HttpMethod.Post, "/api/v2/events/otlp/v1/traces", "ai.export_traces");
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("409", MeteroidJsonContext.Default.Problem),
            new("413", MeteroidJsonContext.Default.Problem),
            new("415", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.SetHeader("Idempotency-Key", options?.IdempotencyKey);
        request.SetJsonBody(body, MeteroidJsonContext.Default.String);
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.String, requestOptions, cancellationToken);
    }
}
