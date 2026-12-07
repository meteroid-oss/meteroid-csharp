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
/// The subscription's dates. Days are ISO 8601 dates, moments RFC 3339.
/// </summary>
public sealed partial record Dates
{
    /// <summary>
    /// When it was first activated (its start, its checkout or a manual activation); absent
    /// before.
    /// </summary>
    [JsonPropertyName("activated_at")]
    public DateTimeOffset? ActivatedAt { get; init; }

    /// <summary>
    /// When it is billed from: its start, after a free trial.
    /// </summary>
    [JsonPropertyName("billing_start_date")]
    public DateOnly? BillingStartDate { get; init; }

    /// <summary>
    /// When it ends, the <c>end_date</c> it holds; none: until cancelled.
    /// </summary>
    [JsonPropertyName("end_date")]
    public DateOnly? EndDate { get; init; }

    /// <summary>
    /// When it ended (cancelled, completed).
    /// </summary>
    [JsonPropertyName("ended_at")]
    public DateTimeOffset? EndedAt { get; init; }

    /// <summary>
    /// When its benefits start, a trial included: the <c>start_date</c> it was created with, a UTC
    /// day.
    /// </summary>
    [JsonPropertyName("start_date")]
    public required DateOnly StartDate { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Dates? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(ActivatedAt, other.ActivatedAt)
        && global::Meteroid.Equality.Equal(BillingStartDate, other.BillingStartDate)
        && global::Meteroid.Equality.Equal(EndDate, other.EndDate)
        && global::Meteroid.Equality.Equal(EndedAt, other.EndedAt)
        && global::Meteroid.Equality.Equal(StartDate, other.StartDate)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(ActivatedAt));
        hash.Add(global::Meteroid.Equality.Hash(BillingStartDate));
        hash.Add(global::Meteroid.Equality.Hash(EndDate));
        hash.Add(global::Meteroid.Equality.Hash(EndedAt));
        hash.Add(global::Meteroid.Equality.Hash(StartDate));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
