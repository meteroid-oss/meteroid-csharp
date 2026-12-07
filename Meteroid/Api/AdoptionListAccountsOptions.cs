// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="AdoptionApi.ListAccountsAsync"/>.</summary>
public sealed record AdoptionListAccountsOptions
{
    /// <summary>
    /// <c>in_progress</c>, <c>stalled</c> or <c>completed</c>, comma separated; every status when left out.
    /// </summary>
    public string? Status { get; init; }

    /// <summary>
    /// Stall reasons, comma separated.
    /// </summary>
    public string? Reason { get; init; }

    /// <summary>
    /// Customers created in the last N days; all time when left out.
    /// </summary>
    public int? CreatedWithinDays { get; init; }

    /// <summary>
    /// <c>self_serve</c>, <c>sales</c>, <c>partner</c> or <c>unknown</c>, comma separated.
    /// </summary>
    public string? Motion { get; init; }

    /// <summary>
    /// Sources recorded on the first touch, comma separated.
    /// </summary>
    public string? Source { get; init; }

    /// <summary>
    /// Campaigns recorded on the first touch, comma separated.
    /// </summary>
    public string? Campaign { get; init; }

    /// <summary>
    /// Plan ids of the current subscription, comma separated.
    /// </summary>
    public string? Plan { get; init; }

    /// <summary>
    /// Owner user ids, comma separated.
    /// </summary>
    public string? Owner { get; init; }

    /// <summary>
    /// Matches the name or the external id.
    /// </summary>
    public string? Search { get; init; }

    /// <summary>
    /// <c>value</c> (money at stake first, the default), <c>days_stuck</c>, <c>created</c> or <c>name</c>. <c>created</c>
    /// and <c>name</c> keep their order between the hourly recomputations, for syncing.
    /// </summary>
    public string? Sort { get; init; }

    /// <summary>
    /// 1 to 1000; 100 by default.
    /// </summary>
    public int? Limit { get; init; }

    /// <summary>
    /// The <c>next_cursor</c> of the previous page; omit it for the first page. Send it back as is, with the same filters and <c>order</c>: pages never repeat or skip an item as the list changes. A cursor from another list is refused (<c>422 validation_failed</c>, <c>invalid</c> at <c>after</c>).
    /// </summary>
    public string? After { get; init; }
}
