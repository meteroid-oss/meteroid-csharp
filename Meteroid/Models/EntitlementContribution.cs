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
/// One row's part in a level's value.
/// </summary>
public sealed partial record EntitlementContribution
{
    /// <summary>The <c>condition</c> property.</summary>
    [JsonPropertyName("condition")]
    public IReadOnlyDictionary<string, IReadOnlyList<string>>? Condition { get; init; }

    /// <summary>The <c>discarded</c> property.</summary>
    [JsonPropertyName("discarded")]
    public DiscardReason? Discarded { get; init; }

    /// <summary>The <c>effect</c> property.</summary>
    [JsonPropertyName("effect")]
    public required EntitlementEffect Effect { get; init; }

    /// <summary>The <c>entitlement_id</c> property.</summary>
    [JsonPropertyName("entitlement_id")]
    public required string EntitlementId { get; init; }

    /// <summary>The <c>policy_override</c> property.</summary>
    [JsonPropertyName("policy_override")]
    public required bool PolicyOverride { get; init; }

    /// <summary>The <c>quantity</c> property.</summary>
    [JsonPropertyName("quantity")]
    public required int Quantity { get; init; }

    /// <summary>
    /// The value after this row; absent when it was discarded.
    /// </summary>
    [JsonPropertyName("running")]
    public EntitlementValue? Running { get; init; }

    /// <summary>
    /// The entity holding the row, as <c>&lt;type&gt;:&lt;id&gt;</c>.
    /// </summary>
    [JsonPropertyName("source")]
    public required string Source { get; init; }

    /// <summary>The <c>source_name</c> property.</summary>
    [JsonPropertyName("source_name")]
    public string? SourceName { get; init; }

    /// <summary>The <c>tier</c> property.</summary>
    [JsonPropertyName("tier")]
    public required EntitlementTier Tier { get; init; }

    /// <summary>
    /// A limit counted per unit of a managed quantity: the units held, which multiply <c>value</c>.
    /// </summary>
    [JsonPropertyName("units")]
    public int? Units { get; init; }

    /// <summary>The <c>value</c> property.</summary>
    [JsonPropertyName("value")]
    public required EntitlementValue Value { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(EntitlementContribution? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Condition, other.Condition)
        && global::Meteroid.Equality.Equal(Discarded, other.Discarded)
        && global::Meteroid.Equality.Equal(Effect, other.Effect)
        && global::Meteroid.Equality.Equal(EntitlementId, other.EntitlementId)
        && global::Meteroid.Equality.Equal(PolicyOverride, other.PolicyOverride)
        && global::Meteroid.Equality.Equal(Quantity, other.Quantity)
        && global::Meteroid.Equality.Equal(Running, other.Running)
        && global::Meteroid.Equality.Equal(Source, other.Source)
        && global::Meteroid.Equality.Equal(SourceName, other.SourceName)
        && global::Meteroid.Equality.Equal(Tier, other.Tier)
        && global::Meteroid.Equality.Equal(Units, other.Units)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Condition));
        hash.Add(global::Meteroid.Equality.Hash(Discarded));
        hash.Add(global::Meteroid.Equality.Hash(Effect));
        hash.Add(global::Meteroid.Equality.Hash(EntitlementId));
        hash.Add(global::Meteroid.Equality.Hash(PolicyOverride));
        hash.Add(global::Meteroid.Equality.Hash(Quantity));
        hash.Add(global::Meteroid.Equality.Hash(Running));
        hash.Add(global::Meteroid.Equality.Hash(Source));
        hash.Add(global::Meteroid.Equality.Hash(SourceName));
        hash.Add(global::Meteroid.Equality.Hash(Tier));
        hash.Add(global::Meteroid.Equality.Hash(Units));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
