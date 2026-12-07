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

/// <summary>The <c>product_families</c> operations, as <see cref="IMeteroidClient.ProductFamilies"/> exposes them; mock it in tests.</summary>
public interface IProductFamiliesApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    IProductFamiliesApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// List product families
    /// </summary>
    /// <remarks>
    /// The tenant's product families newest first unless <c>order=asc</c>, paged by cursor. Archived ones
    /// are left out unless <c>include_archived</c>.
    /// </remarks>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Awaited, the first <see cref="ProductFamiliesListPage"/>; enumerated with <c>await foreach</c>,
    /// every item of every page, each page fetched as the enumeration reaches it.</returns>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    AsyncPager<ProductFamiliesListPage, ProductFamily> ListAsync(
        ProductFamiliesListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create a product family
    /// </summary>
    /// <remarks>
    /// A new product line, live, taking products, plans and metrics.
    /// </remarks>
    /// <param name="createProductFamily">The request body.</param>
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
    Task<ProductFamily> CreateAsync(
        CreateProductFamily createProductFamily,
        ProductFamiliesCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get a product family
    /// </summary>
    /// <remarks>
    /// By id or code, archived or not.
    /// </remarks>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="NotFoundException">404: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<ProductFamily> RetrieveAsync(
        string idOrCode,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update a product family
    /// </summary>
    /// <remarks>
    /// A JSON merge patch of its name; the code never changes.
    /// </remarks>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="updateProductFamily">The request body.</param>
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
    Task<ProductFamily> UpdateAsync(
        string idOrCode,
        UpdateProductFamily updateProductFamily,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Archive a product family
    /// </summary>
    /// <remarks>
    /// Off the catalog for new products, plans and metrics; what is in it keeps selling and
    /// billing, and its pricing page is still read.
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
    Task<ProductFamily> ArchiveAsync(
        string idOrCode,
        ProductFamiliesArchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Unarchive a product family
    /// </summary>
    /// <remarks>
    /// It takes new products, plans and metrics again. Unarchiving a live family changes nothing.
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
    Task<ProductFamily> UnarchiveAsync(
        string idOrCode,
        ProductFamiliesUnarchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>product_families</c> operations, returning the status and headers of the response with its body.</summary>
public interface IProductFamiliesApiWithRawResponse
{
    /// <summary>The single request of a page of <see cref="IProductFamiliesApi.ListAsync"/>, with the status and headers of the response.</summary>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ProductFamilyList>> ListAsync(
        ProductFamiliesListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IProductFamiliesApi.CreateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="createProductFamily">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ProductFamily>> CreateAsync(
        CreateProductFamily createProductFamily,
        ProductFamiliesCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IProductFamiliesApi.RetrieveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ProductFamily>> RetrieveAsync(
        string idOrCode,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IProductFamiliesApi.UpdateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="updateProductFamily">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ProductFamily>> UpdateAsync(
        string idOrCode,
        UpdateProductFamily updateProductFamily,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IProductFamiliesApi.ArchiveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ProductFamily>> ArchiveAsync(
        string idOrCode,
        ProductFamiliesArchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IProductFamiliesApi.UnarchiveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ProductFamily>> UnarchiveAsync(
        string idOrCode,
        ProductFamiliesUnarchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>product_families</c> operations. Get it from <see cref="MeteroidClient.ProductFamilies"/>.</summary>
public sealed partial class ProductFamiliesApi : IProductFamiliesApi
{
    internal ProductFamiliesApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="IProductFamiliesApi.WithRawResponse"/>
    public ProductFamiliesApiWithRawResponse WithRawResponse { get; }

    IProductFamiliesApiWithRawResponse IProductFamiliesApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public AsyncPager<ProductFamiliesListPage, ProductFamily> ListAsync(
        ProductFamiliesListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        return Paging.Cursor<ProductFamiliesListPage, ProductFamilyList, ProductFamily>(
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
    public async Task<ProductFamily> CreateAsync(
        CreateProductFamily createProductFamily,
        ProductFamiliesCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .CreateAsync(createProductFamily, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<ProductFamily> RetrieveAsync(
        string idOrCode,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RetrieveAsync(idOrCode, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<ProductFamily> UpdateAsync(
        string idOrCode,
        UpdateProductFamily updateProductFamily,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .UpdateAsync(idOrCode, updateProductFamily, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<ProductFamily> ArchiveAsync(
        string idOrCode,
        ProductFamiliesArchiveOptions? options = null,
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
    public async Task<ProductFamily> UnarchiveAsync(
        string idOrCode,
        ProductFamiliesUnarchiveOptions? options = null,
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

/// <summary>The <c>product_families</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class ProductFamiliesApiWithRawResponse : IProductFamiliesApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal ProductFamiliesApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<ProductFamilyList>> ListAsync(
        ProductFamiliesListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var request = new ApiRequest(HttpMethod.Get, "/api/v2/product-families", "product_families.list");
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
        request.AddQuery("include_archived", options?.IncludeArchived);
        request.AddQuery("limit", options?.Limit);
        request.AddQuery("after", options?.After);
        request.AddQuery("order", options?.Order);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.ProductFamilyList,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<ProductFamily>> CreateAsync(
        CreateProductFamily createProductFamily,
        ProductFamiliesCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(createProductFamily);

        var request = new ApiRequest(HttpMethod.Post, "/api/v2/product-families", "product_families.create");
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
        request.SetJsonBody(createProductFamily, MeteroidJsonContext.Default.CreateProductFamily);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.ProductFamily,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<ProductFamily>> RetrieveAsync(
        string idOrCode,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/product-families/{Uri.EscapeDataString(idOrCode)}",
            "product_families.retrieve"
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
            MeteroidJsonContext.Default.ProductFamily,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<ProductFamily>> UpdateAsync(
        string idOrCode,
        UpdateProductFamily updateProductFamily,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);
        ArgumentNullException.ThrowIfNull(updateProductFamily);

        var request = new ApiRequest(
            HttpMethod.Patch,
            $"/api/v2/product-families/{Uri.EscapeDataString(idOrCode)}",
            "product_families.update"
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
        request.SetJsonBody(updateProductFamily, MeteroidJsonContext.Default.UpdateProductFamily);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.ProductFamily,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<ProductFamily>> ArchiveAsync(
        string idOrCode,
        ProductFamiliesArchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/product-families/{Uri.EscapeDataString(idOrCode)}/archive",
            "product_families.archive"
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
            MeteroidJsonContext.Default.ProductFamily,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<ProductFamily>> UnarchiveAsync(
        string idOrCode,
        ProductFamiliesUnarchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/product-families/{Uri.EscapeDataString(idOrCode)}/unarchive",
            "product_families.unarchive"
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
            MeteroidJsonContext.Default.ProductFamily,
            requestOptions,
            cancellationToken
        );
    }
}

/// <summary>A page of <see cref="ProductFamiliesApi.ListAsync"/>: its <see cref="ProductFamilyList"/> body,
/// whose properties it repeats, and the paging members.</summary>
public sealed class ProductFamiliesListPage : Page<ProductFamiliesListPage, ProductFamilyList, ProductFamily>
{
    /// <summary>A page of <paramref name="items"/> from <paramref name="body"/>, for fakes of the operation in tests.</summary>
    /// <param name="body">The decoded response body.</param>
    /// <param name="items">The items of the page.</param>
    /// <param name="next">Fetches the next page; <c>null</c> on the last page.</param>
    public ProductFamiliesListPage(
        ProductFamilyList body,
        IReadOnlyList<ProductFamily> items,
        Func<CancellationToken, Task<ProductFamiliesListPage>>? next = null
    )
        : base(body, items, next) { }

    /// <inheritdoc cref="ProductFamilyList.Data"/>
    public IReadOnlyList<ProductFamily> Data => Body.Data;

    /// <inheritdoc cref="ProductFamilyList.HasMore"/>
    public bool HasMore => Body.HasMore;

    /// <inheritdoc cref="ProductFamilyList.NextCursor"/>
    public string? NextCursor => Body.NextCursor;
}
