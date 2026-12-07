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
/// A postal address; every part may be left out.
/// </summary>
public sealed partial record Address
{
    /// <summary>
    /// The city or locality.
    /// </summary>
    [JsonPropertyName("city")]
    public string? City { get; init; }

    /// <summary>
    /// ISO 3166-1 alpha-2.
    /// </summary>
    [JsonPropertyName("country")]
    public string? Country { get; init; }

    /// <summary>
    /// The street and number.
    /// </summary>
    [JsonPropertyName("line1")]
    public string? Line1 { get; init; }

    /// <summary>
    /// The rest of the street address: a building, a suite, a floor.
    /// </summary>
    [JsonPropertyName("line2")]
    public string? Line2 { get; init; }

    /// <summary>
    /// The postal or ZIP code.
    /// </summary>
    [JsonPropertyName("postal_code")]
    public string? PostalCode { get; init; }

    /// <summary>
    /// State, province or region.
    /// </summary>
    [JsonPropertyName("state")]
    public string? State { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Address? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(City, other.City)
        && global::Meteroid.Equality.Equal(Country, other.Country)
        && global::Meteroid.Equality.Equal(Line1, other.Line1)
        && global::Meteroid.Equality.Equal(Line2, other.Line2)
        && global::Meteroid.Equality.Equal(PostalCode, other.PostalCode)
        && global::Meteroid.Equality.Equal(State, other.State)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(City));
        hash.Add(global::Meteroid.Equality.Hash(Country));
        hash.Add(global::Meteroid.Equality.Hash(Line1));
        hash.Add(global::Meteroid.Equality.Hash(Line2));
        hash.Add(global::Meteroid.Equality.Hash(PostalCode));
        hash.Add(global::Meteroid.Equality.Hash(State));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
