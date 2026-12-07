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
/// A grant not in effect yet was dated again, as the trial its offer counts from moved; no credit
/// moved.
/// </summary>
public sealed partial record CreditGrantUpdatedEventData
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
    /// When its credit becomes usable, as dated again.
    /// </summary>
    [JsonPropertyName("effective_at")]
    public required DateTimeOffset EffectiveAt { get; init; }

    /// <summary>
    /// When its credit expires, as dated again; absent when it never does.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; init; }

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
    public bool Equals(CreditGrantUpdatedEventData? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(CreditGrant, other.CreditGrant)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(EffectiveAt, other.EffectiveAt)
        && global::Meteroid.Equality.Equal(ExpiresAt, other.ExpiresAt)
        && global::Meteroid.Equality.Equal(Wallet, other.Wallet)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(CreditGrant));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(EffectiveAt));
        hash.Add(global::Meteroid.Equality.Hash(ExpiresAt));
        hash.Add(global::Meteroid.Equality.Hash(Wallet));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
