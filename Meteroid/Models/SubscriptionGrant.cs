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
/// A grant of an offer applied to the subscription: what it gives (as its offer's grant), its
/// dates there, where it came from and the row it wrote.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(SubscriptionGrantConverter))]
public abstract partial record SubscriptionGrant
{
    private SubscriptionGrant() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>discount</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Discount(SubscriptionDiscountGrant Value) : SubscriptionGrant
    {
        /// <inheritdoc/>
        public override string Type => "discount";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Discount"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator SubscriptionGrant(SubscriptionDiscountGrant value) => new Discount(value);

    /// <summary>The <c>credit</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Credit(SubscriptionCreditGrant Value) : SubscriptionGrant
    {
        /// <inheritdoc/>
        public override string Type => "credit";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Credit"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator SubscriptionGrant(SubscriptionCreditGrant value) => new Credit(value);

    /// <summary>The <c>entitlement</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Entitlement(SubscriptionEntitlementGrant Value) : SubscriptionGrant
    {
        /// <inheritdoc/>
        public override string Type => "entitlement";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Entitlement"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator SubscriptionGrant(SubscriptionEntitlementGrant value) => new Entitlement(value);

    /// <summary>The <c>add_on</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record AddOn(SubscriptionAddOnGrant Value) : SubscriptionGrant
    {
        /// <inheritdoc/>
        public override string Type => "add_on";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="AddOn"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator SubscriptionGrant(SubscriptionAddOnGrant value) => new AddOn(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : SubscriptionGrant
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

internal sealed class SubscriptionGrantConverter : JsonConverter<SubscriptionGrant>
{
    public override SubscriptionGrant Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "discount" => new SubscriptionGrant.Discount(Json.Deserialize<SubscriptionDiscountGrant>(root, options)),
            "credit" => new SubscriptionGrant.Credit(Json.Deserialize<SubscriptionCreditGrant>(root, options)),
            "entitlement" => new SubscriptionGrant.Entitlement(
                Json.Deserialize<SubscriptionEntitlementGrant>(root, options)
            ),
            "add_on" => new SubscriptionGrant.AddOn(Json.Deserialize<SubscriptionAddOnGrant>(root, options)),
            var tag => new SubscriptionGrant.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, SubscriptionGrant value, JsonSerializerOptions options)
    {
        if (value is SubscriptionGrant.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case SubscriptionGrant.Discount variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case SubscriptionGrant.Credit variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case SubscriptionGrant.Entitlement variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case SubscriptionGrant.AddOn variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
