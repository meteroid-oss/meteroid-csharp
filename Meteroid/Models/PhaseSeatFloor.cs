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
/// The least seats of a managed quantity the phase bills, over every charge counting it.
/// </summary>
public sealed partial record PhaseSeatFloor
{
    /// <summary>
    /// The managed quantity, by its id or its code; responses name it by code.
    /// </summary>
    [JsonPropertyName("managed_quantity")]
    public required string ManagedQuantity { get; init; }

    /// <summary>
    /// The least count billed, a whole decimal string.
    /// </summary>
    [JsonPropertyName("seats")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal Seats { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PhaseSeatFloor? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(ManagedQuantity, other.ManagedQuantity)
        && global::Meteroid.Equality.Equal(Seats, other.Seats)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(ManagedQuantity));
        hash.Add(global::Meteroid.Equality.Hash(Seats));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
