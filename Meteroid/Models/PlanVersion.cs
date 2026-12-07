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
/// A version of a plan: its options, charges, terms and rows. A published version never
/// changes; a change is written in the draft and published as the next version.
/// </summary>
public sealed partial record PlanVersion
{
    /// <summary>
    /// The add-ons a subscription to the version may hold.
    /// </summary>
    [JsonPropertyName("add_ons")]
    public required IReadOnlyList<VersionAddOn> AddOns { get; init; }

    /// <summary>
    /// How many periods a subscription runs; none: until cancelled.
    /// </summary>
    [JsonPropertyName("billing_cycles")]
    public int? BillingCycles { get; init; }

    /// <summary>
    /// What the version bills, in the order written, each charge in its canonical composition.
    /// </summary>
    [JsonPropertyName("charges")]
    public required IReadOnlyList<Charge> Charges { get; init; }

    /// <summary>
    /// What usage priced in each credit unit its prices refer to does once the customer's credit
    /// in it runs out. Read only.
    /// </summary>
    [JsonPropertyName("credit_rules")]
    public IReadOnlyList<CreditRule>? CreditRules { get; init; }

    /// <summary>
    /// The version's default currency: its minimum's, and what it is shown in first. Unused
    /// for a plan that bills nothing (free, or nothing priced): it is sold in every currency.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// The version's rows, canonical.
    /// </summary>
    [JsonPropertyName("entitlements")]
    public required IReadOnlyList<Entitlement> Entitlements { get; init; }

    /// <summary>
    /// A floor on what a subscription is billed each period; none: no floor.
    /// </summary>
    [JsonPropertyName("minimum")]
    public Minimum? Minimum { get; init; }

    /// <summary>
    /// Days an invoice is due after it is issued.
    /// </summary>
    [JsonPropertyName("net_terms")]
    public required int NetTerms { get; init; }

    /// <summary>
    /// 1 for the first version, counting up.
    /// </summary>
    [JsonPropertyName("number")]
    public required int Number { get; init; }

    /// <summary>
    /// By position; the first is the default.
    /// </summary>
    [JsonPropertyName("options")]
    public required IReadOnlyList<PlanOption> Options { get; init; }

    /// <summary>
    /// Its phase template: the price schedule a subscription to it follows from its billing
    /// start, unless its creation states its own phases. Absent when none. Written with
    /// <c>PUT /plans/{id_or_code}/draft/phases</c>.
    /// </summary>
    [JsonPropertyName("phases")]
    public IReadOnlyList<PlanPhase>? Phases { get; init; }

    /// <summary>
    /// Draft, active or superseded.
    /// </summary>
    [JsonPropertyName("status")]
    public required VersionStatus Status { get; init; }

    /// <summary>
    /// Its prices include tax.
    /// </summary>
    [JsonPropertyName("tax_inclusive")]
    public required bool TaxInclusive { get; init; }

    /// <summary>
    /// The contract term a subscription to it signs, unless its creation states its own. Absent
    /// when none. Written with <c>PUT /plans/{id_or_code}/draft/term</c>.
    /// </summary>
    [JsonPropertyName("term")]
    public QuoteTerm? Term { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PlanVersion? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddOns, other.AddOns)
        && global::Meteroid.Equality.Equal(BillingCycles, other.BillingCycles)
        && global::Meteroid.Equality.Equal(Charges, other.Charges)
        && global::Meteroid.Equality.Equal(CreditRules, other.CreditRules)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(Entitlements, other.Entitlements)
        && global::Meteroid.Equality.Equal(Minimum, other.Minimum)
        && global::Meteroid.Equality.Equal(NetTerms, other.NetTerms)
        && global::Meteroid.Equality.Equal(Number, other.Number)
        && global::Meteroid.Equality.Equal(Options, other.Options)
        && global::Meteroid.Equality.Equal(Phases, other.Phases)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(TaxInclusive, other.TaxInclusive)
        && global::Meteroid.Equality.Equal(Term, other.Term)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddOns));
        hash.Add(global::Meteroid.Equality.Hash(BillingCycles));
        hash.Add(global::Meteroid.Equality.Hash(Charges));
        hash.Add(global::Meteroid.Equality.Hash(CreditRules));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(Entitlements));
        hash.Add(global::Meteroid.Equality.Hash(Minimum));
        hash.Add(global::Meteroid.Equality.Hash(NetTerms));
        hash.Add(global::Meteroid.Equality.Hash(Number));
        hash.Add(global::Meteroid.Equality.Hash(Options));
        hash.Add(global::Meteroid.Equality.Hash(Phases));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(TaxInclusive));
        hash.Add(global::Meteroid.Equality.Hash(Term));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
