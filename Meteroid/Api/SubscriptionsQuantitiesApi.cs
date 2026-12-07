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

/// <summary>The <c>subscriptions.quantities</c> operations, as <see cref="ISubscriptionsApi.Quantities"/> exposes them; mock it in tests.</summary>
public interface ISubscriptionsQuantitiesApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    ISubscriptionsQuantitiesApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Change a seat count
    /// </summary>
    /// <remarks>
    /// Sets (<c>set</c>) or changes (<c>delta</c>) the count, per the quantity's policies: an immediate
    /// increase is prorated and invoiced; a decrease waits for the period's end unless the quantity
    /// gives unused time back. With <c>activation: on_payment</c>, an increase applies once its invoice
    /// is paid: the answer is <c>pending_payment</c>, the invoice in <c>awaiting_payment</c>.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="quantity">The <c>quantity</c> path parameter.</param>
    /// <param name="changeQuantity">The request body.</param>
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
        string quantity,
        ChangeQuantity changeQuantity,
        SubscriptionsQuantitiesUpdateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Preview a seat change
    /// </summary>
    /// <remarks>
    /// What a <c>set</c> or <c>delta</c> of the count would bill, nothing written: the prorated invoice of an
    /// immediate increase, and the subscription after, with its new count and MRR. The count is
    /// checked against the charge's bounds. With <c>activation: on_payment</c>, the invoice is the one
    /// the increase waits on.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="quantity">The <c>quantity</c> path parameter.</param>
    /// <param name="changeQuantity">The request body.</param>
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
    Task<ChangePreview> PreviewAsync(
        string idOrExternalId,
        string quantity,
        ChangeQuantity changeQuantity,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>subscriptions.quantities</c> operations, returning the status and headers of the response with its body.</summary>
public interface ISubscriptionsQuantitiesApiWithRawResponse
{
    /// <summary><see cref="ISubscriptionsQuantitiesApi.UpdateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="quantity">The <c>quantity</c> path parameter.</param>
    /// <param name="changeQuantity">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ChangeResult>> UpdateAsync(
        string idOrExternalId,
        string quantity,
        ChangeQuantity changeQuantity,
        SubscriptionsQuantitiesUpdateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsQuantitiesApi.PreviewAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="quantity">The <c>quantity</c> path parameter.</param>
    /// <param name="changeQuantity">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ChangePreview>> PreviewAsync(
        string idOrExternalId,
        string quantity,
        ChangeQuantity changeQuantity,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>subscriptions.quantities</c> operations. Get it from <see cref="SubscriptionsApi.Quantities"/>.</summary>
public sealed partial class SubscriptionsQuantitiesApi : ISubscriptionsQuantitiesApi
{
    internal SubscriptionsQuantitiesApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="ISubscriptionsQuantitiesApi.WithRawResponse"/>
    public SubscriptionsQuantitiesApiWithRawResponse WithRawResponse { get; }

    ISubscriptionsQuantitiesApiWithRawResponse ISubscriptionsQuantitiesApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public async Task<ChangeResult> UpdateAsync(
        string idOrExternalId,
        string quantity,
        ChangeQuantity changeQuantity,
        SubscriptionsQuantitiesUpdateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .UpdateAsync(idOrExternalId, quantity, changeQuantity, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<ChangePreview> PreviewAsync(
        string idOrExternalId,
        string quantity,
        ChangeQuantity changeQuantity,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .PreviewAsync(idOrExternalId, quantity, changeQuantity, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>subscriptions.quantities</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class SubscriptionsQuantitiesApiWithRawResponse : ISubscriptionsQuantitiesApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal SubscriptionsQuantitiesApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<ChangeResult>> UpdateAsync(
        string idOrExternalId,
        string quantity,
        ChangeQuantity changeQuantity,
        SubscriptionsQuantitiesUpdateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentException.ThrowIfNullOrEmpty(quantity);
        ArgumentNullException.ThrowIfNull(changeQuantity);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/quantities/{Uri.EscapeDataString(quantity)}",
            "subscriptions_quantities.update"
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
        request.SetJsonBody(changeQuantity, MeteroidJsonContext.Default.ChangeQuantity);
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
        string quantity,
        ChangeQuantity changeQuantity,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentException.ThrowIfNullOrEmpty(quantity);
        ArgumentNullException.ThrowIfNull(changeQuantity);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/quantities/{Uri.EscapeDataString(quantity)}/preview",
            "subscriptions_quantities.preview"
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
        request.SetJsonBody(changeQuantity, MeteroidJsonContext.Default.ChangeQuantity);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.ChangePreview,
            requestOptions,
            cancellationToken
        );
    }
}
