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
/// A merge patch of the amount, the thresholds, the action or <c>notify_customer</c>; the currency
/// and <c>set_by</c> are fixed at creation. No field can be removed (<c>null</c>).
/// </summary>
public sealed partial record UpdateSpendLimit
{
    /// <summary>The <c>action</c> property.</summary>
    [JsonPropertyName("action")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<SpendLimitAction?>))]
    public MaybeUnset<SpendLimitAction?> Action { get; init; }

    /// <summary>
    /// In minor units of the limit's currency.
    /// </summary>
    [JsonPropertyName("amount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<long?>))]
    public MaybeUnset<long?> Amount { get; init; }

    /// <summary>
    /// Required: the <c>version</c> you read. A limit changed since (by the customer, from the
    /// portal) is refused with 409.
    /// </summary>
    [JsonPropertyName("expected_version")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<int?>))]
    public MaybeUnset<int?> ExpectedVersion { get; init; }

    /// <summary>The <c>notify_customer</c> property.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<bool?>))]
    public MaybeUnset<bool?> NotifyCustomer { get; init; }

    /// <summary>
    /// Whole percents of the amount (1 to 1000, at most 10), replacing the list.
    /// </summary>
    [JsonPropertyName("threshold_percents")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<IReadOnlyList<string>?>))]
    public MaybeUnset<IReadOnlyList<string>?> ThresholdPercents { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UpdateSpendLimit? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Action, other.Action)
        && global::Meteroid.Equality.Equal(Amount, other.Amount)
        && global::Meteroid.Equality.Equal(ExpectedVersion, other.ExpectedVersion)
        && global::Meteroid.Equality.Equal(NotifyCustomer, other.NotifyCustomer)
        && global::Meteroid.Equality.Equal(ThresholdPercents, other.ThresholdPercents)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Action));
        hash.Add(global::Meteroid.Equality.Hash(Amount));
        hash.Add(global::Meteroid.Equality.Hash(ExpectedVersion));
        hash.Add(global::Meteroid.Equality.Hash(NotifyCustomer));
        hash.Add(global::Meteroid.Equality.Hash(ThresholdPercents));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
