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
/// A merge patch: a field left out is unchanged, <c>null</c> clears it. In <c>prices</c>, a currency set
/// replaces its price (the previous one is kept for what pinned it) and <c>null</c> stops selling the
/// unit in that currency; currencies left out keep theirs.
/// </summary>
public sealed partial record UpdateCreditUnit
{
    /// <summary>The <c>name</c> property.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> Name { get; init; }

    /// <summary>The <c>plural_name</c> property.</summary>
    [JsonPropertyName("plural_name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> PluralName { get; init; }

    /// <summary>
    /// The prices to set, by currency; <c>null</c> archives a currency's price.
    /// </summary>
    [JsonPropertyName("prices")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetDecimalConverter<IReadOnlyDictionary<string, decimal?>?>))]
    public MaybeUnset<IReadOnlyDictionary<string, decimal?>?> Prices { get; init; }

    /// <summary>
    /// The product its sales are booked under, by code or id; <c>null</c>: the unit is no longer sold.
    /// </summary>
    [JsonPropertyName("product")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> Product { get; init; }

    /// <summary>The <c>symbol</c> property.</summary>
    [JsonPropertyName("symbol")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> Symbol { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UpdateCreditUnit? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(PluralName, other.PluralName)
        && global::Meteroid.Equality.Equal(Prices, other.Prices)
        && global::Meteroid.Equality.Equal(Product, other.Product)
        && global::Meteroid.Equality.Equal(Symbol, other.Symbol)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(PluralName));
        hash.Add(global::Meteroid.Equality.Hash(Prices));
        hash.Add(global::Meteroid.Equality.Hash(Product));
        hash.Add(global::Meteroid.Equality.Hash(Symbol));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
