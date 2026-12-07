// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// A subscription's timeline written again over a change.
/// </summary>
public sealed partial record TimelineEffect
{
    /// <summary>The <c>entries</c> property.</summary>
    [JsonPropertyName("entries")]
    public required IReadOnlyList<TimelineEntry> Entries { get; init; }

    /// <summary>
    /// The same with the change.
    /// </summary>
    [JsonPropertyName("invoices_after")]
    public required IReadOnlyList<TimelineInvoice> InvoicesAfter { get; init; }

    /// <summary>
    /// The invoices ahead without the change, fixed fees before tax and credits.
    /// </summary>
    [JsonPropertyName("invoices_before")]
    public required IReadOnlyList<TimelineInvoice> InvoicesBefore { get; init; }

    /// <summary>The <c>total_after</c> property.</summary>
    [JsonPropertyName("total_after")]
    public required long TotalAfter { get; init; }

    /// <summary>The <c>total_before</c> property.</summary>
    [JsonPropertyName("total_before")]
    public required long TotalBefore { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(TimelineEffect? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Entries, other.Entries)
        && global::Meteroid.Equality.Equal(InvoicesAfter, other.InvoicesAfter)
        && global::Meteroid.Equality.Equal(InvoicesBefore, other.InvoicesBefore)
        && global::Meteroid.Equality.Equal(TotalAfter, other.TotalAfter)
        && global::Meteroid.Equality.Equal(TotalBefore, other.TotalBefore)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Entries));
        hash.Add(global::Meteroid.Equality.Hash(InvoicesAfter));
        hash.Add(global::Meteroid.Equality.Hash(InvoicesBefore));
        hash.Add(global::Meteroid.Equality.Hash(TotalAfter));
        hash.Add(global::Meteroid.Equality.Hash(TotalBefore));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
