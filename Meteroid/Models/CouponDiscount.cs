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
/// What a coupon takes off: a <c>percentage</c> or a <c>fixed</c> amount off each invoice it discounts (the
/// subscription's period invoices, never a change's adjustment invoice: an add-on, seats or a
/// plan change bought mid-period), or promotional <c>credit</c> added to the customer's balance.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(CouponDiscountConverter))]
public abstract partial record CouponDiscount
{
    private CouponDiscount() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>percentage</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Percentage(PercentageDiscount Value) : CouponDiscount
    {
        /// <inheritdoc/>
        public override string Type => "percentage";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Percentage"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator CouponDiscount(PercentageDiscount value) => new Percentage(value);

    /// <summary>The <c>fixed</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Fixed(FixedDiscount Value) : CouponDiscount
    {
        /// <inheritdoc/>
        public override string Type => "fixed";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Fixed"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator CouponDiscount(FixedDiscount value) => new Fixed(value);

    /// <summary>The <c>credit</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Credit(CreditDiscount Value) : CouponDiscount
    {
        /// <inheritdoc/>
        public override string Type => "credit";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Credit"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator CouponDiscount(CreditDiscount value) => new Credit(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : CouponDiscount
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

internal sealed class CouponDiscountConverter : JsonConverter<CouponDiscount>
{
    public override CouponDiscount Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "percentage" => new CouponDiscount.Percentage(Json.Deserialize<PercentageDiscount>(root, options)),
            "fixed" => new CouponDiscount.Fixed(Json.Deserialize<FixedDiscount>(root, options)),
            "credit" => new CouponDiscount.Credit(Json.Deserialize<CreditDiscount>(root, options)),
            var tag => new CouponDiscount.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, CouponDiscount value, JsonSerializerOptions options)
    {
        if (value is CouponDiscount.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case CouponDiscount.Percentage variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case CouponDiscount.Fixed variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case CouponDiscount.Credit variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
