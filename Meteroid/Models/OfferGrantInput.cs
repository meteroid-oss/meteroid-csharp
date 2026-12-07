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
/// A grant written: a <c>discount</c>, promotional <c>credit</c>, an <c>entitlement</c> or an <c>add_on</c>, naming
/// features and add-ons by code or id.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(OfferGrantInputConverter))]
public abstract partial record OfferGrantInput
{
    private OfferGrantInput() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>discount</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Discount(OfferDiscountGrantInput Value) : OfferGrantInput
    {
        /// <inheritdoc/>
        public override string Type => "discount";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Discount"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator OfferGrantInput(OfferDiscountGrantInput value) => new Discount(value);

    /// <summary>The <c>credit</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Credit(OfferCreditGrantInput Value) : OfferGrantInput
    {
        /// <inheritdoc/>
        public override string Type => "credit";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Credit"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator OfferGrantInput(OfferCreditGrantInput value) => new Credit(value);

    /// <summary>The <c>entitlement</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Entitlement(OfferEntitlementGrantInput Value) : OfferGrantInput
    {
        /// <inheritdoc/>
        public override string Type => "entitlement";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Entitlement"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator OfferGrantInput(OfferEntitlementGrantInput value) => new Entitlement(value);

    /// <summary>The <c>add_on</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record AddOn(OfferAddOnGrantInput Value) : OfferGrantInput
    {
        /// <inheritdoc/>
        public override string Type => "add_on";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="AddOn"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator OfferGrantInput(OfferAddOnGrantInput value) => new AddOn(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : OfferGrantInput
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

internal sealed class OfferGrantInputConverter : JsonConverter<OfferGrantInput>
{
    public override OfferGrantInput Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "discount" => new OfferGrantInput.Discount(Json.Deserialize<OfferDiscountGrantInput>(root, options)),
            "credit" => new OfferGrantInput.Credit(Json.Deserialize<OfferCreditGrantInput>(root, options)),
            "entitlement" => new OfferGrantInput.Entitlement(
                Json.Deserialize<OfferEntitlementGrantInput>(root, options)
            ),
            "add_on" => new OfferGrantInput.AddOn(Json.Deserialize<OfferAddOnGrantInput>(root, options)),
            var tag => new OfferGrantInput.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, OfferGrantInput value, JsonSerializerOptions options)
    {
        if (value is OfferGrantInput.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case OfferGrantInput.Discount variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case OfferGrantInput.Credit variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case OfferGrantInput.Entitlement variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case OfferGrantInput.AddOn variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
