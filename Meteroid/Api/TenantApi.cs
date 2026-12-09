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

/// <summary>The <c>tenant_api</c> operations, as <see cref="IMeteroidClient.TenantApi"/> exposes them; mock it in tests.</summary>
public interface ITenantApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    ITenantApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Get the tenant
    /// </summary>
    /// <remarks>
    /// The tenant the credentials act on: its environment, reporting currency and the currencies it
    /// bills in.
    /// </remarks>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<Tenant> RetrieveAsync(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Update the tenant
    /// </summary>
    /// <remarks>
    /// A JSON merge patch: <c>available_currencies</c>, replaced whole. A customer in a new currency can
    /// be created as soon as it is added.
    /// </remarks>
    /// <param name="updateTenant">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <exception cref="BadRequestException">400: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnauthorizedException">401: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ForbiddenException">403: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="UnprocessableEntityException">422: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="RateLimitException">429: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    /// <exception cref="ServerErrorException">500, 503: <c>Error</c> is the <see cref="Models.Problem"/> body.</exception>
    Task<Tenant> UpdateAsync(
        UpdateTenant updateTenant,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>tenant_api</c> operations, returning the status and headers of the response with its body.</summary>
public interface ITenantApiWithRawResponse
{
    /// <summary><see cref="ITenantApi.RetrieveAsync"/>, with the status and headers of the response.</summary>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Tenant>> RetrieveAsync(
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="ITenantApi.UpdateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="updateTenant">The request body.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Tenant>> UpdateAsync(
        UpdateTenant updateTenant,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>tenant_api</c> operations. Get it from <see cref="MeteroidClient.TenantApi"/>.</summary>
public sealed partial class TenantApi : ITenantApi
{
    internal TenantApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="ITenantApi.WithRawResponse"/>
    public TenantApiWithRawResponse WithRawResponse { get; }

    ITenantApiWithRawResponse ITenantApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public async Task<Tenant> RetrieveAsync(
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse.RetrieveAsync(requestOptions, cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<Tenant> UpdateAsync(
        UpdateTenant updateTenant,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .UpdateAsync(updateTenant, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>tenant_api</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class TenantApiWithRawResponse : ITenantApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal TenantApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Tenant>> RetrieveAsync(
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var request = new ApiRequest(HttpMethod.Get, "/api/v2/tenant", "tenant_api.retrieve");
        request.ErrorTypes = new KeyValuePair<string, JsonTypeInfo>[]
        {
            new("400", MeteroidJsonContext.Default.Problem),
            new("401", MeteroidJsonContext.Default.Problem),
            new("403", MeteroidJsonContext.Default.Problem),
            new("429", MeteroidJsonContext.Default.Problem),
            new("500", MeteroidJsonContext.Default.Problem),
            new("503", MeteroidJsonContext.Default.Problem),
        };
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.Tenant, requestOptions, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Tenant>> UpdateAsync(
        UpdateTenant updateTenant,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(updateTenant);

        var request = new ApiRequest(HttpMethod.Patch, "/api/v2/tenant", "tenant_api.update");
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
        request.SetJsonBody(updateTenant, MeteroidJsonContext.Default.UpdateTenant);
        return _transport.SendJsonAsync(request, MeteroidJsonContext.Default.Tenant, requestOptions, cancellationToken);
    }
}
