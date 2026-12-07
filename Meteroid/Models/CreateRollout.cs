// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>CreateRollout</c> object.</summary>
public sealed partial record CreateRollout
{
    /// <summary>
    /// Only the subscriptions in these currencies; empty: every currency.
    /// </summary>
    [JsonPropertyName("currencies")]
    public IReadOnlyList<string>? Currencies { get; init; }

    /// <summary>The <c>customers</c> property.</summary>
    [JsonPropertyName("customers")]
    public RolloutCustomersInput? Customers { get; init; }

    /// <summary>
    /// An indexation's percent: more than -100, at most 100, not 0.
    /// </summary>
    [JsonPropertyName("index_percent")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? IndexPercent { get; init; }

    /// <summary>The <c>kind</c> property.</summary>
    [JsonPropertyName("kind")]
    public required RolloutKind Kind { get; init; }

    /// <summary>
    /// 1 to 200 characters.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// A plan move archiving its source plan when scheduled; false by default.
    /// </summary>
    [JsonPropertyName("retire_source")]
    public bool? RetireSource { get; init; }

    /// <summary>The <c>settings</c> property.</summary>
    [JsonPropertyName("settings")]
    public RolloutSettingsInput? Settings { get; init; }

    /// <summary>
    /// The plan whose live subscriptions move, by id or code.
    /// </summary>
    [JsonPropertyName("source_plan")]
    public required string SourcePlan { get; init; }

    /// <summary>
    /// Its versions whose subscriptions move; empty: every version but the target.
    /// </summary>
    [JsonPropertyName("source_versions")]
    public IReadOnlyList<int>? SourceVersions { get; init; }

    /// <summary>
    /// A move's plan, by id or code: the source plan when left out (a version move).
    /// </summary>
    [JsonPropertyName("target_plan")]
    public string? TargetPlan { get; init; }

    /// <summary>
    /// A move's published version of <c>target_plan</c>; its latest when left out.
    /// </summary>
    [JsonPropertyName("target_version")]
    public int? TargetVersion { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreateRollout? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Currencies, other.Currencies)
        && global::Meteroid.Equality.Equal(Customers, other.Customers)
        && global::Meteroid.Equality.Equal(IndexPercent, other.IndexPercent)
        && global::Meteroid.Equality.Equal(Kind, other.Kind)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(RetireSource, other.RetireSource)
        && global::Meteroid.Equality.Equal(Settings, other.Settings)
        && global::Meteroid.Equality.Equal(SourcePlan, other.SourcePlan)
        && global::Meteroid.Equality.Equal(SourceVersions, other.SourceVersions)
        && global::Meteroid.Equality.Equal(TargetPlan, other.TargetPlan)
        && global::Meteroid.Equality.Equal(TargetVersion, other.TargetVersion)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Currencies));
        hash.Add(global::Meteroid.Equality.Hash(Customers));
        hash.Add(global::Meteroid.Equality.Hash(IndexPercent));
        hash.Add(global::Meteroid.Equality.Hash(Kind));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(RetireSource));
        hash.Add(global::Meteroid.Equality.Hash(Settings));
        hash.Add(global::Meteroid.Equality.Hash(SourcePlan));
        hash.Add(global::Meteroid.Equality.Hash(SourceVersions));
        hash.Add(global::Meteroid.Equality.Hash(TargetPlan));
        hash.Add(global::Meteroid.Equality.Hash(TargetVersion));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
