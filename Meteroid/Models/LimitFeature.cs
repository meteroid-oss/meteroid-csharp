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
/// A limit on usage.
/// </summary>
public sealed partial record LimitFeature
{
    /// <summary>The <c>counted_by</c> property.</summary>
    [JsonPropertyName("counted_by")]
    public required LimitCountedBy CountedBy { get; init; }

    /// <summary>
    /// <c>credits</c> only: the credit unit whose balance is the limit, by code (id or code on input).
    /// </summary>
    [JsonPropertyName("credit_unit")]
    public string? CreditUnit { get; init; }

    /// <summary>
    /// <c>events</c> only: the metric counted, by code (id or code on input).
    /// </summary>
    [JsonPropertyName("metric")]
    public string? Metric { get; init; }

    /// <summary>
    /// A managed quantity, by code (id or code on input): the limit is then per unit a
    /// subscription holds ("5 projects per seat"), as an add-on's rows count per instance.
    /// </summary>
    [JsonPropertyName("per_unit_of")]
    public string? PerUnitOf { get; init; }

    /// <summary>
    /// Always read; on create, left out: <c>{resets: billing_cycle, at_limit: deny}</c> from events,
    /// <c>{resets: never, at_limit: deny_new}</c> by the app and from credits (<c>allow_and_bill</c> from
    /// credits outside the Enterprise edition). From credits, <c>at_limit</c> is <c>deny_new</c> (deny
    /// access at zero, Enterprise edition: <c>credit_deny_needs_enterprise</c> otherwise) or
    /// <c>allow_and_bill</c> (allow overage: usage priced in the unit is invoiced past zero); the
    /// features counted from one credit unit make the same choice (<c>credit_rule_disagreement</c>
    /// otherwise).
    /// </summary>
    [JsonPropertyName("policy")]
    public Policy? Policy { get; init; }

    /// <summary>
    /// <c>limit</c>: names this variant of <c>FeatureType</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "limit";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(LimitFeature? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(CountedBy, other.CountedBy)
        && global::Meteroid.Equality.Equal(CreditUnit, other.CreditUnit)
        && global::Meteroid.Equality.Equal(Metric, other.Metric)
        && global::Meteroid.Equality.Equal(PerUnitOf, other.PerUnitOf)
        && global::Meteroid.Equality.Equal(Policy, other.Policy)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(CountedBy));
        hash.Add(global::Meteroid.Equality.Hash(CreditUnit));
        hash.Add(global::Meteroid.Equality.Hash(Metric));
        hash.Add(global::Meteroid.Equality.Hash(PerUnitOf));
        hash.Add(global::Meteroid.Equality.Hash(Policy));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
