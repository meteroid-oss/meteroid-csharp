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

/// <summary>The <c>credits.grants</c> operations, as <see cref="ICreditsApi.Grants"/> exposes them; mock it in tests.</summary>
public interface ICreditsGrantsApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    ICreditsGrantsApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// List a customer's credit grants
    /// </summary>
    /// <remarks>
    /// Newest first, in every currency and credit unit unless filtered. Paged by cursor: a grant
    /// recorded meanwhile is on the first page, and shifts none of the others.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Awaited, the first <see cref="CreditsGrantsListPage"/>; enumerated with <c>await foreach</c>,
    /// every item of every page, each page fetched as the enumeration reaches it.</returns>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    AsyncPager<CreditsGrantsListPage, CustomerCreditGrant> ListAsync(
        string idOrExternalId,
        CreditsGrantsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Grant credit
    /// </summary>
    /// <remarks>
    /// Credit given (<c>promotional</c>), or paid for outside of Meteroid (<c>paid</c>), without charging or
    /// invoicing. Credit pays usage from when it takes effect: usage of a period that ended before it,
    /// back-billed later, stays due (back-billed fixed fees are paid). An <c>Idempotency-Key</c> is
    /// required.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="createCreditGrant">The request body.</param>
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
    Task<CustomerCreditGrant> CreateAsync(
        string idOrExternalId,
        CreateCreditGrant createCreditGrant,
        CreditsGrantsCreateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get a customer's credit grant
    /// </summary>
    /// <remarks>
    /// As the customer's credit grants list it: what is left of it, its state now, what it pays.
    /// </remarks>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<CustomerCreditGrant> RetrieveAsync(
        string idOrExternalId,
        string id,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>credits.grants</c> operations, returning the status and headers of the response with its body.</summary>
public interface ICreditsGrantsApiWithRawResponse
{
    /// <summary>The single request of a page of <see cref="ICreditsGrantsApi.ListAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<CustomerCreditGrantList>> ListAsync(
        string idOrExternalId,
        CreditsGrantsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ICreditsGrantsApi.CreateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="createCreditGrant">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<CustomerCreditGrant>> CreateAsync(
        string idOrExternalId,
        CreateCreditGrant createCreditGrant,
        CreditsGrantsCreateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ICreditsGrantsApi.RetrieveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrExternalId">The <c>id_or_external_id</c> path parameter.</param>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<CustomerCreditGrant>> RetrieveAsync(
        string idOrExternalId,
        string id,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>credits.grants</c> operations. Get it from <see cref="CreditsApi.Grants"/>.</summary>
public sealed partial class CreditsGrantsApi : ICreditsGrantsApi
{
    internal CreditsGrantsApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="ICreditsGrantsApi.WithRawResponse"/>
    public CreditsGrantsApiWithRawResponse WithRawResponse { get; }

    ICreditsGrantsApiWithRawResponse ICreditsGrantsApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public AsyncPager<CreditsGrantsListPage, CustomerCreditGrant> ListAsync(
        string idOrExternalId,
        CreditsGrantsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        return Paging.Cursor<CreditsGrantsListPage, CustomerCreditGrantList, CustomerCreditGrant>(
            options?.After,
            (cursor, ct) =>
                WithRawResponse.ListAsync(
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
    public async Task<CustomerCreditGrant> CreateAsync(
        string idOrExternalId,
        CreateCreditGrant createCreditGrant,
        CreditsGrantsCreateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .CreateAsync(idOrExternalId, createCreditGrant, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<CustomerCreditGrant> RetrieveAsync(
        string idOrExternalId,
        string id,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RetrieveAsync(idOrExternalId, id, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>credits.grants</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class CreditsGrantsApiWithRawResponse : ICreditsGrantsApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal CreditsGrantsApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<CustomerCreditGrantList>> ListAsync(
        string idOrExternalId,
        CreditsGrantsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/credit-grants",
            "credits_grants.list"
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
        request.AddQuery("status", options?.Status);
        request.AddQuery("subscription", options?.Subscription);
        request.AddQuery("limit", options?.Limit);
        request.AddQuery("after", options?.After);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.CustomerCreditGrantList,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<CustomerCreditGrant>> CreateAsync(
        string idOrExternalId,
        CreateCreditGrant createCreditGrant,
        CreditsGrantsCreateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentNullException.ThrowIfNull(createCreditGrant);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/credit-grants",
            "credits_grants.create"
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
        request.SetJsonBody(createCreditGrant, MeteroidJsonContext.Default.CreateCreditGrant);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.CustomerCreditGrant,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<CustomerCreditGrant>> RetrieveAsync(
        string idOrExternalId,
        string id,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrExternalId);
        ArgumentException.ThrowIfNullOrEmpty(id);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/customers/{Uri.EscapeDataString(idOrExternalId)}/credit-grants/{Uri.EscapeDataString(id)}",
            "credits_grants.retrieve"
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
            MeteroidJsonContext.Default.CustomerCreditGrant,
            requestOptions,
            cancellationToken
        );
    }
}

/// <summary>A page of <see cref="CreditsGrantsApi.ListAsync"/>: its <see cref="CustomerCreditGrantList"/> body,
/// whose properties it repeats, and the paging members.</summary>
public sealed class CreditsGrantsListPage : Page<CreditsGrantsListPage, CustomerCreditGrantList, CustomerCreditGrant>
{
    /// <summary>A page of <paramref name="items"/> from <paramref name="body"/>, for fakes of the operation in tests.</summary>
    /// <param name="body">The decoded response body.</param>
    /// <param name="items">The items of the page.</param>
    /// <param name="next">Fetches the next page; <c>null</c> on the last page.</param>
    public CreditsGrantsListPage(
        CustomerCreditGrantList body,
        IReadOnlyList<CustomerCreditGrant> items,
        Func<CancellationToken, Task<CreditsGrantsListPage>>? next = null
    )
        : base(body, items, next) { }

    /// <inheritdoc cref="CustomerCreditGrantList.Data"/>
    public IReadOnlyList<CustomerCreditGrant> Data => Body.Data;

    /// <inheritdoc cref="CustomerCreditGrantList.HasMore"/>
    public bool HasMore => Body.HasMore;

    /// <inheritdoc cref="CustomerCreditGrantList.NextCursor"/>
    public string? NextCursor => Body.NextCursor;
}
