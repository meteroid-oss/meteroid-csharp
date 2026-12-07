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
/// A trial of its own terms: <c>days</c> or an <c>end_date</c> (exclusive), one of them. It bills nothing;
/// what it does at its end and without a payment method is the chosen offer's unless given.
/// </summary>
public sealed partial record CustomTrial
{
    /// <summary>
    /// What its end does; the chosen offer's trial's when left out, else <c>convert</c>.
    /// </summary>
    [JsonPropertyName("at_end")]
    public TrialAtEndInput? AtEnd { get; init; }

    /// <summary>
    /// 1 to 3,650.
    /// </summary>
    [JsonPropertyName("days")]
    public int? Days { get; init; }

    /// <summary>
    /// After the billing start, 3,650 days at most.
    /// </summary>
    [JsonPropertyName("end_date")]
    public DateOnly? EndDate { get; init; }

    /// <summary>
    /// The plan whose entitlements it gives, by code or id; the chosen offer's trial's when left
    /// out.
    /// </summary>
    [JsonPropertyName("entitlements_from")]
    public string? EntitlementsFrom { get; init; }

    /// <summary>
    /// What a converting end does without a payment method; the chosen offer's trial's when left
    /// out, else <c>await_payment</c>.
    /// </summary>
    [JsonPropertyName("missing_payment_method")]
    public TrialMissingPaymentMethodInput? MissingPaymentMethod { get; init; }

    /// <summary>
    /// <c>custom</c>: names this variant of <c>SubscriptionTrialInput</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "custom";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CustomTrial? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AtEnd, other.AtEnd)
        && global::Meteroid.Equality.Equal(Days, other.Days)
        && global::Meteroid.Equality.Equal(EndDate, other.EndDate)
        && global::Meteroid.Equality.Equal(EntitlementsFrom, other.EntitlementsFrom)
        && global::Meteroid.Equality.Equal(MissingPaymentMethod, other.MissingPaymentMethod)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AtEnd));
        hash.Add(global::Meteroid.Equality.Hash(Days));
        hash.Add(global::Meteroid.Equality.Hash(EndDate));
        hash.Add(global::Meteroid.Equality.Hash(EntitlementsFrom));
        hash.Add(global::Meteroid.Equality.Hash(MissingPaymentMethod));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
