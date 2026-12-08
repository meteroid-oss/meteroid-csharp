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
/// A merge patch of the scope: a list sent replaces it.
/// </summary>
public sealed partial record CouponAppliesToPatch
{
    /// <summary>
    /// The add-ons, by id or code; replaces the list.
    /// </summary>
    [JsonPropertyName("add_ons")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<IReadOnlyList<string>?>))]
    public MaybeUnset<IReadOnlyList<string>?> AddOns { get; init; }

    /// <summary>
    /// Sent alone or with <c>products</c>, the charges it discounts are what was sent; past
    /// redemptions keep theirs.
    /// </summary>
    [JsonPropertyName("charge_kinds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<IReadOnlyList<CouponChargeKind>?>))]
    public MaybeUnset<IReadOnlyList<CouponChargeKind>?> ChargeKinds { get; init; }

    /// <summary>
    /// The plans, by id or code; replaces the list.
    /// </summary>
    [JsonPropertyName("plans")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<IReadOnlyList<string>?>))]
    public MaybeUnset<IReadOnlyList<string>?> Plans { get; init; }

    /// <summary>
    /// The products, by id or code; see <c>charge_kinds</c>.
    /// </summary>
    [JsonPropertyName("products")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<IReadOnlyList<string>?>))]
    public MaybeUnset<IReadOnlyList<string>?> Products { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CouponAppliesToPatch? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddOns, other.AddOns)
        && global::Meteroid.Equality.Equal(ChargeKinds, other.ChargeKinds)
        && global::Meteroid.Equality.Equal(Plans, other.Plans)
        && global::Meteroid.Equality.Equal(Products, other.Products)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddOns));
        hash.Add(global::Meteroid.Equality.Hash(ChargeKinds));
        hash.Add(global::Meteroid.Equality.Hash(Plans));
        hash.Add(global::Meteroid.Equality.Hash(Products));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
