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
/// A managed quantity the subscription holds (seats).
/// </summary>
public sealed partial record QuantityState
{
    /// <summary>
    /// The count in force now, as a decimal string.
    /// </summary>
    [JsonPropertyName("held")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal Held { get; init; }

    /// <summary>
    /// The counts to come, soonest first, each the count once it applies.
    /// </summary>
    [JsonPropertyName("pending")]
    public required IReadOnlyList<PendingQuantity> Pending { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(QuantityState? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Held, other.Held)
        && global::Meteroid.Equality.Equal(Pending, other.Pending)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Held));
        hash.Add(global::Meteroid.Equality.Hash(Pending));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
