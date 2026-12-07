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

/// <summary>The <c>webhooks</c> operations, as <see cref="IMeteroidClient.Webhooks"/> exposes them; mock it in tests.</summary>
public interface IWebhooksApi
{
    /// <summary>The same operations, returning the status and headers of the response with its body.</summary>
    IWebhooksApiWithRawResponse WithRawResponse { get; }

    /// <summary>The <c>deliveries</c> operations.</summary>
    IWebhooksDeliveriesApi Deliveries { get; }

    /// <summary>The <c>endpoints</c> operations.</summary>
    IWebhooksEndpointsApi Endpoints { get; }

    /// <summary>The <c>events</c> operations.</summary>
    IWebhooksEventsApi Events { get; }
}

/// <summary>The <c>webhooks</c> operations, returning the status and headers of the response with its body.</summary>
public interface IWebhooksApiWithRawResponse
{
    /// <summary>The <c>deliveries</c> operations, returning the status and headers of the response with its body.</summary>
    IWebhooksDeliveriesApiWithRawResponse Deliveries { get; }

    /// <summary>The <c>endpoints</c> operations, returning the status and headers of the response with its body.</summary>
    IWebhooksEndpointsApiWithRawResponse Endpoints { get; }

    /// <summary>The <c>events</c> operations, returning the status and headers of the response with its body.</summary>
    IWebhooksEventsApiWithRawResponse Events { get; }
}

/// <summary>The <c>webhooks</c> operations. Get it from <see cref="MeteroidClient.Webhooks"/>.</summary>
public sealed partial class WebhooksApi : IWebhooksApi
{
    internal WebhooksApi(ApiTransport transport)
    {
        WithRawResponse = new(transport);
        Deliveries = new(transport);
        Endpoints = new(transport);
        Events = new(transport);
    }

    /// <inheritdoc cref="IWebhooksApi.WithRawResponse"/>
    public WebhooksApiWithRawResponse WithRawResponse { get; }

    IWebhooksApiWithRawResponse IWebhooksApi.WithRawResponse => WithRawResponse;

    /// <inheritdoc cref="IWebhooksApi.Deliveries"/>
    public WebhooksDeliveriesApi Deliveries { get; }

    IWebhooksDeliveriesApi IWebhooksApi.Deliveries => Deliveries;

    /// <inheritdoc cref="IWebhooksApi.Endpoints"/>
    public WebhooksEndpointsApi Endpoints { get; }

    IWebhooksEndpointsApi IWebhooksApi.Endpoints => Endpoints;

    /// <inheritdoc cref="IWebhooksApi.Events"/>
    public WebhooksEventsApi Events { get; }

    IWebhooksEventsApi IWebhooksApi.Events => Events;
}

/// <summary>The <c>webhooks</c> operations, returning the status and headers of the response with its body.</summary>
public sealed class WebhooksApiWithRawResponse : IWebhooksApiWithRawResponse
{
    private readonly ApiTransport _transport;

    internal WebhooksApiWithRawResponse(ApiTransport transport)
    {
        _transport = transport;
        Deliveries = new(transport);
        Endpoints = new(transport);
        Events = new(transport);
    }

    /// <inheritdoc cref="IWebhooksApiWithRawResponse.Deliveries"/>
    public WebhooksDeliveriesApiWithRawResponse Deliveries { get; }

    IWebhooksDeliveriesApiWithRawResponse IWebhooksApiWithRawResponse.Deliveries => Deliveries;

    /// <inheritdoc cref="IWebhooksApiWithRawResponse.Endpoints"/>
    public WebhooksEndpointsApiWithRawResponse Endpoints { get; }

    IWebhooksEndpointsApiWithRawResponse IWebhooksApiWithRawResponse.Endpoints => Endpoints;

    /// <inheritdoc cref="IWebhooksApiWithRawResponse.Events"/>
    public WebhooksEventsApiWithRawResponse Events { get; }

    IWebhooksEventsApiWithRawResponse IWebhooksApiWithRawResponse.Events => Events;
}
