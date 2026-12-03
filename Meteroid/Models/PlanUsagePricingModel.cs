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
[JsonConverter(typeof(PlanUsagePricingModelConverter))]
public abstract partial record PlanUsagePricingModel
{
    private PlanUsagePricingModel() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>PER_UNIT</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record PerUnit(PerUnitPlanPricing Value) : PlanUsagePricingModel
    {
        /// <inheritdoc/>
        public override string Type => "PER_UNIT";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="PerUnit"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PlanUsagePricingModel(PerUnitPlanPricing value) => new PerUnit(value);

    /// <summary>The <c>TIERED</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Tiered(TieredPlanPricing Value) : PlanUsagePricingModel
    {
        /// <inheritdoc/>
        public override string Type => "TIERED";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Tiered"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PlanUsagePricingModel(TieredPlanPricing value) => new Tiered(value);

    /// <summary>The <c>VOLUME</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Volume(VolumePlanPricing Value) : PlanUsagePricingModel
    {
        /// <inheritdoc/>
        public override string Type => "VOLUME";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Volume"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PlanUsagePricingModel(VolumePlanPricing value) => new Volume(value);

    /// <summary>The <c>PACKAGE</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Package(PackagePlanPricing Value) : PlanUsagePricingModel
    {
        /// <inheritdoc/>
        public override string Type => "PACKAGE";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Package"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PlanUsagePricingModel(PackagePlanPricing value) => new Package(value);

    /// <summary>The <c>MATRIX</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Matrix(MatrixPlanPricing Value) : PlanUsagePricingModel
    {
        /// <inheritdoc/>
        public override string Type => "MATRIX";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Matrix"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PlanUsagePricingModel(MatrixPlanPricing value) => new Matrix(value);

    /// <summary>The <c>RATE_CARD</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record RateCard(RateCardPlanPricing Value) : PlanUsagePricingModel
    {
        /// <inheritdoc/>
        public override string Type => "RATE_CARD";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="RateCard"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PlanUsagePricingModel(RateCardPlanPricing value) => new RateCard(value);

    /// <summary>The <c>DIMENSION_RATES</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record DimensionRates(DimensionRatesPlanPricing Value) : PlanUsagePricingModel
    {
        /// <inheritdoc/>
        public override string Type => "DIMENSION_RATES";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="DimensionRates"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PlanUsagePricingModel(DimensionRatesPlanPricing value) => new DimensionRates(value);

    /// <summary>The <c>PERCENTAGE</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Percentage(PercentagePricing Value) : PlanUsagePricingModel
    {
        /// <inheritdoc/>
        public override string Type => "PERCENTAGE";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Percentage"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PlanUsagePricingModel(PercentagePricing value) => new Percentage(value);

    /// <summary>The <c>DYNAMIC</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Dynamic(PlanUsagePricingModelDynamic Value) : PlanUsagePricingModel
    {
        /// <inheritdoc/>
        public override string Type => "DYNAMIC";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Dynamic"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PlanUsagePricingModel(PlanUsagePricingModelDynamic value) => new Dynamic(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : PlanUsagePricingModel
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

internal sealed class PlanUsagePricingModelConverter : JsonConverter<PlanUsagePricingModel>
{
    public override PlanUsagePricingModel Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "PER_UNIT" => new PlanUsagePricingModel.PerUnit(Json.Deserialize<PerUnitPlanPricing>(root, options)),
            "TIERED" => new PlanUsagePricingModel.Tiered(Json.Deserialize<TieredPlanPricing>(root, options)),
            "VOLUME" => new PlanUsagePricingModel.Volume(Json.Deserialize<VolumePlanPricing>(root, options)),
            "PACKAGE" => new PlanUsagePricingModel.Package(Json.Deserialize<PackagePlanPricing>(root, options)),
            "MATRIX" => new PlanUsagePricingModel.Matrix(Json.Deserialize<MatrixPlanPricing>(root, options)),
            "RATE_CARD" => new PlanUsagePricingModel.RateCard(Json.Deserialize<RateCardPlanPricing>(root, options)),
            "DIMENSION_RATES" => new PlanUsagePricingModel.DimensionRates(
                Json.Deserialize<DimensionRatesPlanPricing>(root, options)
            ),
            "PERCENTAGE" => new PlanUsagePricingModel.Percentage(Json.Deserialize<PercentagePricing>(root, options)),
            "DYNAMIC" => new PlanUsagePricingModel.Dynamic(
                Json.Deserialize<PlanUsagePricingModelDynamic>(root, options)
            ),
            var tag => new PlanUsagePricingModel.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, PlanUsagePricingModel value, JsonSerializerOptions options)
    {
        if (value is PlanUsagePricingModel.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case PlanUsagePricingModel.PerUnit variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PlanUsagePricingModel.Tiered variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PlanUsagePricingModel.Volume variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PlanUsagePricingModel.Package variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PlanUsagePricingModel.Matrix variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PlanUsagePricingModel.RateCard variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PlanUsagePricingModel.DimensionRates variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PlanUsagePricingModel.Percentage variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PlanUsagePricingModel.Dynamic variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
