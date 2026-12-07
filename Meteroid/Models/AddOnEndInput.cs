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
/// What an add-on given for a window does at its end, as written: <c>remove</c>, or <c>keep</c> it paid.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(AddOnEndInputConverter))]
public abstract partial record AddOnEndInput
{
    private AddOnEndInput() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>remove</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Remove(AddOnRemoved Value) : AddOnEndInput
    {
        /// <inheritdoc/>
        public override string Type => "remove";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Remove"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator AddOnEndInput(AddOnRemoved value) => new Remove(value);

    /// <summary>The <c>keep</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Keep(AddOnKept Value) : AddOnEndInput
    {
        /// <inheritdoc/>
        public override string Type => "keep";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Keep"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator AddOnEndInput(AddOnKept value) => new Keep(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : AddOnEndInput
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

internal sealed class AddOnEndInputConverter : JsonConverter<AddOnEndInput>
{
    public override AddOnEndInput Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "remove" => new AddOnEndInput.Remove(Json.Deserialize<AddOnRemoved>(root, options)),
            "keep" => new AddOnEndInput.Keep(Json.Deserialize<AddOnKept>(root, options)),
            var tag => new AddOnEndInput.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, AddOnEndInput value, JsonSerializerOptions options)
    {
        if (value is AddOnEndInput.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case AddOnEndInput.Remove variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case AddOnEndInput.Keep variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
