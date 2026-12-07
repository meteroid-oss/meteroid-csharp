// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="UsageEventsApi.ListForSubscriptionAsync"/>; the <c>required</c> ones must be set.</summary>
public sealed record UsageEventsListForSubscriptionOptions
{
    /// <summary>
    /// The metric, by code (or id).
    /// </summary>
    public required string Metric { get; init; }

    /// <summary>
    /// The start, inclusive: a date or an RFC 3339 date-time.
    /// </summary>
    public required string From { get; init; }

    /// <summary>
    /// The end, exclusive; at most 93 days after <c>from</c>.
    /// </summary>
    public required string To { get; init; }

    /// <summary>
    /// How many events, 1 to 100; 20 by default.
    /// </summary>
    public int? Limit { get; init; }

    /// <summary>
    /// The <c>next_cursor</c> of the previous page; omit it for the first page. Send it back as is, with the same filters and <c>order</c>: pages never repeat or skip an item as the list changes. A cursor from another list is refused (<c>422 validation_failed</c>, <c>invalid</c> at <c>after</c>).
    /// </summary>
    public string? After { get; init; }
}
