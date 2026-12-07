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
/// Included credit left at expiry, carried once into a new grant.
/// </summary>
public sealed partial record Rollover
{
    /// <summary>
    /// When the rolled-over credit expires.
    /// </summary>
    [JsonPropertyName("expires_after")]
    public required Expiry ExpiresAfter { get; init; }

    /// <summary>
    /// Cap per rolled grant, positive, a decimal string in the grant's currency (major unit) or
    /// credit unit; none carries all that is left.
    /// </summary>
    [JsonPropertyName("max_amount_decimal")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? MaxAmountDecimal { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Rollover? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(ExpiresAfter, other.ExpiresAfter)
        && global::Meteroid.Equality.Equal(MaxAmountDecimal, other.MaxAmountDecimal)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(ExpiresAfter));
        hash.Add(global::Meteroid.Equality.Hash(MaxAmountDecimal));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
