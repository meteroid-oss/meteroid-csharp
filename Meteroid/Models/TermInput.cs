// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>TermInput</c> object.</summary>
public sealed partial record TermInput
{
    /// <summary>The <c>auto_renew</c> property.</summary>
    [JsonPropertyName("auto_renew")]
    public required bool AutoRenew { get; init; }

    /// <summary>
    /// When it may be cancelled before the term ends; the term's own when left out. A lock-in
    /// or an early-termination fee other than the term's needs full contract terms.
    /// </summary>
    [JsonPropertyName("cancellation")]
    public TermCancellation? Cancellation { get; init; }

    /// <summary>
    /// Days before the term's end an opt-out is still taken, at most 366.
    /// </summary>
    [JsonPropertyName("notice_days")]
    public int? NoticeDays { get; init; }

    /// <summary>
    /// Each renewal's length.
    /// </summary>
    [JsonPropertyName("renewal_months")]
    public int? RenewalMonths { get; init; }

    /// <summary>
    /// A renewal after today.
    /// </summary>
    [JsonPropertyName("term_end")]
    public required DateOnly TermEnd { get; init; }

    /// <summary>
    /// Prices raised by this percentage at each renewal.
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
    public bool Equals(TermInput? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AutoRenew, other.AutoRenew)
        && global::Meteroid.Equality.Equal(Cancellation, other.Cancellation)
        && global::Meteroid.Equality.Equal(NoticeDays, other.NoticeDays)
        && global::Meteroid.Equality.Equal(RenewalMonths, other.RenewalMonths)
        && global::Meteroid.Equality.Equal(TermEnd, other.TermEnd)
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
        hash.Add(global::Meteroid.Equality.Hash(TermEnd));
        hash.Add(global::Meteroid.Equality.Hash(UpliftPercent));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
