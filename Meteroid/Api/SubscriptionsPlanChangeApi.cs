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

/// <summary>The <c>subscriptions.plan_change</c> operations, as <see cref="ISubscriptionsApi.PlanChange"/> exposes them; mock it in tests.</summary>
public interface ISubscriptionsPlanChangeApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    ISubscriptionsPlanChangeApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Change the plan
    /// </summary>
    /// <remarks>
    /// <para>
    /// Moves the subscription to another plan, option or version. Seat counts and levels on the new
    /// plan default to those held. An <c>Idempotency-Key</c> is required. Which <c>when</c> each direction takes:
    /// </para>
    /// <para>
    /// - <c>upgrade</c> or <c>lateral</c>: <c>immediate</c> (prorated) or <c>period_end</c>.
    /// - <c>downgrade</c> (any fixed fee, credit pack or billing period lower or dropped, or a plan billing
    ///   nothing): <c>period_end</c> only; <c>immediate</c> answers 422 <c>when_refused</c>. From a plan billing
    ///   nothing to one that bills is always an <c>upgrade</c>.
    /// - Under a minimum commitment, any direction: <c>period_end</c> only.
    /// - On a given date: a phase from that date (<c>POST …/timeline</c>, Enterprise), not a <c>when</c>.
    /// </para>
    /// <para>
    /// The preview answers the <c>direction</c> before the change is sent.
    /// </para>
    /// <para>
    /// With <c>checkout</c>, an immediate upgrade the customer can pay online is sold at a checkout: the
    /// answer is <c>checkout_required</c> with the checkout's <c>url</c>, and the change is made once paid.
    /// </para>
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="changePlan">The request body.</param>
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
        ChangePlan changePlan,
        SubscriptionsPlanChangeCreateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Preview a plan change
    /// </summary>
    /// <remarks>
    /// What moving to another plan (or option, or version) would bill and leave, nothing written.
    /// <c>direction</c> and <c>when</c> read as on <c>change_plan</c>: a downgrade is <c>period_end</c> only.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="changePlan">The request body.</param>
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
        ChangePlan changePlan,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>subscriptions.plan_change</c> operations, returning the status and headers of the response with its body.</summary>
public interface ISubscriptionsPlanChangeApiWithRawResponse
{
    /// <summary><see cref="ISubscriptionsPlanChangeApi.CreateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="changePlan">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ChangeResult>> CreateAsync(
        string idOrExternalId,
        ChangePlan changePlan,
        SubscriptionsPlanChangeCreateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ISubscriptionsPlanChangeApi.PreviewAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="changePlan">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ChangePreview>> PreviewAsync(
        string idOrExternalId,
        ChangePlan changePlan,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>subscriptions.plan_change</c> operations. Get it from <see cref="SubscriptionsApi.PlanChange"/>.</summary>
public sealed partial class SubscriptionsPlanChangeApi : ISubscriptionsPlanChangeApi
{
    internal SubscriptionsPlanChangeApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="ISubscriptionsPlanChangeApi.WithRawResponse"/>
    public SubscriptionsPlanChangeApiWithRawResponse WithRawResponse { get; }

    ISubscriptionsPlanChangeApiWithRawResponse ISubscriptionsPlanChangeApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public async Task<ChangeResult> CreateAsync(
        string idOrExternalId,
        ChangePlan changePlan,
        SubscriptionsPlanChangeCreateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .CreateAsync(idOrExternalId, changePlan, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<ChangePreview> PreviewAsync(
        string idOrExternalId,
        ChangePlan changePlan,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .PreviewAsync(idOrExternalId, changePlan, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>subscriptions.plan_change</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class SubscriptionsPlanChangeApiWithRawResponse : ISubscriptionsPlanChangeApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal SubscriptionsPlanChangeApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<ChangeResult>> CreateAsync(
        string idOrExternalId,
        ChangePlan changePlan,
        SubscriptionsPlanChangeCreateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(changePlan);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/plan-change",
            "subscriptions_plan_change.create"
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
        request.SetJsonBody(changePlan, MeteroidJsonContext.Default.ChangePlan);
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
        ChangePlan changePlan,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(changePlan);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/subscriptions/{Uri.EscapeDataString(idOrExternalId)}/plan-change/preview",
            "subscriptions_plan_change.preview"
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
        request.SetJsonBody(changePlan, MeteroidJsonContext.Default.ChangePlan);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.ChangePreview,
            requestOptions,
            cancellationToken
        );
    }
}
