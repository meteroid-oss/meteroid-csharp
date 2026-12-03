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
/// <c>customer</c>: the customer's own subscriptions bill every event. <c>type</c>: the subscriptions of the
/// resource whose key the event carries (<c>property</c>, else the type's keys, canonical first) bill
/// it; events naming no subscribed resource go to the customer's own subscriptions.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(AttributedToConverter))]
public abstract partial record AttributedTo
{
    private AttributedTo() { }

    /// <summary>The <c>kind</c> tag of this variant.</summary>
    public abstract string Kind { get; }

    /// <summary>The <c>customer</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Customer(AttributedToCustomerVariant Value) : AttributedTo
    {
        /// <inheritdoc/>
        public override string Kind => "customer";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Customer"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator AttributedTo(AttributedToCustomerVariant value) => new Customer(value);

    /// <summary>The <c>type</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Type(AttributedToTypeVariant Value) : AttributedTo
    {
        /// <inheritdoc/>
        public override string Kind => "type";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Type"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator AttributedTo(AttributedToTypeVariant value) => new Type(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>kind</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : AttributedTo
    {
        /// <inheritdoc/>
        public override string Kind => Tag;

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

internal sealed class AttributedToConverter : JsonConverter<AttributedTo>
{
    public override AttributedTo Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "kind") switch
        {
            "customer" => new AttributedTo.Customer(Json.Deserialize<AttributedToCustomerVariant>(root, options)),
            "type" => new AttributedTo.Type(Json.Deserialize<AttributedToTypeVariant>(root, options)),
            var tag => new AttributedTo.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, AttributedTo value, JsonSerializerOptions options)
    {
        if (value is AttributedTo.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case AttributedTo.Customer variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case AttributedTo.Type variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "kind", value.Kind, fields, options);
    }
}
