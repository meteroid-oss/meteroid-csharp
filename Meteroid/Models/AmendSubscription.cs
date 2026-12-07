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
/// Changes to a subscription's charges and add-ons, its plan kept.
/// </summary>
public sealed partial record AmendSubscription
{
    /// <summary>
    /// Add-ons added, held at another quantity or removed.
    /// </summary>
    [JsonPropertyName("add_ons")]
    public AddOnChanges? AddOns { get; init; }

    /// <summary>
    /// Charges added, repriced or removed.
    /// </summary>
    [JsonPropertyName("charges")]
    public ChargeChanges? Charges { get; init; }

    /// <summary>
    /// Required: <c>immediate</c> or <c>period_end</c>.
    /// </summary>
    [JsonPropertyName("when")]
    public When? When { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(AmendSubscription? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddOns, other.AddOns)
        && global::Meteroid.Equality.Equal(Charges, other.Charges)
        && global::Meteroid.Equality.Equal(When, other.When)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddOns));
        hash.Add(global::Meteroid.Equality.Hash(Charges));
        hash.Add(global::Meteroid.Equality.Hash(When));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
