// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="ChecksApi.CheckEntitlementAsync"/>.</summary>
public sealed record ChecksCheckEntitlementOptions
{
    /// <summary>
    /// Units about to be consumed. Defaults to 1. <c>0</c> asks whether the customer is still within
    /// the limit: refused once usage is already past a limit that refuses, as a credit balance
    /// below 0 is.
    /// </summary>
    public decimal? Requested { get; init; }

    /// <summary>
    /// Limits counted by your app: replaces the stored count for this request. Server key only.
    /// </summary>
    public decimal? CurrentCount { get; init; }

    /// <summary>
    /// Adds how each level's value was built. Server key only.
    /// </summary>
    public bool? Explain { get; init; }

    /// <summary>
    /// Deprecated: also applies that subscription's credit at zero, as before.
    /// The subscription deciding the feature still answers for its value.
    /// </summary>
    public string? SubscriptionId { get; init; }

    /// <summary>
    /// At most one resource, as <c>resources[&lt;key&gt;]=&lt;value&gt;</c>
    /// </summary>
    public Dictionary<string, string>? Resources { get; init; }

    /// <summary>
    /// Asserted attributes, as <c>attributes[&lt;type&gt;.&lt;attribute&gt;]=&lt;value&gt;</c>
    /// </summary>
    public Dictionary<string, string>? Attributes { get; init; }

    /// <summary>
    /// No longer supported: limits are not grouped, and a check sending <c>group[&lt;property&gt;]</c> is refused with 400
    /// </summary>
    public Dictionary<string, string>? Group { get; init; }
}
