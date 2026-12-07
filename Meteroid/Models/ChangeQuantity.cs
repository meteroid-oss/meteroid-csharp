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
/// A new count of a managed quantity: <c>set</c> or <c>delta</c>, not both.
/// </summary>
public sealed partial record ChangeQuantity
{
    /// <summary>
    /// When an increase is in force: <c>immediate</c> (the default) or <c>on_payment</c> of its invoice. A
    /// decrease follows the quantity's policy either way.
    /// </summary>
    [JsonPropertyName("activation")]
    public SeatActivation? Activation { get; init; }

    /// <summary>
    /// The change of the count: <c>"+1"</c>, <c>"-2"</c>.
    /// </summary>
    [JsonPropertyName("delta")]
    public string? Delta { get; init; }

    /// <summary>
    /// The count to hold.
    /// </summary>
    [JsonPropertyName("set")]
    public string? Set { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(ChangeQuantity? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Activation, other.Activation)
        && global::Meteroid.Equality.Equal(Delta, other.Delta)
        && global::Meteroid.Equality.Equal(Set, other.Set)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Activation));
        hash.Add(global::Meteroid.Equality.Hash(Delta));
        hash.Add(global::Meteroid.Equality.Hash(Set));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
