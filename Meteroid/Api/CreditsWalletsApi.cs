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

/// <summary>The <c>credits.wallets</c> operations, as <see cref="ICreditsApi.Wallets"/> exposes them; mock it in tests.</summary>
public interface ICreditsWalletsApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    ICreditsWalletsApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// List a customer's wallets
    /// </summary>
    /// <remarks>
    /// The customer's credit per currency and credit unit: on account, upcoming, its balance after the
    /// usage not invoiced yet, with each wallet's alerts and automatic top-up. Credit pays usage from
    /// when it takes effect: usage of a period that ended before it, back-billed later, stays due
    /// (back-billed fixed fees are paid).
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<WalletList> ListAsync(
        string idOrExternalId,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Check a customer's wallet
    /// </summary>
    /// <remarks>
    /// <para>
    /// Plan feature.
    /// </para>
    /// <para>
    /// Whether the customer's prepaid credit still covers them, net of uninvoiced usage. Refuses
    /// only when usage stops at zero credit; otherwise <c>exhausted</c> flags an empty balance. Pass
    /// <c>subscription</c> if the customer has several: credit is per subscription. Lags usage by up to
    /// a minute (seconds near zero) and is cached a second: gate access with it, never bill from it.
    /// </para>
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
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
    Task<WalletCheck> CheckAsync(
        string idOrExternalId,
        CreditsWalletsCheckOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get a customer's wallet
    /// </summary>
    /// <remarks>
    /// The customer's credit in one currency or credit unit, as its wallets list it. The customer's
    /// own currency always has one, even empty; another currency or credit unit has one once credit
    /// was granted, bought or configured in it.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="wallet">The <c>wallet</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<Wallet> RetrieveAsync(
        string idOrExternalId,
        string wallet,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Configure a wallet
    /// </summary>
    /// <remarks>
    /// A merge patch of the settings of the customer's wallet in a currency or a credit unit: whether
    /// usage stops once its credit is used up, the balances alerting, its automatic top-up and agreed
    /// price per credit. Opens the wallet when it does not exist yet.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="wallet">The <c>wallet</c> path parameter.</param>
    /// <param name="updateWallet">The request body.</param>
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
    Task<Wallet> UpdateAsync(
        string idOrExternalId,
        string wallet,
        UpdateWallet updateWallet,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>credits.wallets</c> operations, returning the status and headers of the response with its body.</summary>
public interface ICreditsWalletsApiWithRawResponse
{
    /// <summary><see cref="ICreditsWalletsApi.ListAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<WalletList>> ListAsync(
        string idOrExternalId,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ICreditsWalletsApi.CheckAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<WalletCheck>> CheckAsync(
        string idOrExternalId,
        CreditsWalletsCheckOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ICreditsWalletsApi.RetrieveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="wallet">The <c>wallet</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Wallet>> RetrieveAsync(
        string idOrExternalId,
        string wallet,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ICreditsWalletsApi.UpdateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="wallet">The <c>wallet</c> path parameter.</param>
    /// <param name="updateWallet">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Wallet>> UpdateAsync(
        string idOrExternalId,
        string wallet,
        UpdateWallet updateWallet,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>credits.wallets</c> operations. Get it from <see cref="CreditsApi.Wallets"/>.</summary>
public sealed partial class CreditsWalletsApi : ICreditsWalletsApi
{
    internal CreditsWalletsApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="ICreditsWalletsApi.WithRawResponse"/>
    public CreditsWalletsApiWithRawResponse WithRawResponse { get; }

    ICreditsWalletsApiWithRawResponse ICreditsWalletsApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public async Task<WalletList> ListAsync(
        string idOrExternalId,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .ListAsync(idOrExternalId, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<WalletCheck> CheckAsync(
        string idOrExternalId,
        CreditsWalletsCheckOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .CheckAsync(idOrExternalId, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<Wallet> RetrieveAsync(
        string idOrExternalId,
        string wallet,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RetrieveAsync(idOrExternalId, wallet, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<Wallet> UpdateAsync(
        string idOrExternalId,
        string wallet,
        UpdateWallet updateWallet,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .UpdateAsync(idOrExternalId, wallet, updateWallet, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>credits.wallets</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class CreditsWalletsApiWithRawResponse : ICreditsWalletsApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal CreditsWalletsApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<WalletList>> ListAsync(
        string idOrExternalId,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/wallets",
            "credits_wallets.list"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.WalletList,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<WalletCheck>> CheckAsync(
        string idOrExternalId,
        CreditsWalletsCheckOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/wallets/check",
            "credits_wallets.check"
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
        request.AddQuery("product", options?.Product);
        request.AddQuery("subscription", options?.Subscription);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.WalletCheck,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Wallet>> RetrieveAsync(
        string idOrExternalId,
        string wallet,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentException.ThrowIfNullOrEmpty(wallet);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/wallets/{Uri.EscapeDataString(wallet)}",
            "credits_wallets.retrieve"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("404", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.Wallet, requestOptions, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Wallet>> UpdateAsync(
        string idOrExternalId,
        string wallet,
        UpdateWallet updateWallet,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentException.ThrowIfNullOrEmpty(wallet);
        ArgumentNullException.ThrowIfNull(updateWallet);

        var request = new ApiRequest(
            HttpMethod.Patch,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/wallets/{Uri.EscapeDataString(wallet)}",
            "credits_wallets.update"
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
        request.SetJsonBody(updateWallet, MeteroidJsonContext.Default.UpdateWallet);
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.Wallet, requestOptions, cancellationToken);
    }
}
