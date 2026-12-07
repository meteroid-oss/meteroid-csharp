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

/// <summary>The <c>invoicing_entities</c> operations, as <see cref="IMeteroidClient.InvoicingEntities"/> exposes them; mock it in tests.</summary>
public interface IInvoicingEntitiesApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    IInvoicingEntitiesApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// List invoicing entities
    /// </summary>
    /// <remarks>
    /// The tenant's invoicing entities, newest first unless <c>order=asc</c>, paged by cursor. Read only:
    /// they are created and configured in the dashboard.
    /// </remarks>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Awaited, the first <see cref="InvoicingEntitiesListPage"/>; enumerated with <c>await foreach</c>,
    /// every item of every page, each page fetched as the enumeration reaches it.</returns>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    AsyncPager<InvoicingEntitiesListPage, InvoicingEntity> ListAsync(
        InvoicingEntitiesListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get an invoicing entity
    /// </summary>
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
    Task<InvoicingEntity> RetrieveAsync(
        string id,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>invoicing_entities</c> operations, returning the status and headers of the response with its body.</summary>
public interface IInvoicingEntitiesApiWithRawResponse
{
    /// <summary>The single request of a page of <see cref="IInvoicingEntitiesApi.ListAsync"/>, with the status and headers of the response.</summary>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<InvoicingEntityList>> ListAsync(
        InvoicingEntitiesListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IInvoicingEntitiesApi.RetrieveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<InvoicingEntity>> RetrieveAsync(
        string id,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>invoicing_entities</c> operations. Get it from <see cref="MeteroidClient.InvoicingEntities"/>.</summary>
public sealed partial class InvoicingEntitiesApi : IInvoicingEntitiesApi
{
    internal InvoicingEntitiesApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="IInvoicingEntitiesApi.WithRawResponse"/>
    public InvoicingEntitiesApiWithRawResponse WithRawResponse { get; }

    IInvoicingEntitiesApiWithRawResponse IInvoicingEntitiesApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public AsyncPager<InvoicingEntitiesListPage, InvoicingEntity> ListAsync(
        InvoicingEntitiesListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        return Paging.Cursor<InvoicingEntitiesListPage, InvoicingEntityList, InvoicingEntity>(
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
    public async Task<InvoicingEntity> RetrieveAsync(
        string id,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse.RetrieveAsync(id, requestOptions, cancellationToken).ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>invoicing_entities</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class InvoicingEntitiesApiWithRawResponse : IInvoicingEntitiesApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal InvoicingEntitiesApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<InvoicingEntityList>> ListAsync(
        InvoicingEntitiesListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var request = new ApiRequest(HttpMethod.Get, "/api/v2/invoicing-entities", "invoicing_entities.list");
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
        request.AddQuery("limit", options?.Limit);
        request.AddQuery("after", options?.After);
        request.AddQuery("order", options?.Order);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.InvoicingEntityList,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<InvoicingEntity>> RetrieveAsync(
        string id,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(id);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/invoicing-entities/{Uri.EscapeDataString(id)}",
            "invoicing_entities.retrieve"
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
            MeteroidJsonContext.Default.InvoicingEntity,
            requestOptions,
            cancellationToken
        );
    }
}

/// <summary>A page of <see cref="InvoicingEntitiesApi.ListAsync"/>: its <see cref="InvoicingEntityList"/> body,
/// whose properties it repeats, and the paging members.</summary>
public sealed class InvoicingEntitiesListPage : Page<InvoicingEntitiesListPage, InvoicingEntityList, InvoicingEntity>
{
    /// <summary>A page of <paramref name="items"/> from <paramref name="body"/>, for fakes of the operation in tests.</summary>
    /// <param name="body">The decoded response body.</param>
    /// <param name="items">The items of the page.</param>
    /// <param name="next">Fetches the next page; <c>null</c> on the last page.</param>
    public InvoicingEntitiesListPage(
        InvoicingEntityList body,
        IReadOnlyList<InvoicingEntity> items,
        Func<CancellationToken, Task<InvoicingEntitiesListPage>>? next = null
    )
        : base(body, items, next) { }

    /// <inheritdoc cref="InvoicingEntityList.Data"/>
    public IReadOnlyList<InvoicingEntity> Data => Body.Data;

    /// <inheritdoc cref="InvoicingEntityList.HasMore"/>
    public bool HasMore => Body.HasMore;

    /// <inheritdoc cref="InvoicingEntityList.NextCursor"/>
    public string? NextCursor => Body.NextCursor;
}
