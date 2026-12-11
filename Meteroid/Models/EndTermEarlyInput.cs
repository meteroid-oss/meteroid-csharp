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
/// An operator ending a contract term before the day it lets the subscription end.
/// </summary>
public sealed partial record EndTermEarlyInput
{
    /// <summary>
    /// Why the term ends early, 1 to 500 characters; kept with the cancellation and recorded on
    /// the subscription's activity.
    /// </summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    /// <summary>
    /// Give back the unused time billed in advance for the period it ends in, which an early
    /// ending keeps otherwise.
    /// </summary>
    [JsonPropertyName("refund_unused")]
    public bool? RefundUnused { get; init; }

    /// <summary>
    /// Bill neither the early-termination fee nor the milestones of the payment schedule not
    /// billed yet.
    /// </summary>
    [JsonPropertyName("waive_charges")]
    public bool? WaiveCharges { get; init; }

    /// <summary>
    /// Required: <c>immediate</c>, <c>period_end</c> or <c>date</c>, as a cancellation's.
    /// </summary>
    [JsonPropertyName("when")]
    public When? When { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(EndTermEarlyInput? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(RefundUnused, other.RefundUnused)
        && global::Meteroid.Equality.Equal(WaiveCharges, other.WaiveCharges)
        && global::Meteroid.Equality.Equal(When, other.When)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(RefundUnused));
        hash.Add(global::Meteroid.Equality.Hash(WaiveCharges));
        hash.Add(global::Meteroid.Equality.Hash(When));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
