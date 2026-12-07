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
/// The subscriptions for a resource of <c>resource_type</c> bill the usage of the events naming it;
/// the customer's bill the rest.
/// </summary>
public sealed partial record ResourceTypeAttribution
{
    /// <summary>
    /// The event property holding the resource's key; none: the type's keys.
    /// </summary>
    [JsonPropertyName("property")]
    public string? Property { get; init; }

    /// <summary>
    /// The resource type, by code (id or code on input).
    /// </summary>
    [JsonPropertyName("resource_type")]
    public required string ResourceType { get; init; }

    /// <summary>
    /// <c>resource_type</c>: names this variant of <c>AttributedTo</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "resource_type";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(ResourceTypeAttribution? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Property, other.Property)
        && global::Meteroid.Equality.Equal(ResourceType, other.ResourceType)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Property));
        hash.Add(global::Meteroid.Equality.Hash(ResourceType));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
