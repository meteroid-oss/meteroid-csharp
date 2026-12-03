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
/// A limit counted from a credit balance: the credit in its unit the deciding subscription can
/// spend, as the check read it.
/// </summary>
public sealed partial record CreditBalanceExplain
{
    /// <summary>The <c>as_of</c> property.</summary>
    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    /// <summary>
    /// Below 0 once the subscription's usage not invoiced yet exceeds its credit (<c>live</c> only);
    /// the level's <c>remaining</c> never reads below 0.
    /// </summary>
    [JsonPropertyName("balance")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal Balance { get; init; }

    /// <summary>
    /// The usage not invoiced yet is taken out (Enterprise); else the balance as invoiced.
    /// </summary>
    [JsonPropertyName("live")]
    public required bool Live { get; init; }

    /// <summary>
    /// Absent without a wallet in the unit, which reads 0.
    /// </summary>
    [JsonPropertyName("wallet_id")]
    public string? WalletId { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreditBalanceExplain? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AsOf, other.AsOf)
        && global::Meteroid.Equality.Equal(Balance, other.Balance)
        && global::Meteroid.Equality.Equal(Live, other.Live)
        && global::Meteroid.Equality.Equal(WalletId, other.WalletId)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AsOf));
        hash.Add(global::Meteroid.Equality.Hash(Balance));
        hash.Add(global::Meteroid.Equality.Hash(Live));
        hash.Add(global::Meteroid.Equality.Hash(WalletId));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
