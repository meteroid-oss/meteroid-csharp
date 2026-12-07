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
/// A customer's credit in one currency or credit unit. The customer's own currency is always
/// listed, even empty.
/// </summary>
public sealed partial record Wallet
{
    /// <summary>
    /// When <c>balance</c> and <c>unbilled_usage</c> were computed.
    /// </summary>
    [JsonPropertyName("as_of")]
    public DateTimeOffset? AsOf { get; init; }

    /// <summary>
    /// Its automatic top-up; absent when none is set.
    /// </summary>
    [JsonPropertyName("auto_top_up")]
    public AutoTopUp? AutoTopUp { get; init; }

    /// <summary>
    /// <c>credit_on_account</c> less the part of <c>unbilled_usage</c> credit will pay; never negative.
    /// Absent until the customer's usage was priced once.
    /// </summary>
    [JsonPropertyName("balance")]
    public long? Balance { get; init; }

    /// <summary>
    /// Credit granted, in effect, not applied to an invoice nor expired; usage not invoiced yet is
    /// not deducted (see <c>balance</c>).
    /// </summary>
    [JsonPropertyName("credit_on_account")]
    public required long CreditOnAccount { get; init; }

    /// <summary>
    /// The credit unit; absent for a currency.
    /// </summary>
    [JsonPropertyName("credit_unit")]
    public CreditUnitRef? CreditUnit { get; init; }

    /// <summary>
    /// Decimal places of <c>credit_unit</c>: amounts are integers of 10^-precision credit.
    /// </summary>
    [JsonPropertyName("credit_unit_precision")]
    public int? CreditUnitPrecision { get; init; }

    /// <summary>
    /// Absent for a credit unit wallet.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>
    /// Usage is refused once the credit is used up, for one active subscription at least.
    /// </summary>
    [JsonPropertyName("denies_at_zero")]
    public required bool DeniesAtZero { get; init; }

    /// <summary>
    /// Balances sending <c>wallet.balance_low</c> once crossed downward; ascending, at most 5.
    /// </summary>
    [JsonPropertyName("low_balance_thresholds")]
    public required IReadOnlyList<long> LowBalanceThresholds { get; init; }

    /// <summary>
    /// The part of <c>credit_on_account</c> only one subscription can use, per subscription.
    /// </summary>
    [JsonPropertyName("subscription_credit")]
    public required IReadOnlyList<SubscriptionCredit> SubscriptionCredit { get; init; }

    /// <summary>
    /// Usage priced but not invoiced yet, tax included.
    /// </summary>
    [JsonPropertyName("unbilled_usage")]
    public long? UnbilledUsage { get; init; }

    /// <summary>
    /// A credit unit wallet: the customer's agreed price per credit; the list price when absent.
    /// </summary>
    [JsonPropertyName("unit_price")]
    public UnitPrice? UnitPrice { get; init; }

    /// <summary>
    /// Credit granted that takes effect later.
    /// </summary>
    [JsonPropertyName("upcoming_credit")]
    public required long UpcomingCredit { get; init; }

    /// <summary>
    /// What the customer's usage does once the credit runs out, as set for this customer.
    /// </summary>
    [JsonPropertyName("usage_at_zero")]
    public required UsageAtZero UsageAtZero { get; init; }

    /// <summary>
    /// The part of <c>credit_on_account</c> that pays only usage charges.
    /// </summary>
    [JsonPropertyName("usage_only_credit")]
    public required long UsageOnlyCredit { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Wallet? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AsOf, other.AsOf)
        && global::Meteroid.Equality.Equal(AutoTopUp, other.AutoTopUp)
        && global::Meteroid.Equality.Equal(Balance, other.Balance)
        && global::Meteroid.Equality.Equal(CreditOnAccount, other.CreditOnAccount)
        && global::Meteroid.Equality.Equal(CreditUnit, other.CreditUnit)
        && global::Meteroid.Equality.Equal(CreditUnitPrecision, other.CreditUnitPrecision)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(DeniesAtZero, other.DeniesAtZero)
        && global::Meteroid.Equality.Equal(LowBalanceThresholds, other.LowBalanceThresholds)
        && global::Meteroid.Equality.Equal(SubscriptionCredit, other.SubscriptionCredit)
        && global::Meteroid.Equality.Equal(UnbilledUsage, other.UnbilledUsage)
        && global::Meteroid.Equality.Equal(UnitPrice, other.UnitPrice)
        && global::Meteroid.Equality.Equal(UpcomingCredit, other.UpcomingCredit)
        && global::Meteroid.Equality.Equal(UsageAtZero, other.UsageAtZero)
        && global::Meteroid.Equality.Equal(UsageOnlyCredit, other.UsageOnlyCredit)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AsOf));
        hash.Add(global::Meteroid.Equality.Hash(AutoTopUp));
        hash.Add(global::Meteroid.Equality.Hash(Balance));
        hash.Add(global::Meteroid.Equality.Hash(CreditOnAccount));
        hash.Add(global::Meteroid.Equality.Hash(CreditUnit));
        hash.Add(global::Meteroid.Equality.Hash(CreditUnitPrecision));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(DeniesAtZero));
        hash.Add(global::Meteroid.Equality.Hash(LowBalanceThresholds));
        hash.Add(global::Meteroid.Equality.Hash(SubscriptionCredit));
        hash.Add(global::Meteroid.Equality.Hash(UnbilledUsage));
        hash.Add(global::Meteroid.Equality.Hash(UnitPrice));
        hash.Add(global::Meteroid.Equality.Hash(UpcomingCredit));
        hash.Add(global::Meteroid.Equality.Hash(UsageAtZero));
        hash.Add(global::Meteroid.Equality.Hash(UsageOnlyCredit));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
