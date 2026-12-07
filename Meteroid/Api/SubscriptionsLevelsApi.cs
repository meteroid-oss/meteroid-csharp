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

/// <summary>The <c>subscriptions.levels</c> operations, as <see cref="ISubscriptionsApi.Levels"/> exposes them; mock it in tests.</summary>
public interface ISubscriptionsLevelsApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    ISubscriptionsLevelsApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Change a level
    /// </summary>
    /// <remarks>
    /// Moves a usage-levels charge, named by its product, to another of its levels (<c>included</c>): a
    /// higher level applies at once, prorated; a lower one at the period's end. An <c>Idempotency-Key</c>
    /// is required.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="product">The <c>product</c> path parameter.</param>
    /// <param name="changeLevel">The request body.</param>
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
    Task<ChangeResult> UpdateAsync(
        string idOrExternalId,
        string product,
        ChangeLevel changeLevel,
        SubscriptionsLevelsUpdateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Preview a level change
    /// </summary>
    /// <remarks>
    /// What moving a usage-levels charge, named by its product, to another of its levels
    /// (<c>included</c>) would bill and leave, nothing written. Without <c>when</c> a higher level applies at
    /// once and a lower one at the period's end; a higher level at <c>period_end</c> or a lower one
    /// <c>immediate</c> is refused (<c>422 when_refused</c>). No <c>Idempotency-Key</c> is taken.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="product">The <c>product</c> path parameter.</param>
    /// <param name="changeLevel">The request body.</param>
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
        string product,
        ChangeLevel changeLevel,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>subscriptions.levels</c> operations, returning the status and headers of the response with its body.</summary>
public interface ISubscriptionsLevelsApiWithRawResponse
{
    /// <summary><see cref="ISubscriptionsLevelsApi.UpdateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="product">The <c>product</c> path parameter.</param>
    /// <param name="changeLevel">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ChangeResult>> UpdateAsync(
        string idOrExternalId,
        string product,
        ChangeLevel changeLevel,
        SubscriptionsLevelsUpdateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsLevelsApi.PreviewAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="product">The <c>product</c> path parameter.</param>
    /// <param name="changeLevel">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ChangePreview>> PreviewAsync(
        string idOrExternalId,
        string product,
        ChangeLevel changeLevel,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>subscriptions.levels</c> operations. Get it from <see cref="SubscriptionsApi.Levels"/>.</summary>
public sealed partial class SubscriptionsLevelsApi : ISubscriptionsLevelsApi
{
    internal SubscriptionsLevelsApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="ISubscriptionsLevelsApi.WithRawResponse"/>
    public SubscriptionsLevelsApiWithRawResponse WithRawResponse { get; }

    ISubscriptionsLevelsApiWithRawResponse ISubscriptionsLevelsApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public async Task<ChangeResult> UpdateAsync(
        string idOrExternalId,
        string product,
        ChangeLevel changeLevel,
        SubscriptionsLevelsUpdateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .UpdateAsync(idOrExternalId, product, changeLevel, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<ChangePreview> PreviewAsync(
        string idOrExternalId,
        string product,
        ChangeLevel changeLevel,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .PreviewAsync(idOrExternalId, product, changeLevel, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>subscriptions.levels</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class SubscriptionsLevelsApiWithRawResponse : ISubscriptionsLevelsApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal SubscriptionsLevelsApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<ChangeResult>> UpdateAsync(
        string idOrExternalId,
        string product,
        ChangeLevel changeLevel,
        SubscriptionsLevelsUpdateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentException.ThrowIfNullOrEmpty(product);
        ArgumentNullException.ThrowIfNull(changeLevel);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/levels/{Uri.EscapeDataString(product)}",
            "subscriptions_levels.update"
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
        request.SetHeader("Idempotency-Key", options.IdempotencyKey);
        request.SetJsonBody(changeLevel, MeteroidJsonContext.Default.ChangeLevel);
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
        string product,
        ChangeLevel changeLevel,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentException.ThrowIfNullOrEmpty(product);
        ArgumentNullException.ThrowIfNull(changeLevel);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/levels/{Uri.EscapeDataString(product)}/preview",
            "subscriptions_levels.preview"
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
        request.SetJsonBody(changeLevel, MeteroidJsonContext.Default.ChangeLevel);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.ChangePreview,
            requestOptions,
            cancellationToken
        );
    }
}
