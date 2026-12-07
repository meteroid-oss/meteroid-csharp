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
/// How many units a charge bills, by <c>type</c>: <c>fixed</c>, a count set on the plan; <c>managed</c>, a
/// count each subscription holds and changes (seats); <c>metered</c>, the usage a metric measures.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(QuantityConverter))]
public abstract partial record Quantity
{
    private Quantity() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>fixed</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Fixed(FixedQuantity Value) : Quantity
    {
        /// <inheritdoc/>
        public override string Type => "fixed";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Fixed"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator Quantity(FixedQuantity value) => new Fixed(value);

    /// <summary>The <c>managed</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Managed(ManagedQuantityRef Value) : Quantity
    {
        /// <inheritdoc/>
        public override string Type => "managed";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Managed"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator Quantity(ManagedQuantityRef value) => new Managed(value);

    /// <summary>The <c>metered</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Metered(MeteredQuantity Value) : Quantity
    {
        /// <inheritdoc/>
        public override string Type => "metered";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Metered"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator Quantity(MeteredQuantity value) => new Metered(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : Quantity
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

internal sealed class QuantityConverter : JsonConverter<Quantity>
{
    public override Quantity Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "fixed" => new Quantity.Fixed(Json.Deserialize<FixedQuantity>(root, options)),
            "managed" => new Quantity.Managed(Json.Deserialize<ManagedQuantityRef>(root, options)),
            "metered" => new Quantity.Metered(Json.Deserialize<MeteredQuantity>(root, options)),
            var tag => new Quantity.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, Quantity value, JsonSerializerOptions options)
    {
        if (value is Quantity.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case Quantity.Fixed variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case Quantity.Managed variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case Quantity.Metered variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
