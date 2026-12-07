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
/// A charge a phase prices, adds or removes: one of the subscription's (<c>charge</c>), one of the
/// plan's (<c>plan_charge</c>), or one it adds (<c>added</c>, or <c>new_product</c> for a product it makes). A
/// charge named is priced by one amount (<c>price</c>), an amount in each option and currency the plan
/// sells it in (<c>prices</c>, a plan's phases, as its charges list them), a price of any model
/// (<c>model</c>) or a catalog price of its product (<c>price_id</c>), or <c>removed</c>.
/// </summary>
public sealed partial record PhaseCharge
{
    /// <summary>
    /// A charge the phase adds, with one price in the subscription's currency, or none and a
    /// catalog price of its product (<c>price_id</c>): the next phase restating it continues it, one
    /// leaving it out ends it.
    /// </summary>
    [JsonPropertyName("added")]
    public Charge? Added { get; init; }

    /// <summary>
    /// The subscription's charge, in a subscription's timeline: the <c>id</c> its charge reads on
    /// <c>GET /subscriptions/{id_or_external_id}</c> (<c>sub_price_…</c>).
    /// </summary>
    [JsonPropertyName("charge")]
    public string? Charge { get; init; }

    /// <summary>
    /// A price of any model, in the subscription's currency and major units, on the charge's
    /// cadence: the charge keeps how it bills its product. Read when v2 can express it.
    /// </summary>
    [JsonPropertyName("model")]
    public PriceModel? Model { get; init; }

    /// <summary>
    /// Read only.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// A charge the phase adds for a product it makes, as <c>added</c>; read so until the phase is
    /// set, then as <c>added</c>.
    /// </summary>
    [JsonPropertyName("new_product")]
    public PhaseNewProduct? NewProduct { get; init; }

    /// <summary>
    /// The plan's charge, by its id or its product's code: of the plan this phase or an earlier
    /// one switches to, else of the plan bought. In a subscription's timeline, a charge of the
    /// plan it is on is named by id only: the <c>plan_charge</c> its charge reads on
    /// <c>GET /subscriptions/{id_or_external_id}</c> (<c>price_…</c>).
    /// </summary>
    [JsonPropertyName("plan_charge")]
    public string? PlanCharge { get; init; }

    /// <summary>
    /// One amount, in the subscription's currency: a rate, a seat's or a unit's price, or a
    /// capacity's base rate.
    /// </summary>
    [JsonPropertyName("price")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Price { get; init; }

    /// <summary>
    /// A catalog price of the charge's product, in the subscription's currency.
    /// </summary>
    [JsonPropertyName("price_id")]
    public string? PriceId { get; init; }

    /// <summary>
    /// A plan's phase: the plan charge's price in each option and currency the plan sells it in,
    /// as its <c>charges</c> list them (any model; <c>option</c> <c>*</c> for every option), every one of them;
    /// a subscription takes its own option's and currency's. Needed for a charge sold at several
    /// prices, where one <c>price</c> or <c>model</c> would name none.
    /// </summary>
    [JsonPropertyName("prices")]
    public IReadOnlyList<ChargePrice>? Prices { get; init; }

    /// <summary>
    /// Billed nothing over the phase; the next phase not removing it bills it again.
    /// </summary>
    [JsonPropertyName("removed")]
    public bool? Removed { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PhaseCharge? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Added, other.Added)
        && global::Meteroid.Equality.Equal(Charge, other.Charge)
        && global::Meteroid.Equality.Equal(Model, other.Model)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(NewProduct, other.NewProduct)
        && global::Meteroid.Equality.Equal(PlanCharge, other.PlanCharge)
        && global::Meteroid.Equality.Equal(Price, other.Price)
        && global::Meteroid.Equality.Equal(PriceId, other.PriceId)
        && global::Meteroid.Equality.Equal(Prices, other.Prices)
        && global::Meteroid.Equality.Equal(Removed, other.Removed)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Added));
        hash.Add(global::Meteroid.Equality.Hash(Charge));
        hash.Add(global::Meteroid.Equality.Hash(Model));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(NewProduct));
        hash.Add(global::Meteroid.Equality.Hash(PlanCharge));
        hash.Add(global::Meteroid.Equality.Hash(Price));
        hash.Add(global::Meteroid.Equality.Hash(PriceId));
        hash.Add(global::Meteroid.Equality.Hash(Prices));
        hash.Add(global::Meteroid.Equality.Hash(Removed));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
