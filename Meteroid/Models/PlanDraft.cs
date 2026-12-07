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
/// The full desired state of a draft.
/// </summary>
public sealed partial record PlanDraft
{
    /// <summary>
    /// The add-ons a subscription to the version may hold, 100 at most.
    /// </summary>
    [JsonPropertyName("add_ons")]
    public IReadOnlyList<VersionAddOn>? AddOns { get; init; }

    /// <summary>
    /// 1 or more; none: until cancelled.
    /// </summary>
    [JsonPropertyName("billing_cycles")]
    public int? BillingCycles { get; init; }

    /// <summary>
    /// What the version bills, 100 charges at most. Each price names an option by alias, or
    /// <c>*</c> for every one.
    /// </summary>
    [JsonPropertyName("charges")]
    public IReadOnlyList<Charge>? Charges { get; init; }

    /// <summary>
    /// Read-only: taken and ignored, so a version read is written back as is.
    /// </summary>
    [JsonPropertyName("credit_rules")]
    public IReadOnlyList<CreditRule>? CreditRules { get; init; }

    /// <summary>
    /// The default currency; the first price's when left out.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>
    /// The version's rows (<c>set</c>); left out, those of the version replaced are carried over,
    /// sent (even <c>[]</c>) they replace them.
    /// </summary>
    [JsonPropertyName("entitlements")]
    public IReadOnlyList<EntitlementInput>? Entitlements { get; init; }

    /// <summary>
    /// A floor on what a subscription is billed each period, in the version's currency.
    /// </summary>
    [JsonPropertyName("minimum")]
    public Minimum? Minimum { get; init; }

    /// <summary>
    /// Days an invoice is due after it is issued, 0 to 365; 0 when left out.
    /// </summary>
    [JsonPropertyName("net_terms")]
    public int? NetTerms { get; init; }

    /// <summary>
    /// The version's own, read-only: taken and ignored, so a version read is written back as is.
    /// </summary>
    [JsonPropertyName("number")]
    public int? Number { get; init; }

    /// <summary>
    /// One "Standard" option when left out; 20 at most.
    /// </summary>
    [JsonPropertyName("options")]
    public IReadOnlyList<OptionInput>? Options { get; init; }

    /// <summary>
    /// Taken and ignored, so a version read is written back as is: written with
    /// <c>PUT …/draft/phases</c>, and kept from the version the draft replaces.
    /// </summary>
    [JsonPropertyName("phases")]
    public IReadOnlyList<PlanPhase>? Phases { get; init; }

    /// <summary>
    /// The version's own, read-only: taken and ignored, so a version read is written back as is.
    /// </summary>
    [JsonPropertyName("status")]
    public VersionStatus? Status { get; init; }

    /// <summary>
    /// Its prices include tax; <c>false</c> when left out.
    /// </summary>
    [JsonPropertyName("tax_inclusive")]
    public bool? TaxInclusive { get; init; }

    /// <summary>
    /// Taken and ignored, so a version read is written back as is: written with
    /// <c>PUT …/draft/term</c>, and kept from the version the draft replaces.
    /// </summary>
    [JsonPropertyName("term")]
    public QuoteTerm? Term { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PlanDraft? other) =>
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
