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
/// A step of the customer's way to its first payment.
/// </summary>
public sealed partial record AdoptionMilestone
{
    /// <summary>
    /// False when the step cannot apply to the customer (no quote, no seats…): it is skipped.
    /// </summary>
    [JsonPropertyName("applicable")]
    public required bool Applicable { get; init; }

    /// <summary>
    /// A built-in (<c>FIRST_INVOICE_PAID</c>) or one of yours by its code.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>
    /// <c>built_in</c>, <c>usage</c> or <c>reported</c>.
    /// </summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>The <c>name</c> property.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// When it was first reached; absent when it was not.
    /// </summary>
    [JsonPropertyName("occurred_at")]
    public string? OccurredAt { get; init; }

    /// <summary>
    /// Recorded, but not one of the steps of your adoption definition.
    /// </summary>
    [JsonPropertyName("outside_definition")]
    public required bool OutsideDefinition { get; init; }

    /// <summary>
    /// Missing it stops the customer there.
    /// </summary>
    [JsonPropertyName("required")]
    public required bool Required { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(AdoptionMilestone? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Applicable, other.Applicable)
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(Kind, other.Kind)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(OccurredAt, other.OccurredAt)
        && global::Meteroid.Equality.Equal(OutsideDefinition, other.OutsideDefinition)
        && global::Meteroid.Equality.Equal(Required, other.Required)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Applicable));
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(Kind));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(OccurredAt));
        hash.Add(global::Meteroid.Equality.Hash(OutsideDefinition));
        hash.Add(global::Meteroid.Equality.Hash(Required));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
