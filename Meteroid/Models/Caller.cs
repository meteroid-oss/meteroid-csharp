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
/// Who the calling credentials are.
/// </summary>
public sealed partial record Caller
{
    /// <summary>The <c>instance</c> property.</summary>
    [JsonPropertyName("instance")]
    public required MeInstance Instance { get; init; }

    /// <summary>The <c>key</c> property.</summary>
    [JsonPropertyName("key")]
    public required MeKey Key { get; init; }

    /// <summary>The <c>organization</c> property.</summary>
    [JsonPropertyName("organization")]
    public required MeOrganization Organization { get; init; }

    /// <summary>The <c>tenant</c> property.</summary>
    [JsonPropertyName("tenant")]
    public required MeTenant Tenant { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Caller? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Instance, other.Instance)
        && global::Meteroid.Equality.Equal(Key, other.Key)
        && global::Meteroid.Equality.Equal(Organization, other.Organization)
        && global::Meteroid.Equality.Equal(Tenant, other.Tenant)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Instance));
        hash.Add(global::Meteroid.Equality.Hash(Key));
        hash.Add(global::Meteroid.Equality.Hash(Organization));
        hash.Add(global::Meteroid.Equality.Hash(Tenant));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
