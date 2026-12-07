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
/// The row the value comes from.
/// </summary>
public sealed partial record Origin
{
    /// <summary>The <c>effect</c> property.</summary>
    [JsonPropertyName("effect")]
    public required EntitlementEffect Effect { get; init; }

    /// <summary>The <c>entitlement</c> property.</summary>
    [JsonPropertyName("entitlement")]
    public required string Entitlement { get; init; }

    /// <summary>The <c>owner</c> property.</summary>
    [JsonPropertyName("owner")]
    public required EntitlementOwner Owner { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Origin? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Effect, other.Effect)
        && global::Meteroid.Equality.Equal(Entitlement, other.Entitlement)
        && global::Meteroid.Equality.Equal(Owner, other.Owner)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Effect));
        hash.Add(global::Meteroid.Equality.Hash(Entitlement));
        hash.Add(global::Meteroid.Equality.Hash(Owner));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
