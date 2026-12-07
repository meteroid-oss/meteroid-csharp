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
/// The contract term the quote signs (Enterprise): its subscription ends <c>term_months</c> after its
/// start, and renews by <c>renewal_months</c> when <c>auto_renew</c>.
/// </summary>
public sealed partial record QuoteTerm
{
    /// <summary>
    /// True when left out.
    /// </summary>
    [JsonPropertyName("auto_renew")]
    public bool? AutoRenew { get; init; }

    /// <summary>
    /// When it may be cancelled before its term ends; <c>anytime</c> when left out.
    /// </summary>
    [JsonPropertyName("cancellation")]
    public TermCancellation? Cancellation { get; init; }

    /// <summary>
    /// Days before a term's end an opt-out is still accepted, fewer than the term lasts
    /// (28 days a month of <c>term_months</c>); 0 when left out.
    /// </summary>
    [JsonPropertyName("notice_days")]
    public int? NoticeDays { get; init; }

    /// <summary>
    /// Each renewal's length, 1 to 120; <c>term_months</c> when left out.
    /// </summary>
    [JsonPropertyName("renewal_months")]
    public int? RenewalMonths { get; init; }

    /// <summary>
    /// 1 to 120, a whole number of every period its charges bill on.
    /// </summary>
    [JsonPropertyName("term_months")]
    public required int TermMonths { get; init; }

    /// <summary>
    /// The price rise at each renewal, in percent.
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
    public bool Equals(QuoteTerm? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AutoRenew, other.AutoRenew)
        && global::Meteroid.Equality.Equal(Cancellation, other.Cancellation)
        && global::Meteroid.Equality.Equal(NoticeDays, other.NoticeDays)
        && global::Meteroid.Equality.Equal(RenewalMonths, other.RenewalMonths)
        && global::Meteroid.Equality.Equal(TermMonths, other.TermMonths)
        && global::Meteroid.Equality.Equal(UpliftPercent, other.UpliftPercent)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AutoRenew));
        hash.Add(global::Meteroid.Equality.Hash(Cancellation));
        hash.Add(global::Meteroid.Equality.Hash(NoticeDays));
        hash.Add(global::Meteroid.Equality.Hash(RenewalMonths));
        hash.Add(global::Meteroid.Equality.Hash(TermMonths));
        hash.Add(global::Meteroid.Equality.Hash(UpliftPercent));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
