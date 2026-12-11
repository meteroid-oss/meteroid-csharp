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
/// The usage levels a visitor picks between.
/// </summary>
public sealed partial record CardLevels
{
    /// <summary>
    /// By the usage they include, smallest first.
    /// </summary>
    [JsonPropertyName("levels")]
    public required IReadOnlyList<CardLevel> Levels { get; init; }

    /// <summary>
    /// What its metric measures: for money, a level is an amount in the page's currency and its
    /// overage rate a share of the amount past it.
    /// </summary>
    [JsonPropertyName("measures")]
    public required MetricMeasure Measures { get; init; }

    /// <summary>
    /// What the charge counts, as its metric names it.
    /// </summary>
    [JsonPropertyName("metric_name")]
    public string? MetricName { get; init; }

    /// <summary>
    /// A last stop past the largest level, sold by contacting sales; none when the ladder sells
    /// nothing so.
    /// </summary>
    [JsonPropertyName("more")]
    public LevelsMore? More { get; init; }

    /// <summary>
    /// The charge's name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// The metric's unit, for several ("tokens").
    /// </summary>
    [JsonPropertyName("unit_plural")]
    public string? UnitPlural { get; init; }

    /// <summary>
    /// The metric's unit, for one ("token").
    /// </summary>
    [JsonPropertyName("unit_singular")]
    public string? UnitSingular { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CardLevels? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Levels, other.Levels)
        && global::Meteroid.Equality.Equal(Measures, other.Measures)
        && global::Meteroid.Equality.Equal(MetricName, other.MetricName)
        && global::Meteroid.Equality.Equal(More, other.More)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(UnitPlural, other.UnitPlural)
        && global::Meteroid.Equality.Equal(UnitSingular, other.UnitSingular)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Levels));
        hash.Add(global::Meteroid.Equality.Hash(Measures));
        hash.Add(global::Meteroid.Equality.Hash(MetricName));
        hash.Add(global::Meteroid.Equality.Hash(More));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(UnitPlural));
        hash.Add(global::Meteroid.Equality.Hash(UnitSingular));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
