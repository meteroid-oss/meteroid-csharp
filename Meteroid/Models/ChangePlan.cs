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
/// A move to another plan, option or version.
/// </summary>
public sealed partial record ChangePlan
{
    /// <summary>
    /// Sold at a checkout: when the change is an immediate upgrade and the customer can pay
    /// online, it is not made yet; the answer is <c>checkout_required</c> with the <c>checkout</c> to send
    /// the customer to, and the change is made once it is paid. Otherwise the change is made as
    /// without it. Not with <c>prices</c>: a checkout sells the plan's own prices.
    /// </summary>
    [JsonPropertyName("checkout")]
    public ChangeCheckoutInput? Checkout { get; init; }

    /// <summary>
    /// Levels on the new plan, by product code; the level held when the new plan sells it.
    /// </summary>
    [JsonPropertyName("levels")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public IReadOnlyDictionary<string, decimal>? Levels { get; init; }

    /// <summary>
    /// The option's alias. Left out: the subscription's own alias when the new version sells it in
    /// the subscription's currency, else the option billing on the same period, else the first
    /// sold there. A subscription never changes currency: a version not sold in it is refused.
    /// </summary>
    [JsonPropertyName("option")]
    public string? Option { get; init; }

    /// <summary>
    /// The plan moved to, by code or id.
    /// </summary>
    [JsonPropertyName("plan")]
    public required string Plan { get; init; }

    /// <summary>
    /// Prices on the new plan, by product code: a charge priced by one amount (a rate, a seat,
    /// a capacity) at its own price, a decimal in the subscription's currency, over the list
    /// price.
    /// </summary>
    [JsonPropertyName("prices")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public IReadOnlyDictionary<string, decimal>? Prices { get; init; }

    /// <summary>
    /// Seat counts on the new plan, by managed quantity code; the counts held when left out.
    /// </summary>
    [JsonPropertyName("quantities")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public IReadOnlyDictionary<string, decimal>? Quantities { get; init; }

    /// <summary>
    /// A published version's number; the active one when left out.
    /// </summary>
    [JsonPropertyName("version")]
    public int? Version { get; init; }

    /// <summary>
    /// Required: <c>immediate</c> or <c>period_end</c>; a downgrade at the period's end only. Left out on a
    /// subscription billing nothing (a free plan, no period to wait for): <c>immediate</c>.
    /// </summary>
    [JsonPropertyName("when")]
    public When? When { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(ChangePlan? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Checkout, other.Checkout)
        && global::Meteroid.Equality.Equal(Levels, other.Levels)
        && global::Meteroid.Equality.Equal(Option, other.Option)
        && global::Meteroid.Equality.Equal(Plan, other.Plan)
        && global::Meteroid.Equality.Equal(Prices, other.Prices)
        && global::Meteroid.Equality.Equal(Quantities, other.Quantities)
        && global::Meteroid.Equality.Equal(Version, other.Version)
        && global::Meteroid.Equality.Equal(When, other.When)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Checkout));
        hash.Add(global::Meteroid.Equality.Hash(Levels));
        hash.Add(global::Meteroid.Equality.Hash(Option));
        hash.Add(global::Meteroid.Equality.Hash(Plan));
        hash.Add(global::Meteroid.Equality.Hash(Prices));
        hash.Add(global::Meteroid.Equality.Hash(Quantities));
        hash.Add(global::Meteroid.Equality.Hash(Version));
        hash.Add(global::Meteroid.Equality.Hash(When));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
