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
/// The refund a <c>type: refund</c> note makes as it is issued.
/// </summary>
public sealed partial record RefundInput
{
    /// <summary>The <c>method</c> property.</summary>
    [JsonPropertyName("method")]
    public required RefundMethod Method { get; init; }

    /// <summary>
    /// The invoice's payment refunded (<c>pay_…</c>, from the invoice's <c>payments</c>); by default its
    /// only settled payment the method can refund. Required when it has several.
    /// </summary>
    [JsonPropertyName("payment")]
    public string? Payment { get; init; }

    /// <summary>
    /// For <c>external</c>: the transfer's reference.
    /// </summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(RefundInput? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Method, other.Method)
        && global::Meteroid.Equality.Equal(Payment, other.Payment)
        && global::Meteroid.Equality.Equal(Reference, other.Reference)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Method));
        hash.Add(global::Meteroid.Equality.Hash(Payment));
        hash.Add(global::Meteroid.Equality.Hash(Reference));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
