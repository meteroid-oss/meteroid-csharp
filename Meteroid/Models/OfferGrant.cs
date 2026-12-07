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
/// What an offer gives, for a window: a <c>discount</c>, promotional <c>credit</c>, an <c>entitlement</c> or an
/// <c>add_on</c>.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(OfferGrantConverter))]
public abstract partial record OfferGrant
{
    private OfferGrant() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>discount</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Discount(OfferDiscountGrant Value) : OfferGrant
    {
        /// <inheritdoc/>
        public override string Type => "discount";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Discount"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator OfferGrant(OfferDiscountGrant value) => new Discount(value);

    /// <summary>The <c>credit</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Credit(OfferCreditGrant Value) : OfferGrant
    {
        /// <inheritdoc/>
        public override string Type => "credit";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Credit"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator OfferGrant(OfferCreditGrant value) => new Credit(value);

    /// <summary>The <c>entitlement</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Entitlement(OfferEntitlementGrant Value) : OfferGrant
    {
        /// <inheritdoc/>
        public override string Type => "entitlement";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Entitlement"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator OfferGrant(OfferEntitlementGrant value) => new Entitlement(value);

    /// <summary>The <c>add_on</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record AddOn(OfferAddOnGrant Value) : OfferGrant
    {
        /// <inheritdoc/>
        public override string Type => "add_on";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="AddOn"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator OfferGrant(OfferAddOnGrant value) => new AddOn(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : OfferGrant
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

internal sealed class OfferGrantConverter : JsonConverter<OfferGrant>
{
    public override OfferGrant Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "discount" => new OfferGrant.Discount(Json.Deserialize<OfferDiscountGrant>(root, options)),
            "credit" => new OfferGrant.Credit(Json.Deserialize<OfferCreditGrant>(root, options)),
            "entitlement" => new OfferGrant.Entitlement(Json.Deserialize<OfferEntitlementGrant>(root, options)),
            "add_on" => new OfferGrant.AddOn(Json.Deserialize<OfferAddOnGrant>(root, options)),
            var tag => new OfferGrant.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, OfferGrant value, JsonSerializerOptions options)
    {
        if (value is OfferGrant.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case OfferGrant.Discount variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case OfferGrant.Credit variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case OfferGrant.Entitlement variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case OfferGrant.AddOn variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
