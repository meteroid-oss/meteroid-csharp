// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="FeaturesApi.ListAsync"/>.</summary>
public sealed record FeaturesListOptions
{
    /// <summary>
    /// Only the features of this product, by code or id.
    /// </summary>
    public string? Product { get; init; }

    /// <summary>
    /// Only the features of these statuses (repeatable); archived ones are left out unless
    /// asked.
    /// </summary>
    public List<FeatureStatus>? Status { get; init; }

    /// <summary>
    /// The archived features too; refused with <c>status</c>, which lists <c>archived</c> itself.
    /// </summary>
    public bool? IncludeArchived { get; init; }

    /// <summary>
    /// Only the features applying per this resource type (by code or id), or <c>customer</c>.
    /// </summary>
    public string? AppliesPer { get; init; }

    /// <summary>
    /// Only the limits counted this way: <c>events</c>, <c>app</c> or <c>credits</c>.
    /// </summary>
    public LimitCountedBy? CountedBy { get; init; }

    /// <summary>
    /// How many items, 1 to 100; 20 by default.
    /// </summary>
    public int? Limit { get; init; }

    /// <summary>
    /// The <c>next_cursor</c> of the previous page; omit it for the first page. Send it back as is, with the same filters and <c>order</c>: pages never repeat or skip an item as the list changes. A cursor from another list is refused (<c>422 validation_failed</c>, <c>invalid</c> at <c>after</c>).
    /// </summary>
    public string? After { get; init; }

    /// <summary>
    /// <c>desc</c>, newest first (the default), or <c>asc</c>, oldest first.
    /// </summary>
    public Order? Order { get; init; }
}
