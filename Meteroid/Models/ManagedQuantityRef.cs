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
/// A count each subscription holds and changes (seats), shared by the charges naming it.
/// </summary>
public sealed partial record ManagedQuantityRef
{
    /// <summary>
    /// Refused: a subscription sets its starting count.
    /// </summary>
    [JsonPropertyName("initial")]
    public int? Initial { get; init; }

    /// <summary>
    /// The most units a subscription holds.
    /// </summary>
    [JsonPropertyName("max")]
    public int? Max { get; init; }

    /// <summary>
    /// The fewest units a subscription holds.
    /// </summary>
    [JsonPropertyName("min")]
    public int? Min { get; init; }

    /// <summary>
    /// The managed quantity, by code or id.
    /// </summary>
    [JsonPropertyName("quantity")]
    public required string Quantity { get; init; }

    /// <summary>
    /// <c>managed</c>: names this variant of <c>Quantity</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "managed";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(ManagedQuantityRef? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Initial, other.Initial)
        && global::Meteroid.Equality.Equal(Max, other.Max)
        && global::Meteroid.Equality.Equal(Min, other.Min)
        && global::Meteroid.Equality.Equal(Quantity, other.Quantity)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Initial));
        hash.Add(global::Meteroid.Equality.Hash(Max));
        hash.Add(global::Meteroid.Equality.Hash(Min));
        hash.Add(global::Meteroid.Equality.Hash(Quantity));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
