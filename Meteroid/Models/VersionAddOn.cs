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
/// An add-on the version offers.
/// </summary>
public sealed partial record VersionAddOn
{
    /// <summary>
    /// The add-on, by code (id or code on input).
    /// </summary>
    [JsonPropertyName("add_on")]
    public required string AddOn { get; init; }

    /// <summary>
    /// How many of it a subscription may hold; overrides the add-on's own.
    /// </summary>
    [JsonPropertyName("max_instances")]
    public int? MaxInstances { get; init; }

    /// <summary>
    /// Customers may add it themselves (portal, checkout); overrides the add-on's own.
    /// </summary>
    [JsonPropertyName("self_serviceable")]
    public bool? SelfServiceable { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(VersionAddOn? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddOn, other.AddOn)
        && global::Meteroid.Equality.Equal(MaxInstances, other.MaxInstances)
        && global::Meteroid.Equality.Equal(SelfServiceable, other.SelfServiceable)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddOn));
        hash.Add(global::Meteroid.Equality.Hash(MaxInstances));
        hash.Add(global::Meteroid.Equality.Hash(SelfServiceable));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
