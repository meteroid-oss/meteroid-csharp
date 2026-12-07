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
/// The terms of an automatic top-up, replaced whole. <c>fixed</c> takes <c>amount</c>, <c>to_target</c> a
/// <c>target</c> above <c>threshold</c>.
/// </summary>
public sealed partial record AutoTopUpInput
{
    /// <summary>
    /// With <c>fixed</c>: the credit each top-up buys, in minor units of the wallet.
    /// </summary>
    [JsonPropertyName("amount")]
    public long? Amount { get; init; }

    /// <summary>
    /// Credit unit wallets: authorize today's price per credit, lifting a stop a price increase
    /// caused.
    /// </summary>
    [JsonPropertyName("at_current_price")]
    public bool? AtCurrentPrice { get; init; }

    /// <summary>
    /// Attests the customer agreed to automatic charges on these terms. Required to turn
    /// automatic top-up on, or to change what it charges, without the customer confirming in the
    /// portal.
    /// </summary>
    [JsonPropertyName("customer_consent_attested")]
    public bool? CustomerConsentAttested { get; init; }

    /// <summary>
    /// Most charged in a rolling day, tax included.
    /// </summary>
    [JsonPropertyName("daily_cap")]
    public long? DailyCap { get; init; }

    /// <summary>
    /// Largest single charge.
    /// </summary>
    [JsonPropertyName("maximum")]
    public long? Maximum { get; init; }

    /// <summary>
    /// How much each top-up buys.
    /// </summary>
    [JsonPropertyName("method")]
    public required AutoTopUpMethod Method { get; init; }

    /// <summary>
    /// Smallest single charge.
    /// </summary>
    [JsonPropertyName("minimum")]
    public long? Minimum { get; init; }

    /// <summary>
    /// Most charged in a calendar month (UTC), tax included.
    /// </summary>
    [JsonPropertyName("monthly_cap")]
    public long? MonthlyCap { get; init; }

    /// <summary>
    /// A payment method id; the customer's default at each top-up when left out.
    /// </summary>
    [JsonPropertyName("payment_method")]
    public string? PaymentMethod { get; init; }

    /// <summary>
    /// With <c>to_target</c>: the balance each top-up buys back up to, above <c>threshold</c>.
    /// </summary>
    [JsonPropertyName("target")]
    public long? Target { get; init; }

    /// <summary>
    /// The balance a top-up is bought at, in minor units of the wallet.
    /// </summary>
    [JsonPropertyName("threshold")]
    public required long Threshold { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(AutoTopUpInput? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Amount, other.Amount)
        && global::Meteroid.Equality.Equal(AtCurrentPrice, other.AtCurrentPrice)
        && global::Meteroid.Equality.Equal(CustomerConsentAttested, other.CustomerConsentAttested)
        && global::Meteroid.Equality.Equal(DailyCap, other.DailyCap)
        && global::Meteroid.Equality.Equal(Maximum, other.Maximum)
        && global::Meteroid.Equality.Equal(Method, other.Method)
        && global::Meteroid.Equality.Equal(Minimum, other.Minimum)
        && global::Meteroid.Equality.Equal(MonthlyCap, other.MonthlyCap)
        && global::Meteroid.Equality.Equal(PaymentMethod, other.PaymentMethod)
        && global::Meteroid.Equality.Equal(Target, other.Target)
        && global::Meteroid.Equality.Equal(Threshold, other.Threshold)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Amount));
        hash.Add(global::Meteroid.Equality.Hash(AtCurrentPrice));
        hash.Add(global::Meteroid.Equality.Hash(CustomerConsentAttested));
        hash.Add(global::Meteroid.Equality.Hash(DailyCap));
        hash.Add(global::Meteroid.Equality.Hash(Maximum));
        hash.Add(global::Meteroid.Equality.Hash(Method));
        hash.Add(global::Meteroid.Equality.Hash(Minimum));
        hash.Add(global::Meteroid.Equality.Hash(MonthlyCap));
        hash.Add(global::Meteroid.Equality.Hash(PaymentMethod));
        hash.Add(global::Meteroid.Equality.Hash(Target));
        hash.Add(global::Meteroid.Equality.Hash(Threshold));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
