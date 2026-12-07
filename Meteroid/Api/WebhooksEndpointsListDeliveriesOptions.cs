// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="WebhooksEndpointsApi.ListDeliveriesAsync"/>.</summary>
public sealed record WebhooksEndpointsListDeliveriesOptions
{
    /// <summary>
    /// How many items, 1 to 100; 20 by default.
    /// </summary>
    public int? Limit { get; init; }

    /// <summary>
    /// The <c>next_cursor</c> of the previous page; omit it for the first page. Send it back as is, with the same filters and <c>order</c>: pages never repeat or skip an item as the list changes. A cursor from another list is refused (<c>422 validation_failed</c>, <c>invalid</c> at <c>after</c>). Here a cursor expires with its delivery, purged
    /// after 30 days by default (<c>WEBHOOK_RETENTION_DAYS</c> when self-hosted, 2 at least).
    /// </summary>
    public string? After { get; init; }

    /// <summary>
    /// Only the deliveries in one of these states: repeat the parameter for several
    /// (<c>?status=pending&amp;status=failed</c>).
    /// </summary>
    public List<DeliveryStatus>? Status { get; init; }
}
