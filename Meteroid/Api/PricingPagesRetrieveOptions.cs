// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="PricingPagesApi.RetrieveAsync"/>.</summary>
public sealed record PricingPagesRetrieveOptions
{
    /// <summary>
    /// A currency the ladder is sold in; the default when left out or not sold in.
    /// </summary>
    public string? Currency { get; init; }

    /// <summary>
    /// An option alias of the page's switch; the first when left out or not on it.
    /// </summary>
    public string? Option { get; init; }
}
