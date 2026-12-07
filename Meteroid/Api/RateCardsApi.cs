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

/// <summary>The <c>rate_cards</c> operations, as <see cref="IMeteroidClient.RateCards"/> exposes them; mock it in tests.</summary>
public interface IRateCardsApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    IRateCardsApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// List rate cards
    /// </summary>
    /// <remarks>
    /// <para>
    /// Beta: this operation may change in a minor release.
    /// </para>
    /// <para>
    /// The tenant's cards newest first unless <c>order=asc</c>, paged by cursor, without their rates (read a
    /// card for them); archived ones only with <c>include_archived</c>.
    /// </para>
    /// </remarks>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Awaited, the first <see cref="RateCardsListPage"/>; enumerated with <c>await foreach</c>,
    /// every item of every page, each page fetched as the enumeration reaches it.</returns>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    AsyncPager<RateCardsListPage, RateCardSummary> ListAsync(
        RateCardsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create a rate card
    /// </summary>
    /// <remarks>
    /// <para>
    /// Beta: this operation may change in a minor release.
    /// </para>
    /// <para>
    /// Answers the card created, without rates: set them with <c>PATCH …/rates</c>. What it rates (its
    /// metric, dimensions, denomination, credit unit and unit size) never changes. A taken <c>code</c> is
    /// refused (<c>409 code_taken</c>), as is a metric that does not add up.
    /// </para>
    /// </remarks>
    /// <param name="createRateCard">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ConflictException">409: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<RateCard> CreateAsync(
        CreateRateCard createRateCard,
        RateCardsCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get a rate card
    /// </summary>
    /// <remarks>
    /// <para>
    /// Beta: this operation may change in a minor release.
    /// </para>
    /// <para>
    /// The card with the rate of each key and currency in force on <c>at</c> (today by default), and
    /// the changes scheduled after it.
    /// </para>
    /// </remarks>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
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
    Task<RateCard> RetrieveAsync(
        string idOrCode,
        RateCardsRetrieveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update a rate card
    /// </summary>
    /// <remarks>
    /// <para>
    /// Beta: this operation may change in a minor release.
    /// </para>
    /// <para>
    /// A JSON merge patch of its name and what unmatched usage does. What it rates never changes.
    /// </para>
    /// </remarks>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="updateRateCard">The request body.</param>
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
    Task<RateCard> UpdateAsync(
        string idOrCode,
        UpdateRateCard updateRateCard,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Archive a rate card
    /// </summary>
    /// <remarks>
    /// <para>
    /// Beta: this operation may change in a minor release.
    /// </para>
    /// <para>
    /// Off the catalog for new prices (a plan draft, an add-on or a subscription's own charge
    /// pricing by it is refused); the prices it rates keep rating, and its rates can still be set.
    /// Recorded in its changes.
    /// </para>
    /// </remarks>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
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
    Task<RateCard> ArchiveAsync(
        string idOrCode,
        RateCardsArchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List a rate card's changes
    /// </summary>
    /// <remarks>
    /// <para>
    /// Beta: this operation may change in a minor release.
    /// </para>
    /// <para>
    /// Newest first: its creation, each batch of rates with the rate each key had before, and each
    /// rename, with who made it. Paged by cursor like every list.
    /// </para>
    /// </remarks>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Awaited, the first <see cref="RateCardsListChangesPage"/>; enumerated with <c>await foreach</c>,
    /// every item of every page, each page fetched as the enumeration reaches it.</returns>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    AsyncPager<RateCardsListChangesPage, RateCardChange> ListChangesAsync(
        string idOrCode,
        RateCardsListChangesOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Set a rate card's rates
    /// </summary>
    /// <remarks>
    /// <para>
    /// Beta: this operation may change in a minor release.
    /// </para>
    /// <para>
    /// Sets or removes the rates of the keys and currencies listed, from <c>effective_from</c> (today by
    /// default); others are untouched. The body lists changes, not a merge patch, though
    /// <c>application/merge-patch+json</c> is accepted too. Earlier days keep their rates. A key's first rate in a currency may start in the past unless another key rated
    /// its usage since; a change or removal starts today or later.
    /// </para>
    /// </remarks>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="setRates">The request body.</param>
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
    Task<RatesSet> UpdateRatesAsync(
        string idOrCode,
        SetRates setRates,
        RateCardsUpdateRatesOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Unarchive a rate card
    /// </summary>
    /// <remarks>
    /// <para>
    /// Beta: this operation may change in a minor release.
    /// </para>
    /// <para>
    /// Back on the catalog for new prices. Recorded in its changes; unarchiving a live card changes
    /// nothing.
    /// </para>
    /// </remarks>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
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
    Task<RateCard> UnarchiveAsync(
        string idOrCode,
        RateCardsUnarchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>rate_cards</c> operations, returning the status and headers of the response with its body.</summary>
public interface IRateCardsApiWithRawResponse
{
    /// <summary>The single request of a page of <see cref="IRateCardsApi.ListAsync"/>, with the status and headers of the response.</summary>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<RateCardList>> ListAsync(
        RateCardsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IRateCardsApi.CreateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="createRateCard">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<RateCard>> CreateAsync(
        CreateRateCard createRateCard,
        RateCardsCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IRateCardsApi.RetrieveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<RateCard>> RetrieveAsync(
        string idOrCode,
        RateCardsRetrieveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IRateCardsApi.UpdateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="updateRateCard">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<RateCard>> UpdateAsync(
        string idOrCode,
        UpdateRateCard updateRateCard,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IRateCardsApi.ArchiveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<RateCard>> ArchiveAsync(
        string idOrCode,
        RateCardsArchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>The single request of a page of <see cref="IRateCardsApi.ListChangesAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<RateCardChangeList>> ListChangesAsync(
        string idOrCode,
        RateCardsListChangesOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IRateCardsApi.UpdateRatesAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="setRates">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<RatesSet>> UpdateRatesAsync(
        string idOrCode,
        SetRates setRates,
        RateCardsUpdateRatesOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IRateCardsApi.UnarchiveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<RateCard>> UnarchiveAsync(
        string idOrCode,
        RateCardsUnarchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>rate_cards</c> operations. Get it from <see cref="MeteroidClient.RateCards"/>.</summary>
public sealed partial class RateCardsApi : IRateCardsApi
{
    internal RateCardsApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="IRateCardsApi.WithRawResponse"/>
    public RateCardsApiWithRawResponse WithRawResponse { get; }

    IRateCardsApiWithRawResponse IRateCardsApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public AsyncPager<RateCardsListPage, RateCardSummary> ListAsync(
        RateCardsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        return Paging.Cursor<RateCardsListPage, RateCardList, RateCardSummary>(
            options?.After,
            (cursor, ct) => WithRawResponse.ListAsync((options ?? new()) with { After = cursor }, requestOptions, ct),
            (body, items, next) => new(body, items, next),
            body => body.Data,
            body => body.HasMore,
            (body, _) => body.NextCursor,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<RateCard> CreateAsync(
        CreateRateCard createRateCard,
        RateCardsCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .CreateAsync(createRateCard, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<RateCard> RetrieveAsync(
        string idOrCode,
        RateCardsRetrieveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RetrieveAsync(idOrCode, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<RateCard> UpdateAsync(
        string idOrCode,
        UpdateRateCard updateRateCard,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .UpdateAsync(idOrCode, updateRateCard, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<RateCard> ArchiveAsync(
        string idOrCode,
        RateCardsArchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .ArchiveAsync(idOrCode, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public AsyncPager<RateCardsListChangesPage, RateCardChange> ListChangesAsync(
        string idOrCode,
        RateCardsListChangesOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);
        return Paging.Cursor<RateCardsListChangesPage, RateCardChangeList, RateCardChange>(
            options?.After,
            (cursor, ct) =>
                WithRawResponse.ListChangesAsync(
                    idOrCode,
                    (options ?? new()) with
                    {
                        After = cursor,
                    },
                    requestOptions,
                    ct
                ),
            (body, items, next) => new(body, items, next),
            body => body.Data,
            body => body.HasMore,
            (body, _) => body.NextCursor,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<RatesSet> UpdateRatesAsync(
        string idOrCode,
        SetRates setRates,
        RateCardsUpdateRatesOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .UpdateRatesAsync(idOrCode, setRates, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<RateCard> UnarchiveAsync(
        string idOrCode,
        RateCardsUnarchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .UnarchiveAsync(idOrCode, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>rate_cards</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class RateCardsApiWithRawResponse : IRateCardsApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal RateCardsApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<RateCardList>> ListAsync(
        RateCardsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var request = new ApiRequest(HttpMethod.Get, "/api/v2/rate-cards", "rate_cards.list");
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.AddQuery("metric", options?.Metric);
        request.AddQuery("include_archived", options?.IncludeArchived);
        request.AddQuery("limit", options?.Limit);
        request.AddQuery("after", options?.After);
        request.AddQuery("order", options?.Order);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.RateCardList,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<RateCard>> CreateAsync(
        CreateRateCard createRateCard,
        RateCardsCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(createRateCard);

        var request = new ApiRequest(HttpMethod.Post, "/api/v2/rate-cards", "rate_cards.create");
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("409", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.SetHeader("Idempotency-Key", options?.IdempotencyKey);
        request.SetJsonBody(createRateCard, MeteroidJsonContext.Default.CreateRateCard);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.RateCard,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<RateCard>> RetrieveAsync(
        string idOrCode,
        RateCardsRetrieveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/rate-cards/{Uri.EscapeDataString(idOrCode)}",
            "rate_cards.retrieve"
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
        request.AddQuery("at", options?.At);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.RateCard,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<RateCard>> UpdateAsync(
        string idOrCode,
        UpdateRateCard updateRateCard,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);
        ArgumentNullException.ThrowIfNull(updateRateCard);

        var request = new ApiRequest(
            HttpMethod.Patch,
            $"/api/v2/rate-cards/{Uri.EscapeDataString(idOrCode)}",
            "rate_cards.update"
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
        request.SetJsonBody(updateRateCard, MeteroidJsonContext.Default.UpdateRateCard);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.RateCard,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<RateCard>> ArchiveAsync(
        string idOrCode,
        RateCardsArchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/rate-cards/{Uri.EscapeDataString(idOrCode)}/archive",
            "rate_cards.archive"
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
            MeteroidJsonContext.Default.RateCard,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<RateCardChangeList>> ListChangesAsync(
        string idOrCode,
        RateCardsListChangesOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/rate-cards/{Uri.EscapeDataString(idOrCode)}/changes",
            "rate_cards.list_changes"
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
        request.AddQuery("limit", options?.Limit);
        request.AddQuery("after", options?.After);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.RateCardChangeList,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<RatesSet>> UpdateRatesAsync(
        string idOrCode,
        SetRates setRates,
        RateCardsUpdateRatesOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);
        ArgumentNullException.ThrowIfNull(setRates);

        var request = new ApiRequest(
            HttpMethod.Patch,
            $"/api/v2/rate-cards/{Uri.EscapeDataString(idOrCode)}/rates",
            "rate_cards.update_rates"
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
        request.SetJsonBody(setRates, MeteroidJsonContext.Default.SetRates);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.RatesSet,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<RateCard>> UnarchiveAsync(
        string idOrCode,
        RateCardsUnarchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/rate-cards/{Uri.EscapeDataString(idOrCode)}/unarchive",
            "rate_cards.unarchive"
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
            MeteroidJsonContext.Default.RateCard,
            requestOptions,
            cancellationToken
        );
    }
}

/// <summary>A page of <see cref="RateCardsApi.ListAsync"/>: its <see cref="RateCardList"/> body,
/// whose properties it repeats, and the paging members.</summary>
public sealed class RateCardsListPage : Page<RateCardsListPage, RateCardList, RateCardSummary>
{
    /// <summary>A page of <paramref name="items"/> from <paramref name="body"/>, for fakes of the operation in tests.</summary>
    /// <param name="body">The decoded response body.</param>
    /// <param name="items">The items of the page.</param>
    /// <param name="next">Fetches the next page; <c>null</c> on the last page.</param>
    public RateCardsListPage(
        RateCardList body,
        IReadOnlyList<RateCardSummary> items,
        Func<CancellationToken, Task<RateCardsListPage>>? next = null
    )
        : base(body, items, next) { }

    /// <inheritdoc cref="RateCardList.Data"/>
    public IReadOnlyList<RateCardSummary> Data => Body.Data;

    /// <inheritdoc cref="RateCardList.HasMore"/>
    public bool HasMore => Body.HasMore;

    /// <inheritdoc cref="RateCardList.NextCursor"/>
    public string? NextCursor => Body.NextCursor;
}

/// <summary>A page of <see cref="RateCardsApi.ListChangesAsync"/>: its <see cref="RateCardChangeList"/> body,
/// whose properties it repeats, and the paging members.</summary>
public sealed class RateCardsListChangesPage : Page<RateCardsListChangesPage, RateCardChangeList, RateCardChange>
{
    /// <summary>A page of <paramref name="items"/> from <paramref name="body"/>, for fakes of the operation in tests.</summary>
    /// <param name="body">The decoded response body.</param>
    /// <param name="items">The items of the page.</param>
    /// <param name="next">Fetches the next page; <c>null</c> on the last page.</param>
    public RateCardsListChangesPage(
        RateCardChangeList body,
        IReadOnlyList<RateCardChange> items,
        Func<CancellationToken, Task<RateCardsListChangesPage>>? next = null
    )
        : base(body, items, next) { }

    /// <inheritdoc cref="RateCardChangeList.Data"/>
    public IReadOnlyList<RateCardChange> Data => Body.Data;

    /// <inheritdoc cref="RateCardChangeList.HasMore"/>
    public bool HasMore => Body.HasMore;

    /// <inheritdoc cref="RateCardChangeList.NextCursor"/>
    public string? NextCursor => Body.NextCursor;
}
