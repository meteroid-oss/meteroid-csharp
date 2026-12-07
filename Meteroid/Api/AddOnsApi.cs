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

/// <summary>The <c>add_ons</c> operations, as <see cref="IMeteroidClient.AddOns"/> exposes them; mock it in tests.</summary>
public interface IAddOnsApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    IAddOnsApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// List add-ons
    /// </summary>
    /// <remarks>
    /// The tenant's add-ons newest first unless <c>order=asc</c>, paged by cursor, each with its charge and
    /// what it grants. Archived ones are left out unless <c>include_archived</c>.
    /// </remarks>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Awaited, the first <see cref="AddOnsListPage"/>; enumerated with <c>await foreach</c>,
    /// every item of every page, each page fetched as the enumeration reaches it.</returns>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    AsyncPager<AddOnsListPage, AddOn> ListAsync(
        AddOnsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create an add-on
    /// </summary>
    /// <remarks>
    /// A priced charge of an existing product, sold beside plans whose versions offer it. Its
    /// prices are per currency and cadence, each <c>*</c> (an add-on has no options); a charge without a
    /// quantity, a preset or a price is refused.
    /// </remarks>
    /// <param name="createAddOn">The request body.</param>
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
    Task<AddOn> CreateAsync(
        CreateAddOn createAddOn,
        AddOnsCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get an add-on
    /// </summary>
    /// <remarks>
    /// By id or code, archived or not, with its charge and what it grants.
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
    Task<AddOn> RetrieveAsync(
        string idOrCode,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update an add-on
    /// </summary>
    /// <remarks>
    /// A JSON merge patch of its live fields; <c>prices</c> replaces every price of its charge. How the
    /// charge bills its product is fixed once created.
    /// </remarks>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="updateAddOn">The request body.</param>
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
    Task<AddOn> UpdateAsync(
        string idOrCode,
        UpdateAddOn updateAddOn,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Archive an add-on
    /// </summary>
    /// <remarks>
    /// No longer sold; the subscriptions holding it keep it.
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
    Task<AddOn> ArchiveAsync(
        string idOrCode,
        AddOnsArchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Unarchive an add-on
    /// </summary>
    /// <remarks>
    /// Sold again. Unarchiving a live add-on changes nothing.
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
    Task<AddOn> UnarchiveAsync(
        string idOrCode,
        AddOnsUnarchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>add_ons</c> operations, returning the status and headers of the response with its body.</summary>
public interface IAddOnsApiWithRawResponse
{
    /// <summary>The single request of a page of <see cref="IAddOnsApi.ListAsync"/>, with the status and headers of the response.</summary>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<AddOnList>> ListAsync(
        AddOnsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IAddOnsApi.CreateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="createAddOn">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<AddOn>> CreateAsync(
        CreateAddOn createAddOn,
        AddOnsCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IAddOnsApi.RetrieveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<AddOn>> RetrieveAsync(
        string idOrCode,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IAddOnsApi.UpdateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="updateAddOn">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<AddOn>> UpdateAsync(
        string idOrCode,
        UpdateAddOn updateAddOn,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IAddOnsApi.ArchiveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<AddOn>> ArchiveAsync(
        string idOrCode,
        AddOnsArchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IAddOnsApi.UnarchiveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="idOrCode">The <c>id_or_code</c> path parameter.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<AddOn>> UnarchiveAsync(
        string idOrCode,
        AddOnsUnarchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>add_ons</c> operations. Get it from <see cref="MeteroidClient.AddOns"/>.</summary>
public sealed partial class AddOnsApi : IAddOnsApi
{
    internal AddOnsApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="IAddOnsApi.WithRawResponse"/>
    public AddOnsApiWithRawResponse WithRawResponse { get; }

    IAddOnsApiWithRawResponse IAddOnsApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public AsyncPager<AddOnsListPage, AddOn> ListAsync(
        AddOnsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        return Paging.Cursor<AddOnsListPage, AddOnList, AddOn>(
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
    public async Task<AddOn> CreateAsync(
        CreateAddOn createAddOn,
        AddOnsCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .CreateAsync(createAddOn, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<AddOn> RetrieveAsync(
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
    public async Task<AddOn> UpdateAsync(
        string idOrCode,
        UpdateAddOn updateAddOn,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .UpdateAsync(idOrCode, updateAddOn, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<AddOn> ArchiveAsync(
        string idOrCode,
        AddOnsArchiveOptions? options = null,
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
    public async Task<AddOn> UnarchiveAsync(
        string idOrCode,
        AddOnsUnarchiveOptions? options = null,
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

/// <summary>The <c>add_ons</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class AddOnsApiWithRawResponse : IAddOnsApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal AddOnsApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<AddOnList>> ListAsync(
        AddOnsListOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var request = new ApiRequest(HttpMethod.Get, "/api/v2/add-ons", "add_ons.list");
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
            MeteroidJsonContext.Default.AddOnList,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<AddOn>> CreateAsync(
        CreateAddOn createAddOn,
        AddOnsCreateOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(createAddOn);

        var request = new ApiRequest(HttpMethod.Post, "/api/v2/add-ons", "add_ons.create");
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
        request.SetJsonBody(createAddOn, MeteroidJsonContext.Default.CreateAddOn);
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.AddOn, requestOptions, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ApiResponse<AddOn>> RetrieveAsync(
        string idOrCode,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);

        var request = new ApiRequest(
            HttpMethod.Get,
            $"/api/v2/add-ons/{Uri.EscapeDataString(idOrCode)}",
            "add_ons.retrieve"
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
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.AddOn, requestOptions, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ApiResponse<AddOn>> UpdateAsync(
        string idOrCode,
        UpdateAddOn updateAddOn,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);
        ArgumentNullException.ThrowIfNull(updateAddOn);

        var request = new ApiRequest(
            HttpMethod.Patch,
            $"/api/v2/add-ons/{Uri.EscapeDataString(idOrCode)}",
            "add_ons.update"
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
        request.SetJsonBody(updateAddOn, MeteroidJsonContext.Default.UpdateAddOn);
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.AddOn, requestOptions, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ApiResponse<AddOn>> ArchiveAsync(
        string idOrCode,
        AddOnsArchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/add-ons/{Uri.EscapeDataString(idOrCode)}/archive",
            "add_ons.archive"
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
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.AddOn, requestOptions, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ApiResponse<AddOn>> UnarchiveAsync(
        string idOrCode,
        AddOnsUnarchiveOptions? options = null,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(idOrCode);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/add-ons/{Uri.EscapeDataString(idOrCode)}/unarchive",
            "add_ons.unarchive"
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
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.AddOn, requestOptions, cancellationToken);
    }
}

/// <summary>A page of <see cref="AddOnsApi.ListAsync"/>: its <see cref="AddOnList"/> body,
/// whose properties it repeats, and the paging members.</summary>
public sealed class AddOnsListPage : Page<AddOnsListPage, AddOnList, AddOn>
{
    /// <summary>A page of <paramref name="items"/> from <paramref name="body"/>, for fakes of the operation in tests.</summary>
    /// <param name="body">The decoded response body.</param>
    /// <param name="items">The items of the page.</param>
    /// <param name="next">Fetches the next page; <c>null</c> on the last page.</param>
    public AddOnsListPage(
        AddOnList body,
        IReadOnlyList<AddOn> items,
        Func<CancellationToken, Task<AddOnsListPage>>? next = null
    )
        : base(body, items, next) { }

    /// <inheritdoc cref="AddOnList.Data"/>
    public IReadOnlyList<AddOn> Data => Body.Data;

    /// <inheritdoc cref="AddOnList.HasMore"/>
    public bool HasMore => Body.HasMore;

    /// <inheritdoc cref="AddOnList.NextCursor"/>
    public string? NextCursor => Body.NextCursor;
}
