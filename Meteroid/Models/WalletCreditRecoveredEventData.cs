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
/// Credit left unrecovered was taken back since. Amounts in minor units of the wallet.
/// </summary>
public sealed partial record WalletCreditRecoveredEventData
{
    /// <summary>The <c>cause</c> property.</summary>
    [JsonPropertyName("cause")]
    public required string Cause { get; init; }

    /// <summary>The <c>credit_note</c> property.</summary>
    [JsonPropertyName("credit_note")]
    public CreditNoteRef? CreditNote { get; init; }

    /// <summary>The <c>credit_recovered</c> property.</summary>
    [JsonPropertyName("credit_recovered")]
    public required long CreditRecovered { get; init; }

    /// <summary>The <c>credit_unrecovered_total</c> property.</summary>
    [JsonPropertyName("credit_unrecovered_total")]
    public required long CreditUnrecoveredTotal { get; init; }

    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>The <c>invoice</c> property.</summary>
    [JsonPropertyName("invoice")]
    public InvoiceRef? Invoice { get; init; }

    /// <summary>The <c>payment</c> property.</summary>
    [JsonPropertyName("payment")]
    public string? Payment { get; init; }

    /// <summary>
    /// The wallet, as <c>GET /customers/{id}/wallets/{wallet}</c> reads it.
    /// </summary>
    [JsonPropertyName("wallet")]
    public required Wallet Wallet { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(WalletCreditRecoveredEventData? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Cause, other.Cause)
        && global::Meteroid.Equality.Equal(CreditNote, other.CreditNote)
        && global::Meteroid.Equality.Equal(CreditRecovered, other.CreditRecovered)
        && global::Meteroid.Equality.Equal(CreditUnrecoveredTotal, other.CreditUnrecoveredTotal)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(Invoice, other.Invoice)
        && global::Meteroid.Equality.Equal(Payment, other.Payment)
        && global::Meteroid.Equality.Equal(Wallet, other.Wallet)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Cause));
        hash.Add(global::Meteroid.Equality.Hash(CreditNote));
        hash.Add(global::Meteroid.Equality.Hash(CreditRecovered));
        hash.Add(global::Meteroid.Equality.Hash(CreditUnrecoveredTotal));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(Invoice));
        hash.Add(global::Meteroid.Equality.Hash(Payment));
        hash.Add(global::Meteroid.Equality.Hash(Wallet));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
