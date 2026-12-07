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
/// A merge patch of the type's fields that change; the others, sent, must read as they are.
/// </summary>
public sealed partial record UpdateFeatureType
{
    /// <summary>
    /// Fixed.
    /// </summary>
    [JsonPropertyName("counted_by")]
    public LimitCountedBy? CountedBy { get; init; }

    /// <summary>
    /// Fixed.
    /// </summary>
    [JsonPropertyName("credit_unit")]
    public string? CreditUnit { get; init; }

    /// <summary>The <c>higher_is_better</c> property.</summary>
    [JsonPropertyName("higher_is_better")]
    public bool? HigherIsBetter { get; init; }

    /// <summary>
    /// Fixed.
    /// </summary>
    [JsonPropertyName("metric")]
    public string? Metric { get; init; }

    /// <summary>The <c>options</c> property.</summary>
    [JsonPropertyName("options")]
    public IReadOnlyList<string>? Options { get; init; }

    /// <summary>The <c>ordered</c> property.</summary>
    [JsonPropertyName("ordered")]
    public bool? Ordered { get; init; }

    /// <summary>
    /// <c>null</c>: per subscription again.
    /// </summary>
    [JsonPropertyName("per_unit_of")]
    public string? PerUnitOf { get; init; }

    /// <summary>The <c>policy</c> property.</summary>
    [JsonPropertyName("policy")]
    public Policy? Policy { get; init; }

    /// <summary>
    /// Fixed.
    /// </summary>
    [JsonPropertyName("type")]
    public FeatureKind? Type { get; init; }

    /// <summary>
    /// Fixed.
    /// </summary>
    [JsonPropertyName("value_type")]
    public FeatureValueType? ValueType { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UpdateFeatureType? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(CountedBy, other.CountedBy)
        && global::Meteroid.Equality.Equal(CreditUnit, other.CreditUnit)
        && global::Meteroid.Equality.Equal(HigherIsBetter, other.HigherIsBetter)
        && global::Meteroid.Equality.Equal(Metric, other.Metric)
        && global::Meteroid.Equality.Equal(Options, other.Options)
        && global::Meteroid.Equality.Equal(Ordered, other.Ordered)
        && global::Meteroid.Equality.Equal(PerUnitOf, other.PerUnitOf)
        && global::Meteroid.Equality.Equal(Policy, other.Policy)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(ValueType, other.ValueType)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(CountedBy));
        hash.Add(global::Meteroid.Equality.Hash(CreditUnit));
        hash.Add(global::Meteroid.Equality.Hash(HigherIsBetter));
        hash.Add(global::Meteroid.Equality.Hash(Metric));
        hash.Add(global::Meteroid.Equality.Hash(Options));
        hash.Add(global::Meteroid.Equality.Hash(Ordered));
        hash.Add(global::Meteroid.Equality.Hash(PerUnitOf));
        hash.Add(global::Meteroid.Equality.Hash(Policy));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(ValueType));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
