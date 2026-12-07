// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="UsageApi.RetrieveForSubscriptionAsync"/>.</summary>
public sealed record UsageRetrieveForSubscriptionOptions
{
    /// <summary>
    /// The start, inclusive: a date or an RFC 3339 date-time; the current period's start when
    /// left out.
    /// </summary>
    public string? From { get; init; }

    /// <summary>
    /// The end, exclusive, at most 366 days after <c>from</c>; the current period's end when left
    /// out.
    /// </summary>
    public string? To { get; init; }

    /// <summary>
    /// Only this metric, by code (or id).
    /// </summary>
    public string? Metric { get; init; }
}
