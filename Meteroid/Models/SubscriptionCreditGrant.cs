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
/// A credit grant on the subscription.
/// </summary>
public sealed partial record SubscriptionCreditGrant
{
    /// <summary>
    /// In the major unit of <c>currency</c>.
    /// </summary>
    [JsonPropertyName("amount_decimal")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal AmountDecimal { get; init; }

    /// <summary>
    /// The amount in other currencies, by ISO 4217 code: a subscription in a currency with no amount is not given it.
    /// </summary>
    [JsonPropertyName("amounts_decimal")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public IReadOnlyDictionary<string, decimal>? AmountsDecimal { get; init; }

    /// <summary>The <c>applied_at</c> property.</summary>
    [JsonPropertyName("applied_at")]
    public required DateTimeOffset AppliedAt { get; init; }

    /// <summary>
    /// The credit grant funded; null until the subscription starts.
    /// </summary>
    [JsonPropertyName("credit_grant")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required string? CreditGrant { get; init; }

    /// <summary>
    /// ISO 4217.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>The <c>dates</c> property.</summary>
    [JsonPropertyName("dates")]
    public required GrantDates Dates { get; init; }

    /// <summary>
    /// The offer's grant.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>The <c>scope</c> property.</summary>
    [JsonPropertyName("scope")]
    public required CreditScope Scope { get; init; }

    /// <summary>The <c>source</c> property.</summary>
    [JsonPropertyName("source")]
    public required OfferGrantSource Source { get; init; }

    /// <summary>The <c>status</c> property.</summary>
    [JsonPropertyName("status")]
    public required SubscriptionGrantStatus Status { get; init; }

    /// <summary>
    /// <c>credit</c>: names this variant of <c>SubscriptionGrant</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "credit";

    /// <summary>The <c>window</c> property.</summary>
    [JsonPropertyName("window")]
    public required OfferGrantWindow Window { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SubscriptionCreditGrant? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AmountDecimal, other.AmountDecimal)
        && global::Meteroid.Equality.Equal(AmountsDecimal, other.AmountsDecimal)
        && global::Meteroid.Equality.Equal(AppliedAt, other.AppliedAt)
        && global::Meteroid.Equality.Equal(CreditGrant, other.CreditGrant)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(Dates, other.Dates)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Scope, other.Scope)
        && global::Meteroid.Equality.Equal(Source, other.Source)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(Window, other.Window)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AmountDecimal));
        hash.Add(global::Meteroid.Equality.Hash(AmountsDecimal));
        hash.Add(global::Meteroid.Equality.Hash(AppliedAt));
        hash.Add(global::Meteroid.Equality.Hash(CreditGrant));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(Dates));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Scope));
        hash.Add(global::Meteroid.Equality.Hash(Source));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(Window));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
