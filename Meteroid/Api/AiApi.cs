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
    /// For LiteLLM's generic API logger (<c>callbacks: ["generic_api"]</c>): a JSON array
    /// (<c>json_array</c>), one payload (<c>single</c>) or NDJSON. Each successful call becomes one
    /// <c>llm_tokens</c> event per token class, <c>event_id</c> <c>&lt;litellm_call_id&gt;:&lt;class&gt;</c>, so a resent batch
    /// bills once. <c>Meteroid-Customer-From</c> names where the customer's external id is (default
    /// <c>customer_org_alias,end_user,team_alias</c>; also <c>customer_member_id</c>, <c>team_id</c>, <c>user_id</c>,
    /// <c>key_alias</c>); <c>Meteroid-Event-Code</c> sets the event code. Payloads with no known customer are
    /// in <c>rejected</c>.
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
    /// Bills the LLM calls in an AI gateway's OTLP/HTTP trace export (endpoint
    /// <c>/api/v2/events/otlp</c>): protobuf or JSON, gzipped or not, answered in kind. Each span with
    /// <c>gen_ai.usage.*</c> token attributes becomes one <c>llm_tokens</c> event per token class, <c>event_id</c>
    /// <c>&lt;request id&gt;:&lt;class&gt;</c>, so a resent batch bills once. Other spans are ignored.
    /// </para>
    /// <para>
    /// - <c>Meteroid-Customer-From</c>: attributes holding the customer's external id (default
    ///   <c>meteroid.customer</c>, then LiteLLM's organization alias, end user and team alias).
    /// - <c>Meteroid-Request-Id-From</c>: default <c>litellm.call_id</c>, <c>gen_ai.request.id</c>, else
    ///   <c>&lt;trace id&gt;-</c>.
    /// - <c>Meteroid-Event-Code</c>: another event code.
    /// - <c>Meteroid-Input-Excludes-Cache</c>: providers (<c>gen_ai.provider.name</c>, <c>*</c> for all) whose
    ///   input tokens exclude the cache.
    /// </para>
    /// <para>
    /// Spans with no known customer are counted in <c>partialSuccess.rejectedSpans</c>.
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
