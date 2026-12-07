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
/// One of a subscription's prices, before and after the change.
/// </summary>
public sealed partial record PriceChangeLine
{
    /// <summary>The <c>change</c> property.</summary>
    [JsonPropertyName("change")]
    public required PriceLineChange Change { get; init; }

    /// <summary>
    /// The one amount it is priced by, in the currency's major unit; absent for tiers or
    /// packages, and for a price added.
    /// </summary>
    [JsonPropertyName("current")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Current { get; init; }

    /// <summary>The <c>name</c> property.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// The same after the change; absent for a price removed.
    /// </summary>
    [JsonPropertyName("new")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? New { get; init; }

    /// <summary>
    /// Billed by usage: its rate changes, the period's amounts do not show it.
    /// </summary>
    [JsonPropertyName("usage")]
    public required bool Usage { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PriceChangeLine? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Change, other.Change)
        && global::Meteroid.Equality.Equal(Current, other.Current)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(New, other.New)
        && global::Meteroid.Equality.Equal(Usage, other.Usage)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Change));
        hash.Add(global::Meteroid.Equality.Hash(Current));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(New));
        hash.Add(global::Meteroid.Equality.Hash(Usage));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
