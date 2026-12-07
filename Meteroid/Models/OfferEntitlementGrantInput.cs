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
/// A feature's value for the window, as written.
/// </summary>
public sealed partial record OfferEntitlementGrantInput
{
    /// <summary>
    /// <c>set</c>, the only effect a subscription's row takes, when left out.
    /// </summary>
    [JsonPropertyName("effect")]
    public EntitlementEffect? Effect { get; init; }

    /// <summary>
    /// The feature, by code or id.
    /// </summary>
    [JsonPropertyName("feature")]
    public required string Feature { get; init; }

    /// <summary>
    /// <c>entitlement</c>: names this variant of <c>OfferGrantInput</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "entitlement";

    /// <summary>The <c>value</c> property.</summary>
    [JsonPropertyName("value")]
    public required EntitlementValue Value { get; init; }

    /// <summary>The <c>window</c> property.</summary>
    [JsonPropertyName("window")]
    public required OfferGrantWindowInput Window { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(OfferEntitlementGrantInput? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Effect, other.Effect)
        && global::Meteroid.Equality.Equal(Feature, other.Feature)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(Window, other.Window)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Effect));
        hash.Add(global::Meteroid.Equality.Hash(Feature));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(Window));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
