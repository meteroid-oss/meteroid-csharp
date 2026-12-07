// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="CancellationFlowRetentionReasonsApi.ListAsync"/>.</summary>
public sealed record CancellationFlowRetentionReasonsListOptions
{
    /// <summary>
    /// The archived too, after the live; false by default.
    /// </summary>
    public bool? IncludeArchived { get; init; }
}
