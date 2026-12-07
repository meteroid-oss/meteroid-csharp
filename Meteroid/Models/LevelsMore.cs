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
/// Where the levels lead past their largest: sales.
/// </summary>
public sealed partial record LevelsMore
{
    /// <summary>
    /// Where to contact sales.
    /// </summary>
    [JsonPropertyName("contact_url")]
    public string? ContactUrl { get; init; }

    /// <summary>
    /// The sales-led plan of the ladder it leads to; none when it is the card's own.
    /// </summary>
    [JsonPropertyName("plan_name")]
    public string? PlanName { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(LevelsMore? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(ContactUrl, other.ContactUrl)
        && global::Meteroid.Equality.Equal(PlanName, other.PlanName)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(ContactUrl));
        hash.Add(global::Meteroid.Equality.Hash(PlanName));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
