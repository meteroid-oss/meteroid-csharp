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
/// An invoice line credited, by exactly one of <c>quantity</c>, <c>amount</c> and <c>sub_lines</c>.
/// </summary>
public sealed partial record CreditedLine
{
    /// <summary>
    /// An amount credited before tax, in minor units, at most what is left of the line: for a
    /// line no unit price expresses (a minimum's shortfall, usage priced in credits).
    /// </summary>
    [JsonPropertyName("amount")]
    public long? Amount { get; init; }

    /// <summary>
    /// The invoice line, by its <c>id</c> (<c>lines[].id</c> of the invoice).
    /// </summary>
    [JsonPropertyName("line")]
    public required string Line { get; init; }

    /// <summary>
    /// Units credited at the line's unit price; a line priced by tiers, a volume or a package
    /// credits what its model priced less what it prices the units kept. The note's line keeps
    /// the invoice line's <c>quantity</c> and reads the rate that amounts to: 2 of 3 units at 11.99
    /// read <c>quantity</c> 3 at <c>unit_price</c> 7.99333…, 23.98 in all.
    /// </summary>
    [JsonPropertyName("quantity")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Quantity { get; init; }

    /// <summary>
    /// Sub-lines credited; the line's other sub-lines are not.
    /// </summary>
    [JsonPropertyName("sub_lines")]
    public IReadOnlyList<CreditedSubLine>? SubLines { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreditedLine? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Amount, other.Amount)
        && global::Meteroid.Equality.Equal(Line, other.Line)
        && global::Meteroid.Equality.Equal(Quantity, other.Quantity)
        && global::Meteroid.Equality.Equal(SubLines, other.SubLines)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Amount));
        hash.Add(global::Meteroid.Equality.Hash(Line));
        hash.Add(global::Meteroid.Equality.Hash(Quantity));
        hash.Add(global::Meteroid.Equality.Hash(SubLines));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
