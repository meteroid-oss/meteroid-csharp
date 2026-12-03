// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="CustomersApi.ListEntitlementsAsync"/>.</summary>
public sealed record CustomersListEntitlementsOptions
{
    /// <summary>
    /// At most one resource, as <c>resources[&lt;key&gt;]=&lt;value&gt;</c>
    /// </summary>
    public Dictionary<string, string>? Resources { get; init; }

    /// <summary>
    /// The <c>ETag</c> of a previous answer
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
