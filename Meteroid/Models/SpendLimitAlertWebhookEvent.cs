// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>SpendLimitAlertWebhookEvent</c> object.</summary>
public sealed partial record SpendLimitAlertWebhookEvent
{
    /// <summary>The <c>action</c> property.</summary>
    [JsonPropertyName("action")]
    public required WebhookOutSpendLimitAction Action { get; init; }

    /// <summary>
    /// The limit, in minor units of its currency.
    /// </summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>The <c>as_of</c> property.</summary>
    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    /// <summary>
    /// ISO 4217 code of the limit's currency.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>The <c>customer_alias</c> property.</summary>
    [JsonPropertyName("customer_alias")]
    public string? CustomerAlias { get; init; }

    /// <summary>The <c>customer_id</c> property.</summary>
    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    /// <summary>
    /// Always false: spend is computed from usage aggregated asynchronously.
    /// </summary>
    [JsonPropertyName("exact")]
    public required bool Exact { get; init; }

    /// <summary>
    /// When the earliest current billing period ends, resetting part or all of the spend.
    /// </summary>
    [JsonPropertyName("resets_at")]
    public DateOnly? ResetsAt { get; init; }

    /// <summary>The <c>set_by</c> property.</summary>
    [JsonPropertyName("set_by")]
    public required WebhookOutSpendLimitSetBy SetBy { get; init; }

    /// <summary>The <c>spend_limit_id</c> property.</summary>
    [JsonPropertyName("spend_limit_id")]
    public required string SpendLimitId { get; init; }

    /// <summary>
    /// Percentage of the limit the notification is for; 100 is the limit itself, and on
    /// <c>spend_limit.cleared</c> the limit the spend fell back under.
    /// </summary>
    [JsonPropertyName("threshold_pct")]
    public required int ThresholdPct { get; init; }

    /// <summary>
    /// Usage charges of the current billing periods, in minor units, including usage not
    /// invoiced yet.
    /// </summary>
    [JsonPropertyName("used")]
    public required long Used { get; init; }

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
    public bool Equals(SpendLimitAlertWebhookEvent? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Action, other.Action)
        && global::Meteroid.Equality.Equal(Amount, other.Amount)
        && global::Meteroid.Equality.Equal(AsOf, other.AsOf)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(CustomerAlias, other.CustomerAlias)
        && global::Meteroid.Equality.Equal(CustomerId, other.CustomerId)
        && global::Meteroid.Equality.Equal(Exact, other.Exact)
        && global::Meteroid.Equality.Equal(ResetsAt, other.ResetsAt)
        && global::Meteroid.Equality.Equal(SetBy, other.SetBy)
        && global::Meteroid.Equality.Equal(SpendLimitId, other.SpendLimitId)
        && global::Meteroid.Equality.Equal(ThresholdPct, other.ThresholdPct)
        && global::Meteroid.Equality.Equal(Used, other.Used)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Timestamp, other.Timestamp)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Action));
        hash.Add(global::Meteroid.Equality.Hash(Amount));
        hash.Add(global::Meteroid.Equality.Hash(AsOf));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(CustomerAlias));
        hash.Add(global::Meteroid.Equality.Hash(CustomerId));
        hash.Add(global::Meteroid.Equality.Hash(Exact));
        hash.Add(global::Meteroid.Equality.Hash(ResetsAt));
        hash.Add(global::Meteroid.Equality.Hash(SetBy));
        hash.Add(global::Meteroid.Equality.Hash(SpendLimitId));
        hash.Add(global::Meteroid.Equality.Hash(ThresholdPct));
        hash.Add(global::Meteroid.Equality.Hash(Used));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Timestamp));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
