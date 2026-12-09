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

/// <summary>The <c>invoices.payments</c> operations, as <see cref="IInvoicesApi.Payments"/> exposes them; mock it in tests.</summary>
public interface IInvoicesPaymentsApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    IInvoicesPaymentsApiWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Record a payment
    /// </summary>
    /// <remarks>
    /// Records a payment received outside Meteroid, in part or in whole: paying what is due makes
    /// the invoice paid. A written-off invoice takes it too: it is <c>finalized</c> again, collected as
    /// before it was written off. An <c>Idempotency-Key</c> is required: a retry never records it twice.
    /// </remarks>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="recordPayment">The request body.</param>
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
    Task<Invoice> CreateAsync(
        string id,
        RecordPayment recordPayment,
        InvoicesPaymentsCreateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Reverse a payment
    /// </summary>
    /// <remarks>
    /// Records that a payment recorded by hand was clawed back in whole (returned, charged back…).
    /// An <c>Idempotency-Key</c> is required.
    /// </remarks>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="paymentId">The <c>payment_id</c> path parameter.</param>
    /// <param name="reversePayment">The request body.</param>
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
    Task<Invoice> ReverseAsync(
        string id,
        string paymentId,
        ReversePayment reversePayment,
        InvoicesPaymentsReverseOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>invoices.payments</c> operations, returning the status and headers of the response with its body.</summary>
public interface IInvoicesPaymentsApiWithRawResponse
{
    /// <summary><see cref="IInvoicesPaymentsApi.CreateAsync"/>, with the status and headers of the response.</summary>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="recordPayment">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Invoice>> CreateAsync(
        string id,
        RecordPayment recordPayment,
        InvoicesPaymentsCreateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary><see cref="IInvoicesPaymentsApi.ReverseAsync"/>, with the status and headers of the response.</summary>
    /// <param name="id">The <c>id</c> path parameter.</param>
    /// <param name="paymentId">The <c>payment_id</c> path parameter.</param>
    /// <param name="reversePayment">The request body.</param>
    /// <param name="options">The query and header parameters.</param>
    /// <param name="requestOptions">Headers, timeout, retries or idempotency key of this call.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<ApiResponse<Invoice>> ReverseAsync(
        string id,
        string paymentId,
        ReversePayment reversePayment,
        InvoicesPaymentsReverseOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>The <c>invoices.payments</c> operations. Get it from <see cref="InvoicesApi.Payments"/>.</summary>
public sealed partial class InvoicesPaymentsApi : IInvoicesPaymentsApi
{
    internal InvoicesPaymentsApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
    }

    /// <inheritdoc cref="IInvoicesPaymentsApi.WithRawResponse"/>
    public InvoicesPaymentsApiWithRawResponse WithRawResponse { get; }

    IInvoicesPaymentsApiWithRawResponse IInvoicesPaymentsApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc/>
    public async Task<Invoice> CreateAsync(
        string id,
        RecordPayment recordPayment,
        InvoicesPaymentsCreateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .CreateAsync(id, recordPayment, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc/>
    public async Task<Invoice> ReverseAsync(
        string id,
        string paymentId,
        ReversePayment reversePayment,
        InvoicesPaymentsReverseOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var response = await WithRawResponse
            .ReverseAsync(id, paymentId, reversePayment, options, requestOptions, cancellationToken)
            .ConfigureAwait(false);
        return response.Value;
    }
}

/// <summary>The <c>invoices.payments</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class InvoicesPaymentsApiWithRawResponse : IInvoicesPaymentsApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal InvoicesPaymentsApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Invoice>> CreateAsync(
        string id,
        RecordPayment recordPayment,
        InvoicesPaymentsCreateOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(id);
        ArgumentNullException.ThrowIfNull(recordPayment);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/invoices/{Uri.EscapeDataString(id)}/payments",
            "invoices_payments.create"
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
        request.SetJsonBody(recordPayment, MeteroidJsonContext.Default.RecordPayment);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.Invoice,
            requestOptions,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<ApiResponse<Invoice>> ReverseAsync(
        string id,
        string paymentId,
        ReversePayment reversePayment,
        InvoicesPaymentsReverseOptions options,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(id);
        ArgumentException.ThrowIfNullOrEmpty(paymentId);
        ArgumentNullException.ThrowIfNull(reversePayment);
        ArgumentNullException.ThrowIfNull(options);

        var request = new ApiRequest(
            HttpMethod.Post,
            $"/api/v2/invoices/{Uri.EscapeDataString(id)}/payments/{Uri.EscapeDataString(paymentId)}/reverse",
            "invoices_payments.reverse"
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
        request.SetJsonBody(reversePayment, MeteroidJsonContext.Default.ReversePayment);
        return _transport.SendJsonAsync(
            request,
            MeteroidJsonContext.Default.Invoice,
            requestOptions,
            cancellationToken
        );
    }
}
