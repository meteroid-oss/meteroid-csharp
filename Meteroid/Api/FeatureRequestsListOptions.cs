// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="FeatureRequestsApi.ListAsync"/>.</summary>
public sealed record FeatureRequestsListOptions
{
    /// <summary>
    /// Only those in one of these statuses: repeat the parameter for several.
    /// </summary>
    public List<FeatureRequestStatus>? Status { get; init; }

    /// <summary>
    /// Only the customer's (id or external id).
    /// </summary>
    public string? Customer { get; init; }

    /// <summary>
    /// Only those asking for this feature (code or id).
    /// </summary>
    public string? Feature { get; init; }

    /// <summary>
    /// Only those asking for this plan (code or id).
    /// </summary>
    public string? Plan { get; init; }

    /// <summary>
    /// Only those asking for this add-on (code or id).
    /// </summary>
    public string? AddOn { get; init; }

    /// <summary>
    /// Only those asking for this product (code or id).
    /// </summary>
    public string? Product { get; init; }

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
