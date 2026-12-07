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
/// A price of a charge in an option, a currency and a cadence.
/// </summary>
public sealed partial record ChargePrice
{
    /// <summary>
    /// Monthly when left out.
    /// </summary>
    [JsonPropertyName("cadence")]
    public Cadence? Cadence { get; init; }

    /// <summary>
    /// The credit unit the price's amounts are in; none: money.
    /// </summary>
    [JsonPropertyName("credit_unit")]
    public PriceCreditUnit? CreditUnit { get; init; }

    /// <summary>
    /// ISO 4217, read upper-case. One price per option, currency and cadence; one cadence per
    /// option and currency.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// A credit pack's grant: what one pack bought gives.
    /// </summary>
    [JsonPropertyName("grant")]
    public CreditGrant? Grant { get; init; }

    /// <summary>
    /// How the price turns the charge's quantity into an amount.
    /// </summary>
    [JsonPropertyName("model")]
    public required PriceModel Model { get; init; }

    /// <summary>
    /// The option's alias, or <c>*</c> for every option of the version. An add-on's are <c>*</c>.
    /// </summary>
    [JsonPropertyName("option")]
    public string? Option { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(ChargePrice? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Cadence, other.Cadence)
        && global::Meteroid.Equality.Equal(CreditUnit, other.CreditUnit)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(Grant, other.Grant)
        && global::Meteroid.Equality.Equal(Model, other.Model)
        && global::Meteroid.Equality.Equal(Option, other.Option)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Cadence));
        hash.Add(global::Meteroid.Equality.Hash(CreditUnit));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(Grant));
        hash.Add(global::Meteroid.Equality.Hash(Model));
        hash.Add(global::Meteroid.Equality.Hash(Option));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
