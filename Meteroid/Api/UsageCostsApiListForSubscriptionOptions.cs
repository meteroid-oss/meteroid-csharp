// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="UsageCostsApi.ListForSubscriptionAsync"/>; the <c>required</c> ones must be set.</summary>
public sealed record UsageCostsApiListForSubscriptionOptions
{
    /// <summary>
    /// The metric, by code (or id).
    /// </summary>
    public required string Metric { get; init; }

    /// <summary>
    /// How long each bucket is.
    /// </summary>
    public required Granularity Granularity { get; init; }

    /// <summary>
    /// The start, inclusive: a date or an RFC 3339 date-time.
    /// </summary>
    public required string From { get; init; }

    /// <summary>
    /// The end, exclusive; at most 93 days after <c>from</c>.
    /// </summary>
    public required string To { get; init; }

    /// <summary>
    /// An event property to split the usage by.
    /// </summary>
    public string? GroupBy { get; init; }
}
