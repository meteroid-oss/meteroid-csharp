// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="EntitlementsApi.ListForCustomerAsync"/>.</summary>
public sealed record EntitlementsListForCustomerOptions
{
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
    /// Asserted attributes, as <c>attributes[&lt;type&gt;.&lt;attribute&gt;]=&lt;value&gt;</c>; a stored resource's own win
    /// </summary>
    public Dictionary<string, string>? Attributes { get; init; }

    /// <summary>
    /// The <c>ETag</c> of a previous answer
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
