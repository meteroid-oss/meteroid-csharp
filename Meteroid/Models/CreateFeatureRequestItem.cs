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
/// What to ask for: a feature, a plan, an add-on or a product.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(CreateFeatureRequestItemConverter))]
public abstract partial record CreateFeatureRequestItem
{
    private CreateFeatureRequestItem() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>feature</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Feature(RequestFeature Value) : CreateFeatureRequestItem
    {
        /// <inheritdoc/>
        public override string Type => "feature";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Feature"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator CreateFeatureRequestItem(RequestFeature value) => new Feature(value);

    /// <summary>The <c>plan</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Plan(RequestPlan Value) : CreateFeatureRequestItem
    {
        /// <inheritdoc/>
        public override string Type => "plan";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Plan"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator CreateFeatureRequestItem(RequestPlan value) => new Plan(value);

    /// <summary>The <c>add_on</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record AddOn(RequestAddOn Value) : CreateFeatureRequestItem
    {
        /// <inheritdoc/>
        public override string Type => "add_on";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="AddOn"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator CreateFeatureRequestItem(RequestAddOn value) => new AddOn(value);

    /// <summary>The <c>product</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Product(RequestProduct Value) : CreateFeatureRequestItem
    {
        /// <inheritdoc/>
        public override string Type => "product";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Product"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator CreateFeatureRequestItem(RequestProduct value) => new Product(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : CreateFeatureRequestItem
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

internal sealed class CreateFeatureRequestItemConverter : JsonConverter<CreateFeatureRequestItem>
{
    public override CreateFeatureRequestItem Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "feature" => new CreateFeatureRequestItem.Feature(Json.Deserialize<RequestFeature>(root, options)),
            "plan" => new CreateFeatureRequestItem.Plan(Json.Deserialize<RequestPlan>(root, options)),
            "add_on" => new CreateFeatureRequestItem.AddOn(Json.Deserialize<RequestAddOn>(root, options)),
            "product" => new CreateFeatureRequestItem.Product(Json.Deserialize<RequestProduct>(root, options)),
            var tag => new CreateFeatureRequestItem.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, CreateFeatureRequestItem value, JsonSerializerOptions options)
    {
        if (value is CreateFeatureRequestItem.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case CreateFeatureRequestItem.Feature variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case CreateFeatureRequestItem.Plan variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case CreateFeatureRequestItem.AddOn variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case CreateFeatureRequestItem.Product variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
