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
/// A merge patch of a plan's row: a field left out is unchanged, <c>null</c> clears it (except
/// <c>value</c>, which cannot be cleared). The feature and the level are fixed: revoke the row and
/// create another to change them.
/// </summary>
public sealed partial record UpdatePlanEntitlement
{
    /// <summary>The <c>condition</c> property.</summary>
    [JsonPropertyName("condition")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<IReadOnlyDictionary<string, IReadOnlyList<string>>?>))]
    public MaybeUnset<IReadOnlyDictionary<string, IReadOnlyList<string>>?> Condition { get; init; }

    /// <summary>The <c>policy</c> property.</summary>
    [JsonPropertyName("policy")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<Policy?>))]
    public MaybeUnset<Policy?> Policy { get; init; }

    /// <summary>The <c>reason</c> property.</summary>
    [JsonPropertyName("reason")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> Reason { get; init; }

    /// <summary>The <c>valid_from</c> property.</summary>
    [JsonPropertyName("valid_from")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<DateTimeOffset?>))]
    public MaybeUnset<DateTimeOffset?> ValidFrom { get; init; }

    /// <summary>The <c>valid_until</c> property.</summary>
    [JsonPropertyName("valid_until")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<DateTimeOffset?>))]
    public MaybeUnset<DateTimeOffset?> ValidUntil { get; init; }

    /// <summary>The <c>value</c> property.</summary>
    [JsonPropertyName("value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<EntitlementValue?>))]
    public MaybeUnset<EntitlementValue?> Value { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UpdatePlanEntitlement? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Condition, other.Condition)
        && global::Meteroid.Equality.Equal(Policy, other.Policy)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(ValidFrom, other.ValidFrom)
        && global::Meteroid.Equality.Equal(ValidUntil, other.ValidUntil)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Condition));
        hash.Add(global::Meteroid.Equality.Hash(Policy));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(ValidFrom));
        hash.Add(global::Meteroid.Equality.Hash(ValidUntil));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
