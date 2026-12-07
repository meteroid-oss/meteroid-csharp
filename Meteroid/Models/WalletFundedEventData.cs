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
/// Credit added to a wallet: a purchase, a top-up, a plan's credit, a coupon, a credit note, a
/// grant by hand, or what a voided invoice gave back.
/// </summary>
public sealed partial record WalletFundedEventData
{
    /// <summary>
    /// The grant credited, as <c>GET /customers/{id_or_external_id}/credit-grants/{id}</c> reads it.
    /// </summary>
    [JsonPropertyName("credit_grant")]
    public required CustomerCreditGrant CreditGrant { get; init; }

    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>
    /// The movement, as <c>GET /customers/{id}/credit-ledger</c> lists it.
    /// </summary>
    [JsonPropertyName("ledger_entry")]
    public required LedgerEntry LedgerEntry { get; init; }

    /// <summary>
    /// Why the credit came in: the grant's source, or what gave a draw back (<c>credit_note</c>;
    /// <c>adjustment</c> for a voided invoice, or a usage settlement returning what it drew).
    /// </summary>
    [JsonPropertyName("source")]
    public required GrantSource Source { get; init; }

    /// <summary>
    /// The wallet after the movement, as <c>GET /customers/{id}/wallets/{wallet}</c> reads it.
    /// </summary>
    [JsonPropertyName("wallet")]
    public required Wallet Wallet { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(WalletFundedEventData? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(CreditGrant, other.CreditGrant)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(LedgerEntry, other.LedgerEntry)
        && global::Meteroid.Equality.Equal(Source, other.Source)
        && global::Meteroid.Equality.Equal(Wallet, other.Wallet)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(CreditGrant));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(LedgerEntry));
        hash.Add(global::Meteroid.Equality.Hash(Source));
        hash.Add(global::Meteroid.Equality.Hash(Wallet));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
