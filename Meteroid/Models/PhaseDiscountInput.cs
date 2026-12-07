// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>PhaseDiscountInput</c> object.</summary>
public sealed partial record PhaseDiscountInput
{
    /// <summary>
    /// Only these add-ons' lines, by code or id (or as read); the whole invoice when left out.
    /// </summary>
    [JsonPropertyName("add_ons")]
    public IReadOnlyList<PhaseDiscountInputAddOns>? AddOns { get; init; }

    /// <summary>The <c>discount</c> property.</summary>
    [JsonPropertyName("discount")]
    public required DiscountValue Discount { get; init; }

    /// <summary>
    /// 1 to 120, shorter than the phase; the whole phase when left out.
    /// </summary>
    [JsonPropertyName("months")]
    public int? Months { get; init; }

    /// <summary>
    /// <c>discount</c>: names this variant of <c>PhasePromotionInput</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "discount";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PhaseDiscountInput? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddOns, other.AddOns)
        && global::Meteroid.Equality.Equal(Discount, other.Discount)
        && global::Meteroid.Equality.Equal(Months, other.Months)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddOns));
        hash.Add(global::Meteroid.Equality.Hash(Discount));
        hash.Add(global::Meteroid.Equality.Hash(Months));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

/// <summary>
/// The <c>add_ons</c> value, one of <see cref="StringValue"/>, <see cref="CatalogRefInput"/>.
/// </summary>
/// <remarks>
/// Match on the nested variant records, or assign a variant's value directly. <see cref="Unrecognized"/>
/// holds any other JSON value, as sent by a newer API version.
/// </remarks>
[JsonConverter(typeof(PhaseDiscountInputAddOnsConverter))]
public abstract partial record PhaseDiscountInputAddOns
{
    private PhaseDiscountInputAddOns() { }

    /// <summary>A <c>string</c> value.</summary>
    /// <param name="Value">The value.</param>
    public sealed record StringValue(string Value) : PhaseDiscountInputAddOns;

    /// <summary>Wraps <paramref name="value"/> in <see cref="StringValue"/>.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator PhaseDiscountInputAddOns(string value) => new StringValue(value);

    /// <summary>The value if this is <see cref="StringValue"/>, else <c>null</c>.</summary>
    public string? AsString => this is StringValue variant ? variant.Value : default(string?);

    /// <summary>A <c>CatalogRefInput</c> value.</summary>
    /// <param name="Value">The value.</param>
    public sealed record CatalogRefInput(global::Meteroid.Models.CatalogRefInput Value) : PhaseDiscountInputAddOns;

    /// <summary>Wraps <paramref name="value"/> in <see cref="CatalogRefInput"/>.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator PhaseDiscountInputAddOns(global::Meteroid.Models.CatalogRefInput value) =>
        new CatalogRefInput(value);

    /// <summary>The value if this is <see cref="CatalogRefInput"/>, else <c>null</c>.</summary>
    public global::Meteroid.Models.CatalogRefInput? AsCatalogRefInput =>
        this is CatalogRefInput variant ? variant.Value : default(global::Meteroid.Models.CatalogRefInput?);

    /// <summary>A value of none of the known variants, kept as raw JSON.</summary>
    /// <param name="Raw">The JSON value.</param>
    public sealed record Unrecognized(JsonElement Raw) : PhaseDiscountInputAddOns
    {
        /// <inheritdoc/>
        public bool Equals(Unrecognized? other) => other is not null && global::Meteroid.Equality.Equal(Raw, other.Raw);

        /// <inheritdoc/>
        public override int GetHashCode() => global::Meteroid.Equality.Hash(Raw);
    }
}

internal sealed class PhaseDiscountInputAddOnsConverter : JsonConverter<PhaseDiscountInputAddOns>
{
    public override PhaseDiscountInputAddOns Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        if (
            global::Meteroid.UnionRules.Is(root, "object")
            && Json.TryDeserialize<global::Meteroid.Models.CatalogRefInput>(root, options, out var value0)
        )
        {
            return new PhaseDiscountInputAddOns.CatalogRefInput(value0);
        }
        if (root.ValueKind == JsonValueKind.String)
        {
            return new PhaseDiscountInputAddOns.StringValue(root.GetString()!);
        }
        return new PhaseDiscountInputAddOns.Unrecognized(root.Clone());
    }

    public override void Write(Utf8JsonWriter writer, PhaseDiscountInputAddOns value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case PhaseDiscountInputAddOns.StringValue variant:
                writer.WriteStringValue(variant.Value);
                break;
            case PhaseDiscountInputAddOns.CatalogRefInput variant:
                JsonSerializer.Serialize(
                    writer,
                    variant.Value,
                    Json.TypeInfo<global::Meteroid.Models.CatalogRefInput>(options)
                );
                break;
            case PhaseDiscountInputAddOns.Unrecognized unrecognized:
                unrecognized.Raw.WriteTo(writer);
                break;
        }
    }
}
