// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="EntitlementsApi.CheckByQueryAsync"/>.</summary>
public sealed record EntitlementsCheckByQueryOptions
{
    /// <summary>
    /// The units about to be used, a decimal string; 1 by default. <c>0</c> asks whether the customer
    /// is still within the limit: refused once usage is already past a limit that refuses, as a
    /// credit balance below 0 is.
    /// </summary>
    public string? Requested { get; init; }

    /// <summary>
    /// A limit counted by your app: the count to check, instead of the last one reported.
    /// </summary>
    public string? CurrentCount { get; init; }

    /// <summary>
    /// Adds how each level's value was made (<c>explain</c> on each level).
    /// </summary>
    public bool? Explain { get; init; }

    /// <summary>
    /// A stored resource of the customer, by id
    /// </summary>
    public string? Resource { get; init; }

    /// <summary>
    /// With <c>resource[key]</c>: a resource, stored or not, by its type's code
    /// </summary>
    public string? ResourceType { get; init; }

    /// <summary>
    /// With <c>resource[type]</c>: the resource's key value
    /// </summary>
    public string? ResourceKey { get; init; }

    /// <summary>
    /// Asserted attributes, as <c>attributes[&lt;type&gt;.&lt;attribute&gt;]=&lt;value&gt;</c>
    /// </summary>
    public Dictionary<string, string>? Attributes { get; init; }
}
