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
/// An event's cost at the price in force, unrounded: a decimal string in the currency's (or the
/// credit unit's) major unit.
/// </summary>
public sealed partial record EventCost
{
    /// <summary>
    /// In the major unit of <c>currency</c> or <c>credit_unit</c>.
    /// </summary>
    [JsonPropertyName("amount_decimal")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal AmountDecimal { get; init; }

    /// <summary>
    /// The credit unit, for usage priced in credit.
    /// </summary>
    [JsonPropertyName("credit_unit")]
    public CreditUnitRef? CreditUnit { get; init; }

    /// <summary>
    /// ISO 4217, for a cost in money; absent beside <c>credit_unit</c>.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(EventCost? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AmountDecimal, other.AmountDecimal)
        && global::Meteroid.Equality.Equal(CreditUnit, other.CreditUnit)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AmountDecimal));
        hash.Add(global::Meteroid.Equality.Hash(CreditUnit));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
