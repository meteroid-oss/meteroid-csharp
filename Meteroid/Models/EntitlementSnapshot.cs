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
/// Every feature with its levels. <c>etag</c> is also the <c>ETag</c> header: send it back as
/// <c>If-None-Match</c> to get a 304 while nothing changed.
/// </summary>
public sealed partial record EntitlementSnapshot
{
    /// <summary>
    /// Asserted attributes the stored resource's own overrode.
    /// </summary>
    [JsonPropertyName("attributes_ignored")]
    public required IReadOnlyList<string> AttributesIgnored { get; init; }

    /// <summary>The <c>data</c> property.</summary>
    [JsonPropertyName("data")]
    public required IReadOnlyList<SnapshotEntitlement> Data { get; init; }

    /// <summary>The <c>etag</c> property.</summary>
    [JsonPropertyName("etag")]
    public required string Etag { get; init; }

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
        && global::Meteroid.Equality.Equal(Data, other.Data)
        && global::Meteroid.Equality.Equal(Etag, other.Etag)
        && global::Meteroid.Equality.Equal(Warnings, other.Warnings)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AttributesIgnored));
        hash.Add(global::Meteroid.Equality.Hash(Data));
        hash.Add(global::Meteroid.Equality.Hash(Etag));
        hash.Add(global::Meteroid.Equality.Hash(Warnings));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
