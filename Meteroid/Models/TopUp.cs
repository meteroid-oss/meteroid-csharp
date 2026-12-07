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
/// Where a top-up stands; <c>wallet.funded</c> reports its credit granted.
/// </summary>
public sealed partial record TopUp
{
    /// <summary>
    /// Credit bought, in minor units of <c>currency</c>, or of <c>credit_unit</c> when set.
    /// </summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>
    /// Charged, tax included, in minor units of <c>currency</c>; absent until a charge is made.
    /// </summary>
    [JsonPropertyName("charged_amount")]
    public long? ChargedAmount { get; init; }

    /// <summary>
    /// Where the customer pays, while it waits for them.
    /// </summary>
    [JsonPropertyName("checkout_url")]
    public string? CheckoutUrl { get; init; }

    /// <summary>
    /// The credit unit bought; absent for currency credit.
    /// </summary>
    [JsonPropertyName("credit_unit")]
    public CreditUnitRef? CreditUnit { get; init; }

    /// <summary>
    /// The money it is paid in.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// The invoice documenting the purchase.
    /// </summary>
    [JsonPropertyName("invoice")]
    public InvoiceRef? Invoice { get; init; }

    /// <summary>
    /// The payment charged; absent until a charge is made.
    /// </summary>
    [JsonPropertyName("payment_transaction")]
    public string? PaymentTransaction { get; init; }

    /// <summary>
    /// Where it stands.
    /// </summary>
    [JsonPropertyName("status")]
    public required TopUpStatus Status { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(TopUp? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Amount, other.Amount)
        && global::Meteroid.Equality.Equal(ChargedAmount, other.ChargedAmount)
        && global::Meteroid.Equality.Equal(CheckoutUrl, other.CheckoutUrl)
        && global::Meteroid.Equality.Equal(CreditUnit, other.CreditUnit)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(Invoice, other.Invoice)
        && global::Meteroid.Equality.Equal(PaymentTransaction, other.PaymentTransaction)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Amount));
        hash.Add(global::Meteroid.Equality.Hash(ChargedAmount));
        hash.Add(global::Meteroid.Equality.Hash(CheckoutUrl));
        hash.Add(global::Meteroid.Equality.Hash(CreditUnit));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(Invoice));
        hash.Add(global::Meteroid.Equality.Hash(PaymentTransaction));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
