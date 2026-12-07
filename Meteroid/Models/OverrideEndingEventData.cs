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
/// A customer or resource override with an end ends within a week
/// (<c>entitlement.override_ending_soon</c>) or has ended (<c>entitlement.override_ended</c>), once per end.
/// </summary>
public sealed partial record OverrideEndingEventData
{
    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>The <c>effect</c> property.</summary>
    [JsonPropertyName("effect")]
    public required string Effect { get; init; }

    /// <summary>
    /// The override, as <c>/customers/{id}/entitlement-overrides/{id}</c> names it across its edits.
    /// </summary>
    [JsonPropertyName("entitlement_override")]
    public required string EntitlementOverride { get; init; }

    /// <summary>The <c>feature</c> property.</summary>
    [JsonPropertyName("feature")]
    public required FeatureRef Feature { get; init; }

    /// <summary>The <c>reason</c> property.</summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// The stored resource it overrides; absent for the whole customer.
    /// </summary>
    [JsonPropertyName("resource")]
    public string? Resource { get; init; }

    /// <summary>The <c>valid_until</c> property.</summary>
    [JsonPropertyName("valid_until")]
    public required DateTimeOffset ValidUntil { get; init; }

    /// <summary>The <c>value</c> property.</summary>
    [JsonPropertyName("value")]
    public required IReadOnlyDictionary<string, JsonNode> Value { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(OverrideEndingEventData? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(Effect, other.Effect)
        && global::Meteroid.Equality.Equal(EntitlementOverride, other.EntitlementOverride)
        && global::Meteroid.Equality.Equal(Feature, other.Feature)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(Resource, other.Resource)
        && global::Meteroid.Equality.Equal(ValidUntil, other.ValidUntil)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(Effect));
        hash.Add(global::Meteroid.Equality.Hash(EntitlementOverride));
        hash.Add(global::Meteroid.Equality.Hash(Feature));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(Resource));
        hash.Add(global::Meteroid.Equality.Hash(ValidUntil));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
