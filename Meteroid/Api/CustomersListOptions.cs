// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="CustomersApi.ListAsync"/>.</summary>
public sealed record CustomersListOptions
{
    /// <summary>
    /// Sort order. Format: <c>column.direction</c>. Allowed columns: <c>name</c>, <c>email</c>, <c>alias</c>, <c>created_at</c>. Direction: <c>asc</c> or <c>desc</c>. Default: <c>created_at.desc</c>.
    /// </summary>
    public string? OrderBy { get; init; }

    /// <summary>
    /// Page number (0-indexed)
    /// </summary>
    public int? Page { get; init; }

    /// <summary>
    /// Number of items per page
    /// </summary>
    public int? PerPage { get; init; }

    /// <summary>The <c>search</c> query parameter.</summary>
    public string? Search { get; init; }

    /// <summary>
    /// Flattened into the list's query, a value reads as text: parsed from it.
    /// </summary>
    public bool? Archived { get; init; }
}
