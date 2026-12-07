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

/// <summary>The <c>pricing_pages</c> operations, as <see cref="IMeteroidClient.PricingPages"/> exposes them; mock it in tests.</summary>
public interface IPricingPagesApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    IPricingPagesApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Get a pricing page
    /// </summary>
    /// <remarks>
    /// The product family's self-serve ladder priced in one currency and one option, card by card.
    /// A plan is on it once it has a <c>listing.self_serve_rank</c> (<c>PATCH /api/v2/plans/{id}</c>), a
    /// published version and is not archived; one with no price in the page's currency is left out,
    /// unless sales-led. With no plan ranked, <c>cards</c> is empty.
    /// </remarks>
    /// <param name="family">The <c>family</c> path parameter.</param>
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
    Task<PricingPage> RetrieveAsync(
        string family,
        PricingPagesRetrieveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>pricing_pages</c> operations, returning the status and headers of the response with its body.</summary>
public interface IPricingPagesApiWithRawResponse
{
    /// <summary><see cref="IPricingPagesApi.RetrieveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="family">The <c>family</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<PricingPage>> RetrieveAsync(
        string family,
        PricingPagesRetrieveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>pricing_pages</c> operations. Get it from <see cref="MeteroidClient.PricingPages"/>.</summary>
public sealed partial class PricingPagesApi : IPricingPagesApi
{
    internal PricingPagesApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="IPricingPagesApi.WithRawResponse"/>
    public PricingPagesApiWithRawResponse WithRawResponse { get; }

    IPricingPagesApiWithRawResponse IPricingPagesApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public async Task<PricingPage> RetrieveAsync(
        string family,
        PricingPagesRetrieveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RetrieveAsync(family, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>pricing_pages</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class PricingPagesApiWithRawResponse : IPricingPagesApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal PricingPagesApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<PricingPage>> RetrieveAsync(
        string family,
        PricingPagesRetrieveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(family);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/pricing-pages/{Uri.EscapeDataString(family)}",
            "pricing_pages.retrieve"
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
        request.AddQuery("currency", options?.Currency);
        request.AddQuery("option", options?.Option);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.PricingPage,
            requestOptions,
            cancellationToken
        );
    }
}
