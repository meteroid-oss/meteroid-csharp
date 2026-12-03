// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>CustomerSignalWebhookEvent</c> object.</summary>
public sealed partial record CustomerSignalWebhookEvent
{
    /// <summary>
    /// expansion, risk, contracts or billing.
    /// </summary>
    [JsonPropertyName("category")]
    public required string Category { get; init; }

    /// <summary>
    /// The built-in signal, e.g. <c>payment_failing</c> or <c>usage_collapse</c>.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>The <c>customer_id</c> property.</summary>
    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    /// <summary>The <c>customer_name</c> property.</summary>
    [JsonPropertyName("customer_name")]
    public string? CustomerName { get; init; }

    /// <summary>
    /// What the signal measured, by signal.
    /// </summary>
    [JsonPropertyName("evidence")]
    public IReadOnlyDictionary<string, JsonNode>? Evidence { get; init; }

    /// <summary>The <c>fired_at</c> property.</summary>
    [JsonPropertyName("fired_at")]
    public required DateTimeOffset FiredAt { get; init; }

    /// <summary>
    /// The revenue at stake, signed, in <c>impact_currency</c>'s minor units.
    /// </summary>
    [JsonPropertyName("impact_cents")]
    public long? ImpactCents { get; init; }

    /// <summary>The <c>impact_currency</c> property.</summary>
    [JsonPropertyName("impact_currency")]
    public string? ImpactCurrency { get; init; }

    /// <summary>The <c>name</c> property.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// When it was raised, escalated or resolved.
    /// </summary>
    [JsonPropertyName("occurred_at")]
    public required DateTimeOffset OccurredAt { get; init; }

    /// <summary>
    /// The highest severity the signal reached.
    /// </summary>
    [JsonPropertyName("peak_severity")]
    public string? PeakSeverity { get; init; }

    /// <summary>
    /// info, warning or critical.
    /// </summary>
    [JsonPropertyName("severity")]
    public required string Severity { get; init; }

    /// <summary>
    /// The signal: one per customer and window, raised then resolved.
    /// </summary>
    [JsonPropertyName("signal_id")]
    public required string SignalId { get; init; }

    /// <summary>The <c>window_date</c> property.</summary>
    [JsonPropertyName("window_date")]
    public required DateOnly WindowDate { get; init; }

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
    public bool Equals(CustomerSignalWebhookEvent? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Category, other.Category)
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(CustomerId, other.CustomerId)
        && global::Meteroid.Equality.Equal(CustomerName, other.CustomerName)
        && global::Meteroid.Equality.Equal(Evidence, other.Evidence)
        && global::Meteroid.Equality.Equal(FiredAt, other.FiredAt)
        && global::Meteroid.Equality.Equal(ImpactCents, other.ImpactCents)
        && global::Meteroid.Equality.Equal(ImpactCurrency, other.ImpactCurrency)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(OccurredAt, other.OccurredAt)
        && global::Meteroid.Equality.Equal(PeakSeverity, other.PeakSeverity)
        && global::Meteroid.Equality.Equal(Severity, other.Severity)
        && global::Meteroid.Equality.Equal(SignalId, other.SignalId)
        && global::Meteroid.Equality.Equal(WindowDate, other.WindowDate)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Timestamp, other.Timestamp)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Category));
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(CustomerId));
        hash.Add(global::Meteroid.Equality.Hash(CustomerName));
        hash.Add(global::Meteroid.Equality.Hash(Evidence));
        hash.Add(global::Meteroid.Equality.Hash(FiredAt));
        hash.Add(global::Meteroid.Equality.Hash(ImpactCents));
        hash.Add(global::Meteroid.Equality.Hash(ImpactCurrency));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(OccurredAt));
        hash.Add(global::Meteroid.Equality.Hash(PeakSeverity));
        hash.Add(global::Meteroid.Equality.Hash(Severity));
        hash.Add(global::Meteroid.Equality.Hash(SignalId));
        hash.Add(global::Meteroid.Equality.Hash(WindowDate));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Timestamp));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
