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
/// One row to create. <c>effect</c> defaults to the source's: Set to for defaults, plans,
/// subscriptions and customer overrides, Add (several instances) or Raise to for add-ons.
/// </summary>
public sealed partial record EntitlementSpecRequest
{
    /// <summary>The <c>condition</c> property.</summary>
    [JsonPropertyName("condition")]
    public IReadOnlyDictionary<string, IReadOnlyList<string>>? Condition { get; init; }

    /// <summary>The <c>effect</c> property.</summary>
    [JsonPropertyName("effect")]
    public EntitlementEffect? Effect { get; init; }

    /// <summary>The <c>feature_id</c> property.</summary>
    [JsonPropertyName("feature_id")]
    public required string FeatureId { get; init; }

    /// <summary>The <c>level</c> property.</summary>
    [JsonPropertyName("level")]
    public EntitlementLevel? Level { get; init; }

    /// <summary>The <c>level_type_id</c> property.</summary>
    [JsonPropertyName("level_type_id")]
    public string? LevelTypeId { get; init; }

    /// <summary>
    /// Set to rows only.
    /// </summary>
    [JsonPropertyName("policy_override")]
    public FeaturePolicy? PolicyOverride { get; init; }

    /// <summary>The <c>reason</c> property.</summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>The <c>valid_from</c> property.</summary>
    [JsonPropertyName("valid_from")]
    public DateTimeOffset? ValidFrom { get; init; }

    /// <summary>The <c>valid_until</c> property.</summary>
    [JsonPropertyName("valid_until")]
    public DateTimeOffset? ValidUntil { get; init; }

    /// <summary>The <c>value</c> property.</summary>
    [JsonPropertyName("value")]
    public required EntitlementValue Value { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(EntitlementSpecRequest? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Condition, other.Condition)
        && global::Meteroid.Equality.Equal(Effect, other.Effect)
        && global::Meteroid.Equality.Equal(FeatureId, other.FeatureId)
        && global::Meteroid.Equality.Equal(Level, other.Level)
        && global::Meteroid.Equality.Equal(LevelTypeId, other.LevelTypeId)
        && global::Meteroid.Equality.Equal(PolicyOverride, other.PolicyOverride)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(ValidFrom, other.ValidFrom)
        && global::Meteroid.Equality.Equal(ValidUntil, other.ValidUntil)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Condition));
        hash.Add(global::Meteroid.Equality.Hash(Effect));
        hash.Add(global::Meteroid.Equality.Hash(FeatureId));
        hash.Add(global::Meteroid.Equality.Hash(Level));
        hash.Add(global::Meteroid.Equality.Hash(LevelTypeId));
        hash.Add(global::Meteroid.Equality.Hash(PolicyOverride));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(ValidFrom));
        hash.Add(global::Meteroid.Equality.Hash(ValidUntil));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
