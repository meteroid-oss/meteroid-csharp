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
/// Alerts on the usage charges of a customer's current billing periods in one currency, at
/// percentages of an amount. Meteroid never stops usage nor charges anything for a limit.
/// </summary>
public sealed partial record SpendLimit
{
    /// <summary>The <c>action</c> property.</summary>
    [JsonPropertyName("action")]
    public required SpendLimitAction Action { get; init; }

    /// <summary>
    /// In minor units of the currency.
    /// </summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>
    /// Archived: it no longer alerts.
    /// </summary>
    [JsonPropertyName("archived")]
    public required bool Archived { get; init; }

    /// <summary>
    /// When it was archived; none on a live limit.
    /// </summary>
    [JsonPropertyName("archived_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required DateTimeOffset? ArchivedAt { get; init; }

    /// <summary>
    /// When <c>spend</c> was last measured.
    /// </summary>
    [JsonPropertyName("as_of")]
    public DateTimeOffset? AsOf { get; init; }

    /// <summary>The <c>created_at</c> property.</summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// ISO 4217.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// The limit's id.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// Whether the customer receives its alerts by email.
    /// </summary>
    [JsonPropertyName("notify_customer")]
    public required bool NotifyCustomer { get; init; }

    /// <summary>
    /// When the earliest of those periods ends, resetting part or all of the spend.
    /// </summary>
    [JsonPropertyName("resets_at")]
    public DateOnly? ResetsAt { get; init; }

    /// <summary>The <c>set_by</c> property.</summary>
    [JsonPropertyName("set_by")]
    public required SpendLimitSetBy SetBy { get; init; }

    /// <summary>
    /// Usage charges of the current billing periods of the customer's subscriptions in the
    /// currency, usage not invoiced yet included, in minor units. Absent until first measured.
    /// </summary>
    [JsonPropertyName("spend")]
    public long? Spend { get; init; }

    /// <summary>The <c>status</c> property.</summary>
    [JsonPropertyName("status")]
    public required SpendLimitStatus Status { get; init; }

    /// <summary>
    /// Whole percents of the amount at which an alert is sent, ascending (<c>["50", "80"]</c>);
    /// reaching the amount always sends one.
    /// </summary>
    [JsonPropertyName("threshold_percents")]
    public required IReadOnlyList<string> ThresholdPercents { get; init; }

    /// <summary>The <c>updated_at</c> property.</summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Send it back as <c>expected_version</c> to change the limit.
    /// </summary>
    [JsonPropertyName("version")]
    public required int Version { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SpendLimit? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Action, other.Action)
        && global::Meteroid.Equality.Equal(Amount, other.Amount)
        && global::Meteroid.Equality.Equal(Archived, other.Archived)
        && global::Meteroid.Equality.Equal(ArchivedAt, other.ArchivedAt)
        && global::Meteroid.Equality.Equal(AsOf, other.AsOf)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(NotifyCustomer, other.NotifyCustomer)
        && global::Meteroid.Equality.Equal(ResetsAt, other.ResetsAt)
        && global::Meteroid.Equality.Equal(SetBy, other.SetBy)
        && global::Meteroid.Equality.Equal(Spend, other.Spend)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(ThresholdPercents, other.ThresholdPercents)
        && global::Meteroid.Equality.Equal(UpdatedAt, other.UpdatedAt)
        && global::Meteroid.Equality.Equal(Version, other.Version)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Action));
        hash.Add(global::Meteroid.Equality.Hash(Amount));
        hash.Add(global::Meteroid.Equality.Hash(Archived));
        hash.Add(global::Meteroid.Equality.Hash(ArchivedAt));
        hash.Add(global::Meteroid.Equality.Hash(AsOf));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(NotifyCustomer));
        hash.Add(global::Meteroid.Equality.Hash(ResetsAt));
        hash.Add(global::Meteroid.Equality.Hash(SetBy));
        hash.Add(global::Meteroid.Equality.Hash(Spend));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(ThresholdPercents));
        hash.Add(global::Meteroid.Equality.Hash(UpdatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Version));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
