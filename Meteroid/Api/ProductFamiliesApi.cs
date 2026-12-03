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
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Awaited, the first <see cref="ProductFamiliesListPage"/>; enumerated with <c>await foreach</c>,
    /// every item of every page, each page fetched as the enumeration reaches it.</returns>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    /// <exception cref="ApiException">Any other status: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    AsyncPager<ProductFamiliesListPage, ProductFamily> ListAsync(
        ProductFamiliesListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create product family
    /// </summary>
    /// <param name="productFamilyCreateRequest">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    /// <exception cref="ApiException">Any other status: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    Task<ProductFamily> CreateAsync(
        ProductFamilyCreateRequest productFamilyCreateRequest,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get product family
    /// </summary>
    /// <remarks>
    /// Retrieve a single product family by ID or alias.
    /// </remarks>
    /// <param name="idOrAlias">The <c>id_or_alias</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    /// <exception cref="ApiException">Any other status: <c>Error</c> is the <see cref="Models.RestErrorResponse"/> body.</exception>
    Task<ProductFamily> RetrieveAsync(
        string idOrAlias,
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
    Task<ApiResponse<ProductFamilyListResponse>> ListAsync(
        ProductFamiliesListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IProductFamiliesApi.CreateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="productFamilyCreateRequest">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ProductFamily>> CreateAsync(
        ProductFamilyCreateRequest productFamilyCreateRequest,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IProductFamiliesApi.RetrieveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrAlias">The <c>id_or_alias</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<ProductFamily>> RetrieveAsync(
        string idOrAlias,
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
        return Paging.Numbered<ProductFamiliesListPage, ProductFamilyListResponse, ProductFamily>(
            options?.Page ?? 0,
            0,
            pages: true,
            (param, ct) => WithRawResponse.ListAsync((options ?? new()) with { Page = (int)param }, requestOptions, ct),
            (body, items, next) => new(body, items, next),
            body => body.Data,
            null,
            body => (long?)body.PaginationMeta?.TotalPages,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<ProductFamily> CreateAsync(
        ProductFamilyCreateRequest productFamilyCreateRequest,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .CreateAsync(productFamilyCreateRequest, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<ProductFamily> RetrieveAsync(
        string idOrAlias,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .RetrieveAsync(idOrAlias, requestOptions, cancellationToken)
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
    public Task<ApiResponse<ProductFamilyListResponse>> ListAsync(
        ProductFamiliesListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var request = new ApiRequest(HttpMethod.Get, "/api/v1/product_families", "product_families.list");
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.RestErrorResponse),
            new("401", MeteroidJsonContext.Default.RestErrorResponse),
            new("429", MeteroidJsonContext.Default.RestErrorResponse),
            new("500", MeteroidJsonContext.Default.RestErrorResponse),
            new("503", MeteroidJsonContext.Default.RestErrorResponse),
            new("default", MeteroidJsonContext.Default.RestErrorResponse),
        };
        request.AddQuery("order_by", options?.OrderBy);
        request.AddQuery("page", options?.Page);
        request.AddQuery("per_page", options?.PerPage);
        request.AddQuery("search", options?.Search);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.ProductFamilyListResponse,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<ProductFamily>> CreateAsync(
        ProductFamilyCreateRequest productFamilyCreateRequest,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(productFamilyCreateRequest);

        var request = new ApiRequest(HttpMethod.Post, "/api/v1/product_families", "product_families.create");
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.RestErrorResponse),
            new("401", MeteroidJsonContext.Default.RestErrorResponse),
            new("429", MeteroidJsonContext.Default.RestErrorResponse),
            new("500", MeteroidJsonContext.Default.RestErrorResponse),
            new("503", MeteroidJsonContext.Default.RestErrorResponse),
            new("default", MeteroidJsonContext.Default.RestErrorResponse),
        };
        request.SetJsonBody(productFamilyCreateRequest, MeteroidJsonContext.Default.ProductFamilyCreateRequest);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.ProductFamily,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<ProductFamily>> RetrieveAsync(
        string idOrAlias,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrAlias);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v1/product_families/{Uri.EscapeDataString(idOrAlias)}",
            "product_families.retrieve"
        );
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.RestErrorResponse),
            new("401", MeteroidJsonContext.Default.RestErrorResponse),
            new("429", MeteroidJsonContext.Default.RestErrorResponse),
            new("500", MeteroidJsonContext.Default.RestErrorResponse),
            new("503", MeteroidJsonContext.Default.RestErrorResponse),
            new("default", MeteroidJsonContext.Default.RestErrorResponse),
        };
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.ProductFamily,
            requestOptions,
            cancellationToken
        );
    }
}

/// <summary>A page of <see cref="ProductFamiliesApi.ListAsync"/>: its <see cref="ProductFamilyListResponse"/> body,
/// whose properties it repeats, and the paging members.</summary>
public sealed class ProductFamiliesListPage : Page<ProductFamiliesListPage, ProductFamilyListResponse, ProductFamily>
{
    /// <summary>A page of <paramref name="items"/> from <paramref name="body"/>, for fakes of the operation in tests.</summary>
    /// <param name="body">The decoded response body.</param>
    /// <param name="items">The items of the page.</param>
    /// <param name="next">Fetches the next page; <c>null</c> on the last page.</param>
    public ProductFamiliesListPage(
        ProductFamilyListResponse body,
        IReadOnlyList<ProductFamily> items,
        Func<CancellationToken, Task<ProductFamiliesListPage>>? next = null
    )
        : base(body, items, next) { }

    /// <inheritdoc cref="ProductFamilyListResponse.Data"/>
    public IReadOnlyList<ProductFamily> Data => Body.Data;

    /// <inheritdoc cref="ProductFamilyListResponse.PaginationMeta"/>
    public PaginationResponse PaginationMeta => Body.PaginationMeta;
}
