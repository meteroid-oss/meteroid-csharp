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
/// A subscription reached a notice checkpoint before it renews, its term ends or it cancels
/// (<c>subscription.renewal_upcoming</c>, R-157).
/// </summary>
public sealed partial record RenewalUpcomingEventData
{
    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>
    /// The checkpoint reached: how many days before the opt-out deadline, else the date.
    /// </summary>
    [JsonPropertyName("days_before")]
    public required int DaysBefore { get; init; }

    /// <summary>The <c>mode</c> property.</summary>
    [JsonPropertyName("mode")]
    public required RenewalMode Mode { get; init; }

    /// <summary>
    /// The subscription's monthly recurring revenue when the notice was made, tax excluded.
    /// </summary>
    [JsonPropertyName("mrr")]
    public required Money Mrr { get; init; }

    /// <summary>The <c>notified_at</c> property.</summary>
    [JsonPropertyName("notified_at")]
    public required DateTimeOffset NotifiedAt { get; init; }

    /// <summary>
    /// The last day the renewal can be opted out of, for a term renewing with notice.
    /// </summary>
    [JsonPropertyName("opt_out_deadline")]
    public DateOnly? OptOutDeadline { get; init; }

    /// <summary>
    /// The day the subscription renews, ends or cancels.
    /// </summary>
    [JsonPropertyName("renewal_date")]
    public required DateOnly RenewalDate { get; init; }

    /// <summary>The <c>source</c> property.</summary>
    [JsonPropertyName("source")]
    public required RenewalSource Source { get; init; }

    /// <summary>
    /// The subscription, as <c>GET /subscriptions/{id}</c> reads it.
    /// </summary>
    [JsonPropertyName("subscription")]
    public required Subscription Subscription { get; init; }

    /// <summary>
    /// The contract term, for a subscription under one.
    /// </summary>
    [JsonPropertyName("term")]
    public RenewalTerm? Term { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(RenewalUpcomingEventData? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(DaysBefore, other.DaysBefore)
        && global::Meteroid.Equality.Equal(Mode, other.Mode)
        && global::Meteroid.Equality.Equal(Mrr, other.Mrr)
        && global::Meteroid.Equality.Equal(NotifiedAt, other.NotifiedAt)
        && global::Meteroid.Equality.Equal(OptOutDeadline, other.OptOutDeadline)
        && global::Meteroid.Equality.Equal(RenewalDate, other.RenewalDate)
        && global::Meteroid.Equality.Equal(Source, other.Source)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(Term, other.Term)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(DaysBefore));
        hash.Add(global::Meteroid.Equality.Hash(Mode));
        hash.Add(global::Meteroid.Equality.Hash(Mrr));
        hash.Add(global::Meteroid.Equality.Hash(NotifiedAt));
        hash.Add(global::Meteroid.Equality.Hash(OptOutDeadline));
        hash.Add(global::Meteroid.Equality.Hash(RenewalDate));
        hash.Add(global::Meteroid.Equality.Hash(Source));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(Term));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
