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
/// A merge patch of the listing: a field left out is unchanged, <c>null</c> clears it.
/// </summary>
public sealed partial record ListingPatch
{
    /// <summary>
    /// Where a sales-led plan's button leads.
    /// </summary>
    [JsonPropertyName("contact_url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> ContactUrl { get; init; }

    /// <summary>
    /// The label of the plan's button on the pricing page.
    /// </summary>
    [JsonPropertyName("cta_label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> CtaLabel { get; init; }

    /// <summary>
    /// A sales-led plan's price stays off the page.
    /// </summary>
    [JsonPropertyName("hide_price")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<bool?>))]
    public MaybeUnset<bool?> HidePrice { get; init; }

    /// <summary>
    /// Highlighted on the pricing page.
    /// </summary>
    [JsonPropertyName("popular")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<bool?>))]
    public MaybeUnset<bool?> Popular { get; init; }

    /// <summary>
    /// Sold by contacting sales: on the page, never self-serve.
    /// </summary>
    [JsonPropertyName("sales_led")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<bool?>))]
    public MaybeUnset<bool?> SalesLed { get; init; }

    /// <summary>
    /// Its rung on the self-serve ladder, 1 or more; <c>null</c> takes it off the ladder.
    /// </summary>
    [JsonPropertyName("self_serve_rank")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<int?>))]
    public MaybeUnset<int?> SelfServeRank { get; init; }

    /// <summary>
    /// A line under the plan's name on the pricing page.
    /// </summary>
    [JsonPropertyName("tagline")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> Tagline { get; init; }

    /// <summary>
    /// Left off pricing pages; still on the self-serve ladder, so its subscribers change plans as
    /// before.
    /// </summary>
    [JsonPropertyName("unlisted")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<bool?>))]
    public MaybeUnset<bool?> Unlisted { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(ListingPatch? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(ContactUrl, other.ContactUrl)
        && global::Meteroid.Equality.Equal(CtaLabel, other.CtaLabel)
        && global::Meteroid.Equality.Equal(HidePrice, other.HidePrice)
        && global::Meteroid.Equality.Equal(Popular, other.Popular)
        && global::Meteroid.Equality.Equal(SalesLed, other.SalesLed)
        && global::Meteroid.Equality.Equal(SelfServeRank, other.SelfServeRank)
        && global::Meteroid.Equality.Equal(Tagline, other.Tagline)
        && global::Meteroid.Equality.Equal(Unlisted, other.Unlisted)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(ContactUrl));
        hash.Add(global::Meteroid.Equality.Hash(CtaLabel));
        hash.Add(global::Meteroid.Equality.Hash(HidePrice));
        hash.Add(global::Meteroid.Equality.Hash(Popular));
        hash.Add(global::Meteroid.Equality.Hash(SalesLed));
        hash.Add(global::Meteroid.Equality.Hash(SelfServeRank));
        hash.Add(global::Meteroid.Equality.Hash(Tagline));
        hash.Add(global::Meteroid.Equality.Hash(Unlisted));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}
