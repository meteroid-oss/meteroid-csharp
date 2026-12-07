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
/// What a feature is. Its type, <c>value_type</c>, <c>counted_by</c>, <c>metric</c> and <c>credit_unit</c> are fixed
/// once created.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(FeatureTypeConverter))]
public abstract partial record FeatureType
{
    private FeatureType() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>boolean</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Boolean(BooleanFeature Value) : FeatureType
    {
        /// <inheritdoc/>
        public override string Type => "boolean";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Boolean"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator FeatureType(BooleanFeature value) => new Boolean(value);

    /// <summary>The <c>value</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record ValueVariant(ValueFeature Value) : FeatureType
    {
        /// <inheritdoc/>
        public override string Type => "value";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="ValueVariant"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator FeatureType(ValueFeature value) => new ValueVariant(value);

    /// <summary>The <c>limit</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Limit(LimitFeature Value) : FeatureType
    {
        /// <inheritdoc/>
        public override string Type => "limit";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Limit"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator FeatureType(LimitFeature value) => new Limit(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : FeatureType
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

internal sealed class FeatureTypeConverter : JsonConverter<FeatureType>
{
    public override FeatureType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "boolean" => new FeatureType.Boolean(Json.Deserialize<BooleanFeature>(root, options)),
            "value" => new FeatureType.ValueVariant(Json.Deserialize<ValueFeature>(root, options)),
            "limit" => new FeatureType.Limit(Json.Deserialize<LimitFeature>(root, options)),
            var tag => new FeatureType.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, FeatureType value, JsonSerializerOptions options)
    {
        if (value is FeatureType.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case FeatureType.Boolean variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case FeatureType.ValueVariant variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case FeatureType.Limit variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
