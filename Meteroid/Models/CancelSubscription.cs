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
/// A cancellation of the subscription.
/// </summary>
public sealed partial record CancelSubscription
{
    /// <summary>
    /// Ends the contract term early: a cancellation dated before the first day its term lets
    /// the subscription end, which a lock-in (<c>at_term_end</c>) refuses without it (<c>409</c>).
    /// Recorded with its reason on the subscription's activity. Refused when the term lets the
    /// subscription end then (<c>422</c>).
    /// </summary>
    [JsonPropertyName("end_term_early")]
    public EndTermEarly? EndTermEarly { get; init; }

    /// <summary>
    /// Why it is cancelled, kept with the cancellation; blank reads as none (<c>end_term_early</c>'s
    /// reason then).
    /// </summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// Required: <c>immediate</c>, <c>period_end</c> or <c>date</c> (today or later, not after the
    /// subscription's own end).
    /// </summary>
    [JsonPropertyName("when")]
    public When? When { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CancelSubscription? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(EndTermEarly, other.EndTermEarly)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(When, other.When)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(EndTermEarly));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(When));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
