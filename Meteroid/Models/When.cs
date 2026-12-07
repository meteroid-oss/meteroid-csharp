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
/// When a change takes effect: a plan change, an amendment or a level move now or at the period's
/// end, a downgrade of plan or level at the period's end only; a cancellation also on a date. A
/// <c>when</c> the change cannot take is refused (<c>422 when_refused</c>).
/// </summary>
public sealed partial record When
{
    /// <summary>
    /// The day it takes effect, with <c>type: date</c> only (required then).
    /// </summary>
    [JsonPropertyName("date")]
    public DateOnly? Date { get; init; }

    /// <summary>
    /// When it takes effect.
    /// </summary>
    [JsonPropertyName("type")]
    public required WhenType Type { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(When? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Date, other.Date)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Date));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
