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
/// A value: a number, a text, one of a select's options, or any JSON.
/// </summary>
public sealed partial record ValueFeature
{
    /// <summary>
    /// A number's direction: a higher one is the better grant (true by default).
    /// </summary>
    [JsonPropertyName("higher_is_better")]
    public bool? HigherIsBetter { get; init; }

    /// <summary>
    /// A select's options, distinct; one a row still holds cannot be removed.
    /// </summary>
    [JsonPropertyName("options")]
    public IReadOnlyList<string>? Options { get; init; }

    /// <summary>
    /// A select's options rank its grants, the last the best (false by default).
    /// </summary>
    [JsonPropertyName("ordered")]
    public bool? Ordered { get; init; }

    /// <summary>
    /// <c>value</c>: names this variant of <c>FeatureType</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "value";

    /// <summary>The <c>value_type</c> property.</summary>
    [JsonPropertyName("value_type")]
    public required FeatureValueType ValueType { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(ValueFeature? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(HigherIsBetter, other.HigherIsBetter)
        && global::Meteroid.Equality.Equal(Options, other.Options)
        && global::Meteroid.Equality.Equal(Ordered, other.Ordered)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(ValueType, other.ValueType)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(HigherIsBetter));
        hash.Add(global::Meteroid.Equality.Hash(Options));
        hash.Add(global::Meteroid.Equality.Hash(Ordered));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(ValueType));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
