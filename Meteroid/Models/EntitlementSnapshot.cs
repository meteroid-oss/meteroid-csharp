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
/// Every feature with its levels. <c>etag</c> is also the <c>ETag</c> header: sent back as
/// <c>If-None-Match</c>, it answers <c>304</c> while the values are the same (usage is not part of it).
/// </summary>
public sealed partial record EntitlementSnapshot
{
    /// <summary>
    /// Attributes the request asserted that the stored resource holds other values of: the
    /// stored ones were used.
    /// </summary>
    [JsonPropertyName("attributes_ignored")]
    public required IReadOnlyList<string> AttributesIgnored { get; init; }

    /// <summary>The <c>entitlements</c> property.</summary>
    [JsonPropertyName("entitlements")]
    public required IReadOnlyList<CustomerEntitlement> Entitlements { get; init; }

    /// <summary>The <c>etag</c> property.</summary>
    [JsonPropertyName("etag")]
    public required string Etag { get; init; }

    /// <summary>The <c>resource</c> property.</summary>
    [JsonPropertyName("resource")]
    public SnapshotResource? Resource { get; init; }

    /// <summary>
    /// <c>usage_unavailable</c>: a level's usage could not be read, its <c>used</c> is absent.
    /// </summary>
    [JsonPropertyName("warnings")]
    public required IReadOnlyList<string> Warnings { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(EntitlementSnapshot? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AttributesIgnored, other.AttributesIgnored)
        && global::Meteroid.Equality.Equal(Entitlements, other.Entitlements)
        && global::Meteroid.Equality.Equal(Etag, other.Etag)
        && global::Meteroid.Equality.Equal(Resource, other.Resource)
        && global::Meteroid.Equality.Equal(Warnings, other.Warnings)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AttributesIgnored));
        hash.Add(global::Meteroid.Equality.Hash(Entitlements));
        hash.Add(global::Meteroid.Equality.Hash(Etag));
        hash.Add(global::Meteroid.Equality.Hash(Resource));
        hash.Add(global::Meteroid.Equality.Hash(Warnings));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
