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
/// A promotion over a phase, from its start, for <c>months</c> or the whole phase: a <c>discount</c>,
/// promotional <c>credit</c> or an <c>entitlement</c>. An add-on over a phase is one of its <c>add_ons</c>,
/// never a promotion.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(PhasePromotionInputConverter))]
public abstract partial record PhasePromotionInput
{
    private PhasePromotionInput() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>discount</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Discount(PhaseDiscountInput Value) : PhasePromotionInput
    {
        /// <inheritdoc/>
        public override string Type => "discount";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Discount"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PhasePromotionInput(PhaseDiscountInput value) => new Discount(value);

    /// <summary>The <c>credit</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Credit(PhaseCreditInput Value) : PhasePromotionInput
    {
        /// <inheritdoc/>
        public override string Type => "credit";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Credit"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PhasePromotionInput(PhaseCreditInput value) => new Credit(value);

    /// <summary>The <c>entitlement</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Entitlement(PhaseEntitlementInput Value) : PhasePromotionInput
    {
        /// <inheritdoc/>
        public override string Type => "entitlement";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Entitlement"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PhasePromotionInput(PhaseEntitlementInput value) => new Entitlement(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : PhasePromotionInput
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

internal sealed class PhasePromotionInputConverter : JsonConverter<PhasePromotionInput>
{
    public override PhasePromotionInput Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "discount" => new PhasePromotionInput.Discount(Json.Deserialize<PhaseDiscountInput>(root, options)),
            "credit" => new PhasePromotionInput.Credit(Json.Deserialize<PhaseCreditInput>(root, options)),
            "entitlement" => new PhasePromotionInput.Entitlement(
                Json.Deserialize<PhaseEntitlementInput>(root, options)
            ),
            var tag => new PhasePromotionInput.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, PhasePromotionInput value, JsonSerializerOptions options)
    {
        if (value is PhasePromotionInput.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case PhasePromotionInput.Discount variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PhasePromotionInput.Credit variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PhasePromotionInput.Entitlement variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
