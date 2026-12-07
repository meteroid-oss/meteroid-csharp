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
/// What a discount takes off each invoice: a <c>percentage</c>, or a <c>fixed</c> amount.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(DiscountValueConverter))]
public abstract partial record DiscountValue
{
    private DiscountValue() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>percentage</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Percentage(PercentageDiscount Value) : DiscountValue
    {
        /// <inheritdoc/>
        public override string Type => "percentage";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Percentage"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator DiscountValue(PercentageDiscount value) => new Percentage(value);

    /// <summary>The <c>fixed</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Fixed(FixedDiscount Value) : DiscountValue
    {
        /// <inheritdoc/>
        public override string Type => "fixed";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Fixed"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator DiscountValue(FixedDiscount value) => new Fixed(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : DiscountValue
    {
        /// <inheritdoc/>
        public override string Type => Tag;

        /// <inheritdoc/>
        public bool Equals(Unrecognized? other) =>
            other is not null
            && base.Equals(other)
            && Tag == other.Tag
            && global::Meteroid.Equality.Equal(Raw, other.Raw);

        /// <inheritdoc/>
        public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), Tag);
    }
}

internal sealed class DiscountValueConverter : JsonConverter<DiscountValue>
{
    public override DiscountValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "percentage" => new DiscountValue.Percentage(Json.Deserialize<PercentageDiscount>(root, options)),
            "fixed" => new DiscountValue.Fixed(Json.Deserialize<FixedDiscount>(root, options)),
            var tag => new DiscountValue.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, DiscountValue value, JsonSerializerOptions options)
    {
        if (value is DiscountValue.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case DiscountValue.Percentage variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case DiscountValue.Fixed variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
