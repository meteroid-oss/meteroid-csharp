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
/// A merge patch. <c>prices</c> replaces every price of the charge; how it bills never changes.
/// </summary>
public sealed partial record UpdateAddOn
{
    /// <summary>
    /// 4,096 characters at most; <c>null</c> clears it.
    /// </summary>
    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> Description { get; init; }

    /// <summary>
    /// Replaces its rows: one sent the same keeps its id and history, one changed is succeeded,
    /// one left out is revoked; <c>[]</c> revokes them all.
    /// </summary>
    [JsonPropertyName("entitlements")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<IReadOnlyList<EntitlementInput>?>))]
    public MaybeUnset<IReadOnlyList<EntitlementInput>?> Entitlements { get; init; }

    /// <summary>
    /// How many a subscription may hold, 1 or more; <c>null</c>: no limit.
    /// </summary>
    [JsonPropertyName("max_instances")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<int?>))]
    public MaybeUnset<int?> MaxInstances { get; init; }

    /// <summary>
    /// 1 to 255 characters; it cannot be cleared.
    /// </summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> Name { get; init; }

    /// <summary>
    /// Replaces every price of the charge: one per currency and cadence, each <c>*</c>. Prices
    /// billing the add-on another way than it bills are refused (<c>not_expressible</c>).
    /// </summary>
    [JsonPropertyName("prices")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<IReadOnlyList<ChargePrice>?>))]
    public MaybeUnset<IReadOnlyList<ChargePrice>?> Prices { get; init; }

    /// <summary>
    /// Customers may add it themselves (portal, checkout).
    /// </summary>
    [JsonPropertyName("self_serviceable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<bool?>))]
    public MaybeUnset<bool?> SelfServiceable { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UpdateAddOn? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Description, other.Description)
        && global::Meteroid.Equality.Equal(Entitlements, other.Entitlements)
        && global::Meteroid.Equality.Equal(MaxInstances, other.MaxInstances)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Prices, other.Prices)
        && global::Meteroid.Equality.Equal(SelfServiceable, other.SelfServiceable)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Description));
        hash.Add(global::Meteroid.Equality.Hash(Entitlements));
        hash.Add(global::Meteroid.Equality.Hash(MaxInstances));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Prices));
        hash.Add(global::Meteroid.Equality.Hash(SelfServiceable));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
