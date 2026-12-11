// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>PhaseCreditInput</c> object.</summary>
public sealed partial record PhaseCreditInput
{
    /// <summary>
    /// Positive, in the major unit of <c>currency</c>, as a decimal string.
    /// </summary>
    [JsonPropertyName("amount_decimal")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal AmountDecimal { get; init; }

    /// <summary>
    /// The amount in other currencies, by ISO 4217 code: a subscription in a currency with no amount is not given it.
    /// </summary>
    [JsonPropertyName("amounts_decimal")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public IReadOnlyDictionary<string, decimal>? AmountsDecimal { get; init; }

    /// <summary>
    /// ISO 4217.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// How long it is spendable; the whole phase when left out.
    /// </summary>
    [JsonPropertyName("months")]
    public int? Months { get; init; }

    /// <summary>
    /// <c>customer</c> when left out.
    /// </summary>
    [JsonPropertyName("scope")]
    public CreditScope? Scope { get; init; }

    /// <summary>
    /// <c>credit</c>: names this variant of <c>PhasePromotionInput</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "credit";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PhaseCreditInput? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AmountDecimal, other.AmountDecimal)
        && global::Meteroid.Equality.Equal(AmountsDecimal, other.AmountsDecimal)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(Months, other.Months)
        && global::Meteroid.Equality.Equal(Scope, other.Scope)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AmountDecimal));
        hash.Add(global::Meteroid.Equality.Hash(AmountsDecimal));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(Months));
        hash.Add(global::Meteroid.Equality.Hash(Scope));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
