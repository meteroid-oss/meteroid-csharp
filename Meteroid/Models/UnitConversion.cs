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
/// Usage divided by <c>factor</c> (tokens priced per 1M: 1000000), then each period's total rounded.
/// </summary>
public sealed partial record UnitConversion
{
    /// <summary>
    /// What usage is divided by, 1 or more.
    /// </summary>
    [JsonPropertyName("factor")]
    public required int Factor { get; init; }

    /// <summary>
    /// How each period's divided total is rounded.
    /// </summary>
    [JsonPropertyName("rounding")]
    public required Rounding Rounding { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UnitConversion? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Factor, other.Factor)
        && global::Meteroid.Equality.Equal(Rounding, other.Rounding)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Factor));
        hash.Add(global::Meteroid.Equality.Hash(Rounding));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
