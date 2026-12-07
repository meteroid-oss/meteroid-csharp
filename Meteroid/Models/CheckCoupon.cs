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
/// What a code is checked for. With <c>subscription</c>, its redemption on that running subscription;
/// else with <c>plan</c>, a new subscription's; else the code alone, and the customer's when named.
/// </summary>
public sealed partial record CheckCoupon
{
    /// <summary>
    /// The add-ons bought with it, by code or id.
    /// </summary>
    [JsonPropertyName("add_ons")]
    public IReadOnlyList<string>? AddOns { get; init; }

    /// <summary>
    /// ISO 4217; with <c>plan</c>, the currency the subscription would be sold in when left out.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>
    /// The customer redeeming it, by id or external id: its eligibility and its past
    /// redemptions are checked.
    /// </summary>
    [JsonPropertyName("customer")]
    public string? Customer { get; init; }

    /// <summary>
    /// With <c>plan</c>: the option sold, by alias.
    /// </summary>
    [JsonPropertyName("option")]
    public string? Option { get; init; }

    /// <summary>
    /// The plan of a new subscription, by code or id.
    /// </summary>
    [JsonPropertyName("plan")]
    public string? Plan { get; init; }

    /// <summary>
    /// A running subscription it would be redeemed on, by id or external id; its customer,
    /// plan, currency and add-ons are the subscription's.
    /// </summary>
    [JsonPropertyName("subscription")]
    public string? Subscription { get; init; }

    /// <summary>
    /// With <c>plan</c>: a published version's number; the active one when left out.
    /// </summary>
    [JsonPropertyName("version")]
    public int? Version { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CheckCoupon? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddOns, other.AddOns)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(Option, other.Option)
        && global::Meteroid.Equality.Equal(Plan, other.Plan)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(Version, other.Version)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddOns));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(Option));
        hash.Add(global::Meteroid.Equality.Hash(Plan));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(Version));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
