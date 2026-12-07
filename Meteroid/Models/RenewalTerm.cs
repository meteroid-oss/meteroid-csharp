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
/// How the contract term renews.
/// </summary>
public sealed partial record RenewalTerm
{
    /// <summary>The <c>auto_renew</c> property.</summary>
    [JsonPropertyName("auto_renew")]
    public required bool AutoRenew { get; init; }

    /// <summary>
    /// Days before the term's end an opt-out is still taken.
    /// </summary>
    [JsonPropertyName("notice_days")]
    public required int NoticeDays { get; init; }

    /// <summary>The <c>renewal_months</c> property.</summary>
    [JsonPropertyName("renewal_months")]
    public required int RenewalMonths { get; init; }

    /// <summary>
    /// Percent added at the renewal to each fee priced by one amount.
    /// </summary>
    [JsonPropertyName("uplift_percent")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? UpliftPercent { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(RenewalTerm? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AutoRenew, other.AutoRenew)
        && global::Meteroid.Equality.Equal(NoticeDays, other.NoticeDays)
        && global::Meteroid.Equality.Equal(RenewalMonths, other.RenewalMonths)
        && global::Meteroid.Equality.Equal(UpliftPercent, other.UpliftPercent)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AutoRenew));
        hash.Add(global::Meteroid.Equality.Hash(NoticeDays));
        hash.Add(global::Meteroid.Equality.Hash(RenewalMonths));
        hash.Add(global::Meteroid.Equality.Hash(UpliftPercent));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
