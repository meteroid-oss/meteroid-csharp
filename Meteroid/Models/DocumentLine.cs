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
/// A line of a document, as it was billed.
/// </summary>
public sealed partial record DocumentLine
{
    /// <summary>
    /// In minor units, before discounts and tax.
    /// </summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>
    /// How the charge it bills recurs; absent on a line written by hand.
    /// </summary>
    [JsonPropertyName("billing")]
    public LineBilling? Billing { get; init; }

    /// <summary>
    /// The credit unit its usage is priced in, and what the customer's credits covered.
    /// </summary>
    [JsonPropertyName("credits")]
    public LineCredits? Credits { get; init; }

    /// <summary>
    /// Printed under its name; absent when blank.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The values of the dimensions a usage line is grouped by.
    /// </summary>
    [JsonPropertyName("dimensions")]
    public IReadOnlyDictionary<string, string>? Dimensions { get; init; }

    /// <summary>
    /// The day after the last it bills: the period is <c>[start_date, end_date)</c>.
    /// </summary>
    [JsonPropertyName("end_date")]
    public required DateOnly EndDate { get; init; }

    /// <summary>
    /// Its id within its document: a credit note names the invoice lines it credits by it, and a
    /// draft's edit the lines it keeps. A preview's lines have ids of their own, never issued.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// What the line bills.
    /// </summary>
    [JsonPropertyName("kind")]
    public required LineKind Kind { get; init; }

    /// <summary>
    /// What one unit costs for a whole period, in the currency's major unit: <c>unit_price</c> on a
    /// line billed whole; absent on a prorated line whose units are not all priced alike.
    /// </summary>
    [JsonPropertyName("list_unit_price")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? ListUnitPrice { get; init; }

    /// <summary>
    /// As printed: the charge's name, or the name a line written by hand was given.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// The product billed; absent on a line written by hand.
    /// </summary>
    [JsonPropertyName("product")]
    public ProductRef? Product { get; init; }

    /// <summary>
    /// Billed for part of its period only (a change mid-period, a first period started late).
    /// </summary>
    [JsonPropertyName("prorated")]
    public required bool Prorated { get; init; }

    /// <summary>
    /// Absent on a line its <c>sub_lines</c> add up (tiers, packages, dimension rates).
    /// </summary>
    [JsonPropertyName("quantity")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Quantity { get; init; }

    /// <summary>
    /// The first day the line bills.
    /// </summary>
    [JsonPropertyName("start_date")]
    public required DateOnly StartDate { get; init; }

    /// <summary>
    /// Tiers, packages or dimension rates the line adds up.
    /// </summary>
    [JsonPropertyName("sub_lines")]
    public IReadOnlyList<SubLine>? SubLines { get; init; }

    /// <summary>
    /// The tax on <c>taxable_amount</c>, in minor units.
    /// </summary>
    [JsonPropertyName("tax")]
    public required long Tax { get; init; }

    /// <summary>
    /// A percentage as a decimal string: <c>"20"</c> is 20%.
    /// </summary>
    [JsonPropertyName("tax_rate")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal TaxRate { get; init; }

    /// <summary>
    /// What is taxed of <c>amount</c>, discounts and promotional credit taken off.
    /// </summary>
    [JsonPropertyName("taxable_amount")]
    public required long TaxableAmount { get; init; }

    /// <summary>
    /// <c>taxable_amount + tax</c>.
    /// </summary>
    [JsonPropertyName("total")]
    public required long Total { get; init; }

    /// <summary>
    /// What each unit bills, in the currency's major unit: on a prorated line, <c>amount</c> over
    /// <c>quantity</c>. Absent as <c>quantity</c> is.
    /// </summary>
    [JsonPropertyName("unit_price")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? UnitPrice { get; init; }

    /// <summary>
    /// <c>unit_price</c> is a rate of <c>quantity</c>, an amount of money: <c>0.029</c> bills 2.9% of it.
    /// Present on such a line only.
    /// </summary>
    [JsonPropertyName("unit_price_is_rate")]
    public bool? UnitPriceIsRate { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(DocumentLine? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Amount, other.Amount)
        && global::Meteroid.Equality.Equal(Billing, other.Billing)
        && global::Meteroid.Equality.Equal(Credits, other.Credits)
        && global::Meteroid.Equality.Equal(Description, other.Description)
        && global::Meteroid.Equality.Equal(Dimensions, other.Dimensions)
        && global::Meteroid.Equality.Equal(EndDate, other.EndDate)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Kind, other.Kind)
        && global::Meteroid.Equality.Equal(ListUnitPrice, other.ListUnitPrice)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Product, other.Product)
        && global::Meteroid.Equality.Equal(Prorated, other.Prorated)
        && global::Meteroid.Equality.Equal(Quantity, other.Quantity)
        && global::Meteroid.Equality.Equal(StartDate, other.StartDate)
        && global::Meteroid.Equality.Equal(SubLines, other.SubLines)
        && global::Meteroid.Equality.Equal(Tax, other.Tax)
        && global::Meteroid.Equality.Equal(TaxRate, other.TaxRate)
        && global::Meteroid.Equality.Equal(TaxableAmount, other.TaxableAmount)
        && global::Meteroid.Equality.Equal(Total, other.Total)
        && global::Meteroid.Equality.Equal(UnitPrice, other.UnitPrice)
        && global::Meteroid.Equality.Equal(UnitPriceIsRate, other.UnitPriceIsRate)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Amount));
        hash.Add(global::Meteroid.Equality.Hash(Billing));
        hash.Add(global::Meteroid.Equality.Hash(Credits));
        hash.Add(global::Meteroid.Equality.Hash(Description));
        hash.Add(global::Meteroid.Equality.Hash(Dimensions));
        hash.Add(global::Meteroid.Equality.Hash(EndDate));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Kind));
        hash.Add(global::Meteroid.Equality.Hash(ListUnitPrice));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Product));
        hash.Add(global::Meteroid.Equality.Hash(Prorated));
        hash.Add(global::Meteroid.Equality.Hash(Quantity));
        hash.Add(global::Meteroid.Equality.Hash(StartDate));
        hash.Add(global::Meteroid.Equality.Hash(SubLines));
        hash.Add(global::Meteroid.Equality.Hash(Tax));
        hash.Add(global::Meteroid.Equality.Hash(TaxRate));
        hash.Add(global::Meteroid.Equality.Hash(TaxableAmount));
        hash.Add(global::Meteroid.Equality.Hash(Total));
        hash.Add(global::Meteroid.Equality.Hash(UnitPrice));
        hash.Add(global::Meteroid.Equality.Hash(UnitPriceIsRate));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
