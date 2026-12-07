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

/// <summary>The <c>subscriptions.coupons</c> operations, as <see cref="ISubscriptionsApi.Coupons"/> exposes them; mock it in tests.</summary>
public interface ISubscriptionsCouponsApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    ISubscriptionsCouponsApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Redeem a coupon on a subscription
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// Redeems a coupon's code on a running subscription (active or in its trial, no cancellation or
    /// plan change pending) now, with every check a code takes: its own discount, or the offer it
    /// gives, from today, discounts from the next period. Counted on the coupon.
    /// </para>
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="redeemCoupon">The request body.</param>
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
    Task<Subscription> RedeemAsync(
        string idOrExternalId,
        RedeemCoupon redeemCoupon,
        SubscriptionsCouponsRedeemOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// End a coupon's redemption on a subscription
    /// </summary>
    /// <remarks>
    /// Ends what the code redeemed on the subscription gives, now: its own discount (and its funded
    /// credit), or every grant of the offer it gave, as ending each grant does. <c>{coupon}</c> is the
    /// coupon's id or its code, as the subscription's <c>coupons</c> list it.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="coupon">The <c>coupon</c> path parameter.</param>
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
    Task<Subscription> EndAsync(
        string idOrExternalId,
        string coupon,
        SubscriptionsCouponsEndOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>subscriptions.coupons</c> operations, returning the status and headers of the response with its body.</summary>
public interface ISubscriptionsCouponsApiWithRawResponse
{
    /// <summary><see cref="ISubscriptionsCouponsApi.RedeemAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="redeemCoupon">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Subscription>> RedeemAsync(
        string idOrExternalId,
        RedeemCoupon redeemCoupon,
        SubscriptionsCouponsRedeemOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsCouponsApi.EndAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="coupon">The <c>coupon</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Subscription>> EndAsync(
        string idOrExternalId,
        string coupon,
        SubscriptionsCouponsEndOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>subscriptions.coupons</c> operations. Get it from <see cref="SubscriptionsApi.Coupons"/>.</summary>
public sealed partial class SubscriptionsCouponsApi : ISubscriptionsCouponsApi
{
    internal SubscriptionsCouponsApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="ISubscriptionsCouponsApi.WithRawResponse"/>
    public SubscriptionsCouponsApiWithRawResponse WithRawResponse { get; }

    ISubscriptionsCouponsApiWithRawResponse ISubscriptionsCouponsApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public async Task<Subscription> RedeemAsync(
        string idOrExternalId,
        RedeemCoupon redeemCoupon,
        SubscriptionsCouponsRedeemOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RedeemAsync(idOrExternalId, redeemCoupon, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<Subscription> EndAsync(
        string idOrExternalId,
        string coupon,
        SubscriptionsCouponsEndOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .EndAsync(idOrExternalId, coupon, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>subscriptions.coupons</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class SubscriptionsCouponsApiWithRawResponse : ISubscriptionsCouponsApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal SubscriptionsCouponsApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Subscription>> RedeemAsync(
        string idOrExternalId,
        RedeemCoupon redeemCoupon,
        SubscriptionsCouponsRedeemOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(redeemCoupon);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/coupons",
            "subscriptions_coupons.redeem"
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
        request.SetJsonBody(redeemCoupon, MeteroidJsonContext.Default.RedeemCoupon);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.Subscription,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Subscription>> EndAsync(
        string idOrExternalId,
        string coupon,
        SubscriptionsCouponsEndOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentException.ThrowIfNullOrEmpty(coupon);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/coupons/{Uri.EscapeDataString(coupon)}/end",
            "subscriptions_coupons.end"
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
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.Subscription,
            requestOptions,
            cancellationToken
        );
    }
}
