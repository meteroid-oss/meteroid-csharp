// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>RenewalUpcomingWebhookEvent</c> object.</summary>
public sealed partial record RenewalUpcomingWebhookEvent
{
    /// <summary>
    /// The term's renewal, for a subscription under a contract term.
    /// </summary>
    [JsonPropertyName("auto_renew")]
    public bool? AutoRenew { get; init; }

    /// <summary>The <c>currency</c> property.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>The <c>customer_id</c> property.</summary>
    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    /// <summary>
    /// The checkpoint reached: how many days before the opt-out deadline, else the date.
    /// </summary>
    [JsonPropertyName("days_before")]
    public required int DaysBefore { get; init; }

    /// <summary>The <c>mode</c> property.</summary>
    [JsonPropertyName("mode")]
    public required RenewalMode Mode { get; init; }

    /// <summary>The <c>mrr_cents</c> property.</summary>
    [JsonPropertyName("mrr_cents")]
    public required long MrrCents { get; init; }

    /// <summary>The <c>notice_days</c> property.</summary>
    [JsonPropertyName("notice_days")]
    public int? NoticeDays { get; init; }

    /// <summary>
    /// The last day the renewal can be opted out of, for a term renewing with notice.
    /// </summary>
    [JsonPropertyName("opt_out_deadline")]
    public DateOnly? OptOutDeadline { get; init; }

    /// <summary>The <c>plan_name</c> property.</summary>
    [JsonPropertyName("plan_name")]
    public required string PlanName { get; init; }

    /// <summary>
    /// The day the subscription renews, ends or cancels.
    /// </summary>
    [JsonPropertyName("renewal_date")]
    public required DateOnly RenewalDate { get; init; }

    /// <summary>The <c>renewal_months</c> property.</summary>
    [JsonPropertyName("renewal_months")]
    public int? RenewalMonths { get; init; }

    /// <summary>The <c>source</c> property.</summary>
    [JsonPropertyName("source")]
    public required RenewalSource Source { get; init; }

    /// <summary>The <c>subscription_id</c> property.</summary>
    [JsonPropertyName("subscription_id")]
    public required string SubscriptionId { get; init; }

    /// <summary>
    /// Percent added at the renewal to each fee priced by one amount, as a decimal string.
    /// </summary>
    [JsonPropertyName("uplift_percent")]
    public string? UpliftPercent { get; init; }

    /// <summary>The <c>id</c> property.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>The <c>timestamp</c> property.</summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>The <c>type</c> property.</summary>
    [JsonPropertyName("type")]
    public required EventType Type { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(RenewalUpcomingWebhookEvent? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AutoRenew, other.AutoRenew)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(CustomerId, other.CustomerId)
        && global::Meteroid.Equality.Equal(DaysBefore, other.DaysBefore)
        && global::Meteroid.Equality.Equal(Mode, other.Mode)
        && global::Meteroid.Equality.Equal(MrrCents, other.MrrCents)
        && global::Meteroid.Equality.Equal(NoticeDays, other.NoticeDays)
        && global::Meteroid.Equality.Equal(OptOutDeadline, other.OptOutDeadline)
        && global::Meteroid.Equality.Equal(PlanName, other.PlanName)
        && global::Meteroid.Equality.Equal(RenewalDate, other.RenewalDate)
        && global::Meteroid.Equality.Equal(RenewalMonths, other.RenewalMonths)
        && global::Meteroid.Equality.Equal(Source, other.Source)
        && global::Meteroid.Equality.Equal(SubscriptionId, other.SubscriptionId)
        && global::Meteroid.Equality.Equal(UpliftPercent, other.UpliftPercent)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Timestamp, other.Timestamp)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AutoRenew));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(CustomerId));
        hash.Add(global::Meteroid.Equality.Hash(DaysBefore));
        hash.Add(global::Meteroid.Equality.Hash(Mode));
        hash.Add(global::Meteroid.Equality.Hash(MrrCents));
        hash.Add(global::Meteroid.Equality.Hash(NoticeDays));
        hash.Add(global::Meteroid.Equality.Hash(OptOutDeadline));
        hash.Add(global::Meteroid.Equality.Hash(PlanName));
        hash.Add(global::Meteroid.Equality.Hash(RenewalDate));
        hash.Add(global::Meteroid.Equality.Hash(RenewalMonths));
        hash.Add(global::Meteroid.Equality.Hash(Source));
        hash.Add(global::Meteroid.Equality.Hash(SubscriptionId));
        hash.Add(global::Meteroid.Equality.Hash(UpliftPercent));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Timestamp));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
