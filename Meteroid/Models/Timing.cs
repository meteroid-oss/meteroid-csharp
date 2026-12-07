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
/// When a charge bills. Left out of a request, a metered charge bills recurring in arrears
/// (in advance when priced in levels), any other recurring in advance.
/// </summary>
public sealed partial record Timing
{
    /// <summary>
    /// At the start of the period, or at its end. A one-time charge, seats and usage levels
    /// bill in advance; other usage in arrears.
    /// </summary>
    [JsonPropertyName("billing")]
    public required Billing Billing { get; init; }

    /// <summary>
    /// Each period, or once.
    /// </summary>
    [JsonPropertyName("recurrence")]
    public required Recurrence Recurrence { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Timing? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Billing, other.Billing)
        && global::Meteroid.Equality.Equal(Recurrence, other.Recurrence)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Billing));
        hash.Add(global::Meteroid.Equality.Hash(Recurrence));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
