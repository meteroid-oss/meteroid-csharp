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
/// Units sold by packages, a started one billed whole.
/// </summary>
public sealed partial record PackageModel
{
    /// <summary>
    /// Per package, a decimal string in the currency's major unit.
    /// </summary>
    [JsonPropertyName("package_price")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal PackagePrice { get; init; }

    /// <summary>
    /// Units a package holds, 1 or more.
    /// </summary>
    [JsonPropertyName("package_size")]
    public required long PackageSize { get; init; }

    /// <summary>
    /// <c>package</c>: names this variant of <c>PriceModel</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "package";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PackageModel? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(PackagePrice, other.PackagePrice)
        && global::Meteroid.Equality.Equal(PackageSize, other.PackageSize)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(PackagePrice));
        hash.Add(global::Meteroid.Equality.Hash(PackageSize));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
