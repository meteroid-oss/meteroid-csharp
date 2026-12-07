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
/// What was left of a grant lapsed: it expired, or the subscription it was for ended.
/// </summary>
public sealed partial record CreditGrantExpiredEventData
{
    /// <summary>
    /// The grant, as <c>GET /customers/{id_or_external_id}/credit-grants/{id}</c> reads it.
    /// </summary>
    [JsonPropertyName("credit_grant")]
    public required CustomerCreditGrant CreditGrant { get; init; }

    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>
    /// In minor units of the wallet.
    /// </summary>
    [JsonPropertyName("expired_amount")]
    public required long ExpiredAmount { get; init; }

    /// <summary>The <c>expired_at</c> property.</summary>
    [JsonPropertyName("expired_at")]
    public required DateTimeOffset ExpiredAt { get; init; }

    /// <summary>
    /// The lapse, as <c>GET /customers/{id}/credit-ledger</c> lists it.
    /// </summary>
    [JsonPropertyName("ledger_entry")]
    public required LedgerEntry LedgerEntry { get; init; }

    /// <summary>The <c>reason</c> property.</summary>
    [JsonPropertyName("reason")]
    public required GrantLapseReason Reason { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreditGrantExpiredEventData? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(CreditGrant, other.CreditGrant)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(ExpiredAmount, other.ExpiredAmount)
        && global::Meteroid.Equality.Equal(ExpiredAt, other.ExpiredAt)
        && global::Meteroid.Equality.Equal(LedgerEntry, other.LedgerEntry)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(CreditGrant));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(ExpiredAmount));
        hash.Add(global::Meteroid.Equality.Hash(ExpiredAt));
        hash.Add(global::Meteroid.Equality.Hash(LedgerEntry));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
