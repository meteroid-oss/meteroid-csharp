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
/// The value a row gives, of the feature's type. A boolean takes <c>on</c> or <c>off</c>. A limit takes
/// <c>limit</c>, <c>unlimited</c> or <c>off</c>: <c>off</c> means not entitled at all, while a limit of 0 is
/// entitled to none. A limit counted from credits takes <c>on</c> or <c>off</c>: its amount is the
/// customer's balance. A value feature takes <c>number</c>, <c>text</c> (also a select's option) or <c>json</c>.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(EntitlementValueConverter))]
public abstract partial record EntitlementValue
{
    private EntitlementValue() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>on</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record On(OnValue Value) : EntitlementValue
    {
        /// <inheritdoc/>
        public override string Type => "on";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="On"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator EntitlementValue(OnValue value) => new On(value);

    /// <summary>The <c>off</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Off(OffValue Value) : EntitlementValue
    {
        /// <inheritdoc/>
        public override string Type => "off";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Off"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator EntitlementValue(OffValue value) => new Off(value);

    /// <summary>The <c>limit</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Limit(LimitValue Value) : EntitlementValue
    {
        /// <inheritdoc/>
        public override string Type => "limit";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Limit"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator EntitlementValue(LimitValue value) => new Limit(value);

    /// <summary>The <c>unlimited</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Unlimited(UnlimitedValue Value) : EntitlementValue
    {
        /// <inheritdoc/>
        public override string Type => "unlimited";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Unlimited"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator EntitlementValue(UnlimitedValue value) => new Unlimited(value);

    /// <summary>The <c>number</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Number(NumberValue Value) : EntitlementValue
    {
        /// <inheritdoc/>
        public override string Type => "number";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Number"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator EntitlementValue(NumberValue value) => new Number(value);

    /// <summary>The <c>text</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Text(TextValue Value) : EntitlementValue
    {
        /// <inheritdoc/>
        public override string Type => "text";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Text"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator EntitlementValue(TextValue value) => new Text(value);

    /// <summary>The <c>json</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Json(JsonValueModel Value) : EntitlementValue
    {
        /// <inheritdoc/>
        public override string Type => "json";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Json"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator EntitlementValue(JsonValueModel value) => new Json(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : EntitlementValue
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

internal sealed class EntitlementValueConverter : JsonConverter<EntitlementValue>
{
    public override EntitlementValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "on" => new EntitlementValue.On(Json.Deserialize<OnValue>(root, options)),
            "off" => new EntitlementValue.Off(Json.Deserialize<OffValue>(root, options)),
            "limit" => new EntitlementValue.Limit(Json.Deserialize<LimitValue>(root, options)),
            "unlimited" => new EntitlementValue.Unlimited(Json.Deserialize<UnlimitedValue>(root, options)),
            "number" => new EntitlementValue.Number(Json.Deserialize<NumberValue>(root, options)),
            "text" => new EntitlementValue.Text(Json.Deserialize<TextValue>(root, options)),
            "json" => new EntitlementValue.Json(Json.Deserialize<JsonValueModel>(root, options)),
            var tag => new EntitlementValue.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, EntitlementValue value, JsonSerializerOptions options)
    {
        if (value is EntitlementValue.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case EntitlementValue.On variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case EntitlementValue.Off variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case EntitlementValue.Limit variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case EntitlementValue.Unlimited variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case EntitlementValue.Number variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case EntitlementValue.Text variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case EntitlementValue.Json variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
