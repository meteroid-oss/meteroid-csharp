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
/// Whether a customer may keep consuming what their prepaid credit pays for.
/// </summary>
public sealed partial record WalletCheck
{
    /// <summary>
    /// False only once the credit is used up and usage stops at zero, as <c>allowed</c> answers an
    /// entitlement check. A customer without a wallet does not prepay and is always allowed.
    /// </summary>
    [JsonPropertyName("allowed")]
    public required bool Allowed { get; init; }

    /// <summary>
    /// When <c>balance</c> was computed.
    /// </summary>
    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    /// <summary>
    /// Credit on account net of the usage not invoiced yet that it will pay, in minor units of
    /// <c>currency</c> or <c>credit_unit</c>; with <c>product</c> or <c>subscription</c>, only the credit that can
    /// pay it.
    /// </summary>
    [JsonPropertyName("balance")]
    public required long Balance { get; init; }

    /// <summary>
    /// The credit unit checked; absent for a currency.
    /// </summary>
    [JsonPropertyName("credit_unit")]
    public CreditUnitRef? CreditUnit { get; init; }

    /// <summary>
    /// Decimal places of <c>credit_unit</c>: <c>balance</c> is in integers of 10^-precision credit.
    /// </summary>
    [JsonPropertyName("credit_unit_precision")]
    public int? CreditUnitPrecision { get; init; }

    /// <summary>
    /// Absent when a credit unit was checked.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>
    /// Usage is refused as soon as the credit is used up.
    /// </summary>
    [JsonPropertyName("denies_at_zero")]
    public required bool DeniesAtZero { get; init; }

    /// <summary>
    /// The credit is used up, whether or not usage stops: warn without refusing.
    /// </summary>
    [JsonPropertyName("exhausted")]
    public required bool Exhausted { get; init; }

    /// <summary>
    /// Age of <c>balance</c>, in milliseconds.
    /// </summary>
    [JsonPropertyName("lag_ms")]
    public required long LagMs { get; init; }

    /// <summary>
    /// With <c>subscription</c> only: the part of <c>balance</c> that belongs to no subscription, which the
    /// customer's other subscriptions can spend too.
    /// </summary>
    [JsonPropertyName("shared_balance")]
    public long? SharedBalance { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(WalletCheck? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Allowed, other.Allowed)
        && global::Meteroid.Equality.Equal(AsOf, other.AsOf)
        && global::Meteroid.Equality.Equal(Balance, other.Balance)
        && global::Meteroid.Equality.Equal(CreditUnit, other.CreditUnit)
        && global::Meteroid.Equality.Equal(CreditUnitPrecision, other.CreditUnitPrecision)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(DeniesAtZero, other.DeniesAtZero)
        && global::Meteroid.Equality.Equal(Exhausted, other.Exhausted)
        && global::Meteroid.Equality.Equal(LagMs, other.LagMs)
        && global::Meteroid.Equality.Equal(SharedBalance, other.SharedBalance)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Allowed));
        hash.Add(global::Meteroid.Equality.Hash(AsOf));
        hash.Add(global::Meteroid.Equality.Hash(Balance));
        hash.Add(global::Meteroid.Equality.Hash(CreditUnit));
        hash.Add(global::Meteroid.Equality.Hash(CreditUnitPrecision));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(DeniesAtZero));
        hash.Add(global::Meteroid.Equality.Hash(Exhausted));
        hash.Add(global::Meteroid.Equality.Hash(LagMs));
        hash.Add(global::Meteroid.Equality.Hash(SharedBalance));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
