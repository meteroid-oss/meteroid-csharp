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
/// How a price turns the quantity into an amount, by <c>type</c>. <c>flat</c> prices a quantity of 1
/// only; <c>dimension_rates</c>, <c>rate_card</c>, <c>levels</c>, <c>percentage</c> and <c>dynamic</c> price metered
/// usage only.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(PriceModelConverter))]
public abstract partial record PriceModel
{
    private PriceModel() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>per_unit</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record PerUnit(PerUnitModel Value) : PriceModel
    {
        /// <inheritdoc/>
        public override string Type => "per_unit";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="PerUnit"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PriceModel(PerUnitModel value) => new PerUnit(value);

    /// <summary>The <c>graduated</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Graduated(GraduatedModel Value) : PriceModel
    {
        /// <inheritdoc/>
        public override string Type => "graduated";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Graduated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PriceModel(GraduatedModel value) => new Graduated(value);

    /// <summary>The <c>volume</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Volume(VolumeModel Value) : PriceModel
    {
        /// <inheritdoc/>
        public override string Type => "volume";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Volume"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PriceModel(VolumeModel value) => new Volume(value);

    /// <summary>The <c>package</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Package(PackageModel Value) : PriceModel
    {
        /// <inheritdoc/>
        public override string Type => "package";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Package"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PriceModel(PackageModel value) => new Package(value);

    /// <summary>The <c>flat</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Flat(FlatModel Value) : PriceModel
    {
        /// <inheritdoc/>
        public override string Type => "flat";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Flat"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PriceModel(FlatModel value) => new Flat(value);

    /// <summary>The <c>dimension_rates</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record DimensionRates(DimensionRatesModel Value) : PriceModel
    {
        /// <inheritdoc/>
        public override string Type => "dimension_rates";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="DimensionRates"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PriceModel(DimensionRatesModel value) => new DimensionRates(value);

    /// <summary>The <c>rate_card</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record RateCard(RateCardModel Value) : PriceModel
    {
        /// <inheritdoc/>
        public override string Type => "rate_card";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="RateCard"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PriceModel(RateCardModel value) => new RateCard(value);

    /// <summary>The <c>levels</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Levels(LevelsModel Value) : PriceModel
    {
        /// <inheritdoc/>
        public override string Type => "levels";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Levels"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PriceModel(LevelsModel value) => new Levels(value);

    /// <summary>The <c>percentage</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Percentage(PercentageModel Value) : PriceModel
    {
        /// <inheritdoc/>
        public override string Type => "percentage";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Percentage"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PriceModel(PercentageModel value) => new Percentage(value);

    /// <summary>The <c>dynamic</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Dynamic(DynamicModel Value) : PriceModel
    {
        /// <inheritdoc/>
        public override string Type => "dynamic";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Dynamic"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PriceModel(DynamicModel value) => new Dynamic(value);

    /// <summary>The <c>legacy</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Legacy(LegacyModel Value) : PriceModel
    {
        /// <inheritdoc/>
        public override string Type => "legacy";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Legacy"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PriceModel(LegacyModel value) => new Legacy(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : PriceModel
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

internal sealed class PriceModelConverter : JsonConverter<PriceModel>
{
    public override PriceModel Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "per_unit" => new PriceModel.PerUnit(Json.Deserialize<PerUnitModel>(root, options)),
            "graduated" => new PriceModel.Graduated(Json.Deserialize<GraduatedModel>(root, options)),
            "volume" => new PriceModel.Volume(Json.Deserialize<VolumeModel>(root, options)),
            "package" => new PriceModel.Package(Json.Deserialize<PackageModel>(root, options)),
            "flat" => new PriceModel.Flat(Json.Deserialize<FlatModel>(root, options)),
            "dimension_rates" => new PriceModel.DimensionRates(Json.Deserialize<DimensionRatesModel>(root, options)),
            "rate_card" => new PriceModel.RateCard(Json.Deserialize<RateCardModel>(root, options)),
            "levels" => new PriceModel.Levels(Json.Deserialize<LevelsModel>(root, options)),
            "percentage" => new PriceModel.Percentage(Json.Deserialize<PercentageModel>(root, options)),
            "dynamic" => new PriceModel.Dynamic(Json.Deserialize<DynamicModel>(root, options)),
            "legacy" => new PriceModel.Legacy(Json.Deserialize<LegacyModel>(root, options)),
            var tag => new PriceModel.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, PriceModel value, JsonSerializerOptions options)
    {
        if (value is PriceModel.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case PriceModel.PerUnit variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PriceModel.Graduated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PriceModel.Volume variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PriceModel.Package variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PriceModel.Flat variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PriceModel.DimensionRates variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PriceModel.RateCard variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PriceModel.Levels variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PriceModel.Percentage variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PriceModel.Dynamic variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PriceModel.Legacy variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
