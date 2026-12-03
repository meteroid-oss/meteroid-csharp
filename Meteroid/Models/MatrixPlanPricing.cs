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
/// Rates by dimension a matrix can hold: per unit, one or two dimensions, each key of exact
/// values, <c>*</c> only as the second for a cell of one dimension. Returned for such rates, as before
/// DIMENSION_RATES; other rates are returned as DIMENSION_RATES. Deprecated as input: read as
/// DIMENSION_RATES of exact values.
/// </summary>
public sealed partial record MatrixPlanPricing
{
    /// <summary>The <c>rates</c> property.</summary>
    [JsonPropertyName("rates")]
    public required IReadOnlyList<MatrixRow> Rates { get; init; }

    /// <summary>The <c>type</c> property.</summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "MATRIX";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(MatrixPlanPricing? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Rates, other.Rates)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Rates));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
