// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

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

    /// <summary>The <c>BOOLEAN</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Boolean(BooleanEntitlementValue Value) : EntitlementValue
    {
        /// <inheritdoc/>
        public override string Type => "BOOLEAN";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Boolean"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator EntitlementValue(BooleanEntitlementValue value) => new Boolean(value);

    /// <summary>The <c>METERED</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Metered(MeteredEntitlementValue Value) : EntitlementValue
    {
        /// <inheritdoc/>
        public override string Type => "METERED";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Metered"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator EntitlementValue(MeteredEntitlementValue value) => new Metered(value);

    /// <summary>The <c>CONFIG</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Config(ConfigEntitlementValue Value) : EntitlementValue
    {
        /// <inheritdoc/>
        public override string Type => "CONFIG";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Config"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator EntitlementValue(ConfigEntitlementValue value) => new Config(value);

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
            "BOOLEAN" => new EntitlementValue.Boolean(Json.Deserialize<BooleanEntitlementValue>(root, options)),
            "METERED" => new EntitlementValue.Metered(Json.Deserialize<MeteredEntitlementValue>(root, options)),
            "CONFIG" => new EntitlementValue.Config(Json.Deserialize<ConfigEntitlementValue>(root, options)),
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
            case EntitlementValue.Boolean variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case EntitlementValue.Metered variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case EntitlementValue.Config variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
