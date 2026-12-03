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
/// Merged entitlement value for a feature for a specific customer, enriched with live usage data.
/// </summary>
public sealed partial record EffectiveEntitlement
{
    /// <summary>The <c>feature</c> property.</summary>
    [JsonPropertyName("feature")]
    public required FeatureRef Feature { get; init; }

    /// <summary>
    /// On a subscription's entitlements, when another subscription decides the value.
    /// </summary>
    [JsonPropertyName("own_grant")]
    public SubscriptionGrant? OwnGrant { get; init; }

    /// <summary>The <c>value</c> property.</summary>
    [JsonPropertyName("value")]
    public required EffectiveEntitlementValue Value { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(EffectiveEntitlement? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Feature, other.Feature)
        && global::Meteroid.Equality.Equal(OwnGrant, other.OwnGrant)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Feature));
        hash.Add(global::Meteroid.Equality.Hash(OwnGrant));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
