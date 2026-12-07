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
/// Where the last 7 days of the metric's usage would go, summed over up to 20 customers with
/// subscriptions for a resource (<c>sampled</c> when there are more): what each side's subscriptions
/// bill, each reading the metric's aggregation over its own events.
/// </summary>
public sealed partial record AttributionPreview
{
    /// <summary>
    /// The three quantities add up to the usage (a sum or count metric) and split it in shares.
    /// False for latest, max, min, mean and distinct count: each is what its subscriptions bill,
    /// and they don't add up to the usage.
    /// </summary>
    [JsonPropertyName("additive")]
    public required bool Additive { get; init; }

    /// <summary>
    /// Billed by the customer's own subscriptions.
    /// </summary>
    [JsonPropertyName("customer_subscriptions")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal CustomerSubscriptions { get; init; }

    /// <summary>
    /// The draft invoices the change recomputes.
    /// </summary>
    [JsonPropertyName("draft_invoices")]
    public required int DraftInvoices { get; init; }

    /// <summary>The <c>from</c> property.</summary>
    [JsonPropertyName("from")]
    public required DateTimeOffset From { get; init; }

    /// <summary>
    /// Billed by no subscription.
    /// </summary>
    [JsonPropertyName("not_billed")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal NotBilled { get; init; }

    /// <summary>
    /// Billed by subscriptions for a resource.
    /// </summary>
    [JsonPropertyName("resource_subscriptions")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal ResourceSubscriptions { get; init; }

    /// <summary>The <c>sampled</c> property.</summary>
    [JsonPropertyName("sampled")]
    public required bool Sampled { get; init; }

    /// <summary>The <c>sampled_customers</c> property.</summary>
    [JsonPropertyName("sampled_customers")]
    public required int SampledCustomers { get; init; }

    /// <summary>The <c>until</c> property.</summary>
    [JsonPropertyName("until")]
    public required DateTimeOffset Until { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(AttributionPreview? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Additive, other.Additive)
        && global::Meteroid.Equality.Equal(CustomerSubscriptions, other.CustomerSubscriptions)
        && global::Meteroid.Equality.Equal(DraftInvoices, other.DraftInvoices)
        && global::Meteroid.Equality.Equal(From, other.From)
        && global::Meteroid.Equality.Equal(NotBilled, other.NotBilled)
        && global::Meteroid.Equality.Equal(ResourceSubscriptions, other.ResourceSubscriptions)
        && global::Meteroid.Equality.Equal(Sampled, other.Sampled)
        && global::Meteroid.Equality.Equal(SampledCustomers, other.SampledCustomers)
        && global::Meteroid.Equality.Equal(Until, other.Until)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Additive));
        hash.Add(global::Meteroid.Equality.Hash(CustomerSubscriptions));
        hash.Add(global::Meteroid.Equality.Hash(DraftInvoices));
        hash.Add(global::Meteroid.Equality.Hash(From));
        hash.Add(global::Meteroid.Equality.Hash(NotBilled));
        hash.Add(global::Meteroid.Equality.Hash(ResourceSubscriptions));
        hash.Add(global::Meteroid.Equality.Hash(Sampled));
        hash.Add(global::Meteroid.Equality.Hash(SampledCustomers));
        hash.Add(global::Meteroid.Equality.Hash(Until));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
