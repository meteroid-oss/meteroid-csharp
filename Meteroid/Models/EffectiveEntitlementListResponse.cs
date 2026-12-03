// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>EffectiveEntitlementListResponse</c> object.</summary>
public sealed partial record EffectiveEntitlementListResponse
{
    /// <summary>The <c>data</c> property.</summary>
    [JsonPropertyName("data")]
    public required IReadOnlyList<EffectiveEntitlement> Data { get; init; }

    /// <summary>
    /// New: <c>usage_unavailable</c> when metering could not answer for an entitlement's usage, whose
    /// <c>consumed</c> is then absent.
    /// </summary>
    [JsonPropertyName("warnings")]
    public required IReadOnlyList<string> Warnings { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(EffectiveEntitlementListResponse? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Data, other.Data)
        && global::Meteroid.Equality.Equal(Warnings, other.Warnings)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Data));
        hash.Add(global::Meteroid.Equality.Hash(Warnings));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
