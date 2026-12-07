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
/// A promotion over a phase, as written.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(PhasePromotionConverter))]
public abstract partial record PhasePromotion
{
    private PhasePromotion() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>discount</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Discount(PhaseDiscount Value) : PhasePromotion
    {
        /// <inheritdoc/>
        public override string Type => "discount";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Discount"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PhasePromotion(PhaseDiscount value) => new Discount(value);

    /// <summary>The <c>credit</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Credit(PhaseCredit Value) : PhasePromotion
    {
        /// <inheritdoc/>
        public override string Type => "credit";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Credit"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PhasePromotion(PhaseCredit value) => new Credit(value);

    /// <summary>The <c>entitlement</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Entitlement(PhaseEntitlement Value) : PhasePromotion
    {
        /// <inheritdoc/>
        public override string Type => "entitlement";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Entitlement"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PhasePromotion(PhaseEntitlement value) => new Entitlement(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : PhasePromotion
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

internal sealed class PhasePromotionConverter : JsonConverter<PhasePromotion>
{
    public override PhasePromotion Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "discount" => new PhasePromotion.Discount(Json.Deserialize<PhaseDiscount>(root, options)),
            "credit" => new PhasePromotion.Credit(Json.Deserialize<PhaseCredit>(root, options)),
            "entitlement" => new PhasePromotion.Entitlement(Json.Deserialize<PhaseEntitlement>(root, options)),
            var tag => new PhasePromotion.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, PhasePromotion value, JsonSerializerOptions options)
    {
        if (value is PhasePromotion.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case PhasePromotion.Discount variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PhasePromotion.Credit variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PhasePromotion.Entitlement variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
