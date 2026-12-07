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
/// A plan's start offer written: its own, or a catalog offer.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(PlanOfferInputConverter))]
public abstract partial record PlanOfferInput
{
    private PlanOfferInput() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>own</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Own(PlanOwnOffer Value) : PlanOfferInput
    {
        /// <inheritdoc/>
        public override string Type => "own";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Own"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PlanOfferInput(PlanOwnOffer value) => new Own(value);

    /// <summary>The <c>catalog</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Catalog(PlanCatalogOffer Value) : PlanOfferInput
    {
        /// <inheritdoc/>
        public override string Type => "catalog";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Catalog"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PlanOfferInput(PlanCatalogOffer value) => new Catalog(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : PlanOfferInput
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

internal sealed class PlanOfferInputConverter : JsonConverter<PlanOfferInput>
{
    public override PlanOfferInput Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "own" => new PlanOfferInput.Own(Json.Deserialize<PlanOwnOffer>(root, options)),
            "catalog" => new PlanOfferInput.Catalog(Json.Deserialize<PlanCatalogOffer>(root, options)),
            var tag => new PlanOfferInput.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, PlanOfferInput value, JsonSerializerOptions options)
    {
        if (value is PlanOfferInput.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case PlanOfferInput.Own variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PlanOfferInput.Catalog variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
