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
/// What a request asks for: a feature, a plan, an add-on or a product.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(FeatureRequestItemConverter))]
public abstract partial record FeatureRequestItem
{
    private FeatureRequestItem() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>feature</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Feature(RequestedFeature Value) : FeatureRequestItem
    {
        /// <inheritdoc/>
        public override string Type => "feature";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Feature"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator FeatureRequestItem(RequestedFeature value) => new Feature(value);

    /// <summary>The <c>plan</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Plan(RequestedPlan Value) : FeatureRequestItem
    {
        /// <inheritdoc/>
        public override string Type => "plan";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Plan"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator FeatureRequestItem(RequestedPlan value) => new Plan(value);

    /// <summary>The <c>add_on</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record AddOn(RequestedAddOn Value) : FeatureRequestItem
    {
        /// <inheritdoc/>
        public override string Type => "add_on";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="AddOn"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator FeatureRequestItem(RequestedAddOn value) => new AddOn(value);

    /// <summary>The <c>product</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Product(RequestedProduct Value) : FeatureRequestItem
    {
        /// <inheritdoc/>
        public override string Type => "product";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Product"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator FeatureRequestItem(RequestedProduct value) => new Product(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : FeatureRequestItem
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

internal sealed class FeatureRequestItemConverter : JsonConverter<FeatureRequestItem>
{
    public override FeatureRequestItem Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "feature" => new FeatureRequestItem.Feature(Json.Deserialize<RequestedFeature>(root, options)),
            "plan" => new FeatureRequestItem.Plan(Json.Deserialize<RequestedPlan>(root, options)),
            "add_on" => new FeatureRequestItem.AddOn(Json.Deserialize<RequestedAddOn>(root, options)),
            "product" => new FeatureRequestItem.Product(Json.Deserialize<RequestedProduct>(root, options)),
            var tag => new FeatureRequestItem.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, FeatureRequestItem value, JsonSerializerOptions options)
    {
        if (value is FeatureRequestItem.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case FeatureRequestItem.Feature variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case FeatureRequestItem.Plan variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case FeatureRequestItem.AddOn variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case FeatureRequestItem.Product variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
