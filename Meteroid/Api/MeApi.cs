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

/// <summary>The <c>me</c> operations, as <see cref="IMeteroidClient.Me"/> exposes them; mock it in tests.</summary>
public interface IMeApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    IMeApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Get the calling credentials
    /// </summary>
    /// <remarks>
    /// What the key of the request is: its tenant (environment and currency), its organization and
    /// the key itself (never its secret), and the instance serving it (edition and license). A first
    /// call to check a key works; a restricted key reads it too.
    /// </remarks>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<Caller> RetrieveAsync(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);
}

/// <summary>The <c>me</c> operations, returning the status and headers of the response with its body.</summary>
public interface IMeApiWithRawResponse
{
    /// <summary><see cref="IMeApi.RetrieveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Caller>> RetrieveAsync(
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>me</c> operations. Get it from <see cref="MeteroidClient.Me"/>.</summary>
public sealed partial class MeApi : IMeApi
{
    internal MeApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="IMeApi.WithRawResponse"/>
    public MeApiWithRawResponse WithRawResponse { get; }

    IMeApiWithRawResponse IMeApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public async Task<Caller> RetrieveAsync(
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse.RetrieveAsync(requestOptions, cancellationToken).ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>me</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class MeApiWithRawResponse : IMeApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal MeApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Caller>> RetrieveAsync(
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var request = new ApiRequest(HttpMethod.Get, "/api/v2/me", "me.retrieve");
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.Caller, requestOptions, cancellationToken);
    }
}
