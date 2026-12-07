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
/// A signed license for an air-gapped installation, and the license it was signed from.
/// </summary>
public sealed partial record OfflineLicense
{
    /// <summary>
    /// The license it was signed from.
    /// </summary>
    [JsonPropertyName("license")]
    public required License License { get; init; }

    /// <summary>
    /// The signed license (a JWT) to install.
    /// </summary>
    [JsonPropertyName("offline_license")]
    public required string OfflineLicenseValue { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(OfflineLicense? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(License, other.License)
        && global::Meteroid.Equality.Equal(OfflineLicenseValue, other.OfflineLicenseValue)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(License));
        hash.Add(global::Meteroid.Equality.Hash(OfflineLicenseValue));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
