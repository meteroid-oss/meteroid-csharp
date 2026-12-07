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
/// Every unit priced by the tier the total reaches.
/// </summary>
public sealed partial record VolumeModel
{
    /// <summary>
    /// 1 to 100 tiers, the first starting at unit 0, ascending.
    /// </summary>
    [JsonPropertyName("tiers")]
    public required IReadOnlyList<Tier> Tiers { get; init; }

    /// <summary>
    /// <c>volume</c>: names this variant of <c>PriceModel</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "volume";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(VolumeModel? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Tiers, other.Tiers)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Tiers));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
