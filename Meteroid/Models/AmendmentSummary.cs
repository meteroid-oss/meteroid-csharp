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
/// The names of what a scheduled amendment adds and removes.
/// </summary>
public sealed partial record AmendmentSummary
{
    /// <summary>
    /// The names of the add-ons it adds.
    /// </summary>
    [JsonPropertyName("added_add_ons")]
    public required IReadOnlyList<string> AddedAddOns { get; init; }

    /// <summary>
    /// The names of the charges it adds.
    /// </summary>
    [JsonPropertyName("added_charges")]
    public required IReadOnlyList<string> AddedCharges { get; init; }

    /// <summary>
    /// The names of the add-ons it removes.
    /// </summary>
    [JsonPropertyName("removed_add_ons")]
    public required IReadOnlyList<string> RemovedAddOns { get; init; }

    /// <summary>
    /// The names of the charges it removes.
    /// </summary>
    [JsonPropertyName("removed_charges")]
    public required IReadOnlyList<string> RemovedCharges { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(AmendmentSummary? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddedAddOns, other.AddedAddOns)
        && global::Meteroid.Equality.Equal(AddedCharges, other.AddedCharges)
        && global::Meteroid.Equality.Equal(RemovedAddOns, other.RemovedAddOns)
        && global::Meteroid.Equality.Equal(RemovedCharges, other.RemovedCharges)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddedAddOns));
        hash.Add(global::Meteroid.Equality.Hash(AddedCharges));
        hash.Add(global::Meteroid.Equality.Hash(RemovedAddOns));
        hash.Add(global::Meteroid.Equality.Hash(RemovedCharges));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
