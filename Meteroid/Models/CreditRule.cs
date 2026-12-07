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
/// The rule in effect for usage priced in one credit unit: the version's own, or the one a feature
/// counted from the unit sets with its <c>at_limit</c> (<c>allow_and_bill</c> keeps the version's cap on
/// the unit). A customer's wallet can override it.
/// </summary>
public sealed partial record CreditRule
{
    /// <summary>
    /// What the usage does once the credit runs out.
    /// </summary>
    [JsonPropertyName("at_zero")]
    public required AtZero AtZero { get; init; }

    /// <summary>
    /// <c>allow_and_bill</c> only: credits invoiced past zero per billing period, then refused;
    /// absent: no cap.
    /// </summary>
    [JsonPropertyName("cap")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Cap { get; init; }

    /// <summary>
    /// The credit unit, by code.
    /// </summary>
    [JsonPropertyName("credit_unit")]
    public required string CreditUnit { get; init; }

    /// <summary>
    /// The feature counted from the unit that sets the rule, by code; absent: the version's own.
    /// </summary>
    [JsonPropertyName("set_by")]
    public string? SetBy { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreditRule? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AtZero, other.AtZero)
        && global::Meteroid.Equality.Equal(Cap, other.Cap)
        && global::Meteroid.Equality.Equal(CreditUnit, other.CreditUnit)
        && global::Meteroid.Equality.Equal(SetBy, other.SetBy)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AtZero));
        hash.Add(global::Meteroid.Equality.Hash(Cap));
        hash.Add(global::Meteroid.Equality.Hash(CreditUnit));
        hash.Add(global::Meteroid.Equality.Hash(SetBy));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
