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
/// What the subscription the quote converts to is worth, in minor units, before tax and usage.
/// </summary>
public sealed partial record ContractValue
{
    /// <summary>
    /// A year's worth of <c>total</c>.
    /// </summary>
    [JsonPropertyName("annual")]
    public required long Annual { get; init; }

    /// <summary>
    /// <c>total</c> with the minimum commitments' shortfalls at no usage.
    /// </summary>
    [JsonPropertyName("committed_total")]
    public required long CommittedTotal { get; init; }

    /// <summary>
    /// The months valued: the term, else at least the first year and the last phase's.
    /// </summary>
    [JsonPropertyName("months")]
    public required int Months { get; init; }

    /// <summary>
    /// By phase of the price schedule; none for an open-ended last phase.
    /// </summary>
    [JsonPropertyName("phases")]
    public required IReadOnlyList<long?> Phases { get; init; }

    /// <summary>
    /// From its start to its end; absent when it has none.
    /// </summary>
    [JsonPropertyName("term_months")]
    public int? TermMonths { get; init; }

    /// <summary>The <c>total</c> property.</summary>
    [JsonPropertyName("total")]
    public required long Total { get; init; }

    /// <summary>
    /// By contract year from the start; the last one may be partial.
    /// </summary>
    [JsonPropertyName("years")]
    public required IReadOnlyList<long> Years { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(ContractValue? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Annual, other.Annual)
        && global::Meteroid.Equality.Equal(CommittedTotal, other.CommittedTotal)
        && global::Meteroid.Equality.Equal(Months, other.Months)
        && global::Meteroid.Equality.Equal(Phases, other.Phases)
        && global::Meteroid.Equality.Equal(TermMonths, other.TermMonths)
        && global::Meteroid.Equality.Equal(Total, other.Total)
        && global::Meteroid.Equality.Equal(Years, other.Years)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Annual));
        hash.Add(global::Meteroid.Equality.Hash(CommittedTotal));
        hash.Add(global::Meteroid.Equality.Hash(Months));
        hash.Add(global::Meteroid.Equality.Hash(Phases));
        hash.Add(global::Meteroid.Equality.Hash(TermMonths));
        hash.Add(global::Meteroid.Equality.Hash(Total));
        hash.Add(global::Meteroid.Equality.Hash(Years));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
