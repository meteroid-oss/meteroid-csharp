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
/// Where goods are shipped: the billing address, or another.
/// </summary>
public sealed partial record ShippingAddress
{
    /// <summary>
    /// Where goods are shipped, when not to the billing address.
    /// </summary>
    [JsonPropertyName("address")]
    public Address? Address { get; init; }

    /// <summary>
    /// Goods are shipped to the billing address; <c>address</c> is then not read. <c>false</c> by default.
    /// </summary>
    [JsonPropertyName("same_as_billing")]
    public bool? SameAsBilling { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(ShippingAddress? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Address, other.Address)
        && global::Meteroid.Equality.Equal(SameAsBilling, other.SameAsBilling)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Address));
        hash.Add(global::Meteroid.Equality.Hash(SameAsBilling));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
