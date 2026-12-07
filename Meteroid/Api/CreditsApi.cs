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

/// <summary>The <c>credits</c> operations, as <see cref="IMeteroidClient.Credits"/> exposes them; mock it in tests.</summary>
public interface ICreditsApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    ICreditsApiWithRawResponse WithRawResponse { get; }

    /// <summary>The <c>grants</c> operations.</summary>
    ICreditsGrantsApi Grants { get; }

    /// <summary>The <c>wallets</c> operations.</summary>
    ICreditsWalletsApi Wallets { get; }

    /// <summary>
    /// List a customer's credit ledger
    /// </summary>
    /// <remarks>
    /// Every movement of the customer's credit in one currency or credit unit, newest first (by when
    /// it took effect, then when it was recorded), with the credit on account after it. Paged by
    /// cursor: a movement recorded meanwhile with an earlier date shows on the page its date puts it
    /// on, and no page skips or repeats one.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Awaited, the first <see cref="CreditsListLedgerPage"/>; enumerated with <c>await foreach</c>,
    /// every item of every page, each page fetched as the enumeration reaches it.</returns>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    AsyncPager<CreditsListLedgerPage, LedgerEntry> ListLedgerAsync(
        string idOrExternalId,
        CreditsListLedgerOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Top up a wallet
    /// </summary>
    /// <remarks>
    /// Sells credit: <c>charge</c> bills a saved payment method now (or answers a <c>checkout_url</c> without
    /// one), <c>send_invoice</c> grants it once the invoice is paid. Credit pays usage from when it takes
    /// effect: usage of a period that ended before it, back-billed later, stays due (back-billed fixed
    /// fees are paid). An <c>Idempotency-Key</c> is required. A credit unit is sold once it has a <c>product</c>
    /// (<c>PATCH /api/v2/credit-units/{id_or_code}</c>).
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="createTopUp">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ApiException">402: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ConflictException">409: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<TopUp> CreateTopUpAsync(
        string idOrExternalId,
        CreateTopUp createTopUp,
        CreditsCreateTopUpOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>credits</c> operations, returning the status and headers of the response with its body.</summary>
public interface ICreditsApiWithRawResponse
{
    /// <summary>The <c>grants</c> operations, returning the status and headers of the response with its body.</summary>
    ICreditsGrantsApiWithRawResponse Grants { get; }

    /// <summary>The <c>wallets</c> operations, returning the status and headers of the response with its body.</summary>
    ICreditsWalletsApiWithRawResponse Wallets { get; }

    /// <summary>The single request of a page of <see cref="ICreditsApi.ListLedgerAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<LedgerEntryList>> ListLedgerAsync(
        string idOrExternalId,
        CreditsListLedgerOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ICreditsApi.CreateTopUpAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="createTopUp">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<TopUp>> CreateTopUpAsync(
        string idOrExternalId,
        CreateTopUp createTopUp,
        CreditsCreateTopUpOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>credits</c> operations. Get it from <see cref="MeteroidClient.Credits"/>.</summary>
public sealed partial class CreditsApi : ICreditsApi
{
    internal CreditsApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
        Grants = new(transport);
        Wallets = new(transport);
    }

    /// <inheritdoc cref="ICreditsApi.WithRawResponse"/>
    public CreditsApiWithRawResponse WithRawResponse { get; }

    ICreditsApiWithRawResponse ICreditsApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc cref="ICreditsApi.Grants"/>
    public CreditsGrantsApi Grants { get; }

    ICreditsGrantsApi ICreditsApi.Grants => Grants;

    /// <inheritdoc cref="ICreditsApi.Wallets"/>
    public CreditsWalletsApi Wallets { get; }

    ICreditsWalletsApi ICreditsApi.Wallets => Wallets;

    /// <inheritdoc/>
    public AsyncPager<CreditsListLedgerPage, LedgerEntry> ListLedgerAsync(
        string idOrExternalId,
        CreditsListLedgerOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        return Paging.Cursor<CreditsListLedgerPage, LedgerEntryList, LedgerEntry>(
            options?.After,
            (cursor, ct) =>
                WithRawResponse.ListLedgerAsync(
                    idOrExternalId,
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
    public async Task<TopUp> CreateTopUpAsync(
        string idOrExternalId,
        CreateTopUp createTopUp,
        CreditsCreateTopUpOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .CreateTopUpAsync(idOrExternalId, createTopUp, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>credits</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class CreditsApiWithRawResponse : ICreditsApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal CreditsApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
        Grants = new(transport);
        Wallets = new(transport);
    }

    /// <inheritdoc cref="ICreditsApiWithRawResponse.Grants"/>
    public CreditsGrantsApiWithRawResponse Grants { get; }

    ICreditsGrantsApiWithRawResponse ICreditsApiWithRawResponse.Grants => Grants;

    /// <inheritdoc cref="ICreditsApiWithRawResponse.Wallets"/>
    public CreditsWalletsApiWithRawResponse Wallets { get; }

    ICreditsWalletsApiWithRawResponse ICreditsApiWithRawResponse.Wallets => Wallets;

    /// <inheritdoc/>
    public Task<ApiResponse<LedgerEntryList>> ListLedgerAsync(
        string idOrExternalId,
        CreditsListLedgerOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/credit-ledger",
            "credits.list_ledger"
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
        request.AddQuery("credit_unit", options?.CreditUnit);
        request.AddQuery("limit", options?.Limit);
        request.AddQuery("after", options?.After);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.LedgerEntryList,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<TopUp>> CreateTopUpAsync(
        string idOrExternalId,
        CreateTopUp createTopUp,
        CreditsCreateTopUpOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(createTopUp);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/top-ups",
            "credits.create_top_up"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("402", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("409", MeteroidJsonContext.Default.Problem),
            new("422", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        request.SetHeader("Idempotency-Key", options.IdempotencyKey);
        request.SetJsonBody(createTopUp, MeteroidJsonContext.Default.CreateTopUp);
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.TopUp, requestOptions, cancellationToken);
    }
}

/// <summary>A page of <see cref="CreditsApi.ListLedgerAsync"/>: its <see cref="LedgerEntryList"/> body,
/// whose properties it repeats, and the paging members.</summary>
public sealed class CreditsListLedgerPage : Page<CreditsListLedgerPage, LedgerEntryList, LedgerEntry>
{
    /// <summary>A page of <paramref name="items"/> from <paramref name="body"/>, for fakes of the operation in tests.</summary>
    /// <param name="body">The decoded response body.</param>
    /// <param name="items">The items of the page.</param>
    /// <param name="next">Fetches the next page; <c>null</c> on the last page.</param>
    public CreditsListLedgerPage(
        LedgerEntryList body,
        IReadOnlyList<LedgerEntry> items,
        Func<CancellationToken, Task<CreditsListLedgerPage>>? next = null
    )
        : base(body, items, next) { }

    /// <inheritdoc cref="LedgerEntryList.Data"/>
    public IReadOnlyList<LedgerEntry> Data => Body.Data;

    /// <inheritdoc cref="LedgerEntryList.HasMore"/>
    public bool HasMore => Body.HasMore;

    /// <inheritdoc cref="LedgerEntryList.NextCursor"/>
    public string? NextCursor => Body.NextCursor;
}
