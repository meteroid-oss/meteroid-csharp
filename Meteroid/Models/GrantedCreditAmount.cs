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
/// What the owner's credit charges of one kind grant of the unit.
/// </summary>
public sealed partial record GrantedCreditAmount
{
    /// <summary>
    /// Credits, the charges' sum; absent when it varies.
    /// </summary>
    [JsonPropertyName("amount")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Amount { get; init; }

    /// <summary>
    /// How often they are granted, as every price granting them bills; absent for those granted
    /// once, or when the prices differ (<c>cadence_varies</c>).
    /// </summary>
    [JsonPropertyName("cadence")]
    public Cadence? Cadence { get; init; }

    /// <summary>The <c>cadence_varies</c> property.</summary>
    [JsonPropertyName("cadence_varies")]
    public required bool CadenceVaries { get; init; }

    /// <summary>
    /// When they expire, as every price granting them says; absent when they never expire, or
    /// when the prices differ (<c>expiry_varies</c>).
    /// </summary>
    [JsonPropertyName("expires_after")]
    public Expiry? ExpiresAfter { get; init; }

    /// <summary>The <c>expiry_varies</c> property.</summary>
    [JsonPropertyName("expiry_varies")]
    public required bool ExpiryVaries { get; init; }

    /// <summary>
    /// Why the dashboard does not edit them from the grant; absent, it does. Through the API,
    /// edit the charge.
    /// </summary>
    [JsonPropertyName("locked")]
    public CreditsLocked? Locked { get; init; }

    /// <summary>
    /// A price of the charges is not zero: a credit pack, rather than included credits.
    /// </summary>
    [JsonPropertyName("paid")]
    public required bool Paid { get; init; }

    /// <summary>
    /// The credits differ between the charge's prices: no single amount.
    /// </summary>
    [JsonPropertyName("varies")]
    public required bool Varies { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(GrantedCreditAmount? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Amount, other.Amount)
        && global::Meteroid.Equality.Equal(Cadence, other.Cadence)
        && global::Meteroid.Equality.Equal(CadenceVaries, other.CadenceVaries)
        && global::Meteroid.Equality.Equal(ExpiresAfter, other.ExpiresAfter)
        && global::Meteroid.Equality.Equal(ExpiryVaries, other.ExpiryVaries)
        && global::Meteroid.Equality.Equal(Locked, other.Locked)
        && global::Meteroid.Equality.Equal(Paid, other.Paid)
        && global::Meteroid.Equality.Equal(Varies, other.Varies)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Amount));
        hash.Add(global::Meteroid.Equality.Hash(Cadence));
        hash.Add(global::Meteroid.Equality.Hash(CadenceVaries));
        hash.Add(global::Meteroid.Equality.Hash(ExpiresAfter));
        hash.Add(global::Meteroid.Equality.Hash(ExpiryVaries));
        hash.Add(global::Meteroid.Equality.Hash(Locked));
        hash.Add(global::Meteroid.Equality.Hash(Paid));
        hash.Add(global::Meteroid.Equality.Hash(Varies));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
