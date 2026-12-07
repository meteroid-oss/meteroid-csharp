// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="UsageApi.RetrieveUnattributedAsync"/>.</summary>
public sealed record UsageRetrieveUnattributedOptions
{
    /// <summary>
    /// The start, inclusive; the first day of the current month (UTC) when left out.
    /// </summary>
    public string? From { get; init; }

    /// <summary>
    /// The end, exclusive, at most 366 days after <c>from</c>; the first day of the next month when
    /// left out.
    /// </summary>
    public string? To { get; init; }
}
