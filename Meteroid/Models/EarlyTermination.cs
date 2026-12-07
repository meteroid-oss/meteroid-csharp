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
/// What ending the contract term early bills, on the final invoice beside the period's charges
/// (<c>documents</c>).
/// </summary>
public sealed partial record EarlyTermination
{
    /// <summary>
    /// The term's cancellation policy.
    /// </summary>
    [JsonPropertyName("cancellation")]
    public required TermCancellation Cancellation { get; init; }

    /// <summary>
    /// The early-termination fee billed; absent when the policy bills none or it is waived.
    /// </summary>
    [JsonPropertyName("fee")]
    public Money? Fee { get; init; }

    /// <summary>
    /// The first day the term lets the subscription end.
    /// </summary>
    [JsonPropertyName("free_on")]
    public required DateOnly FreeOn { get; init; }

    /// <summary>
    /// The milestones of the payment schedule not billed yet, billed on the ending; 0 when
    /// waived.
    /// </summary>
    [JsonPropertyName("milestones")]
    public required Money Milestones { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(EarlyTermination? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Cancellation, other.Cancellation)
        && global::Meteroid.Equality.Equal(Fee, other.Fee)
        && global::Meteroid.Equality.Equal(FreeOn, other.FreeOn)
        && global::Meteroid.Equality.Equal(Milestones, other.Milestones)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Cancellation));
        hash.Add(global::Meteroid.Equality.Hash(Fee));
        hash.Add(global::Meteroid.Equality.Hash(FreeOn));
        hash.Add(global::Meteroid.Equality.Hash(Milestones));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
