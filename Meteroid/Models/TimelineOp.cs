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
/// One edit of a batch, applied in order; the first refused refuses the batch.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(TimelineOpConverter))]
public abstract partial record TimelineOp
{
    private TimelineOp() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>set_phases</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record SetPhases(TimelineOpSetPhasesVariant Value) : TimelineOp
    {
        /// <inheritdoc/>
        public override string Type => "set_phases";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="SetPhases"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TimelineOp(TimelineOpSetPhasesVariant value) => new SetPhases(value);

    /// <summary>The <c>add_add_on</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record AddAddOn(TimelineOpAddAddOnVariant Value) : TimelineOp
    {
        /// <inheritdoc/>
        public override string Type => "add_add_on";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="AddAddOn"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TimelineOp(TimelineOpAddAddOnVariant value) => new AddAddOn(value);

    /// <summary>The <c>add_discount</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record AddDiscount(TimelineOpAddDiscountVariant Value) : TimelineOp
    {
        /// <inheritdoc/>
        public override string Type => "add_discount";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="AddDiscount"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TimelineOp(TimelineOpAddDiscountVariant value) => new AddDiscount(value);

    /// <summary>The <c>remove</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Remove(TimelineOpRemoveVariant Value) : TimelineOp
    {
        /// <inheritdoc/>
        public override string Type => "remove";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Remove"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TimelineOp(TimelineOpRemoveVariant value) => new Remove(value);

    /// <summary>The <c>set_term</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record SetTerm(TimelineOpSetTermVariant Value) : TimelineOp
    {
        /// <inheritdoc/>
        public override string Type => "set_term";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="SetTerm"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TimelineOp(TimelineOpSetTermVariant value) => new SetTerm(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : TimelineOp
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

internal sealed class TimelineOpConverter : JsonConverter<TimelineOp>
{
    public override TimelineOp Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "set_phases" => new TimelineOp.SetPhases(Json.Deserialize<TimelineOpSetPhasesVariant>(root, options)),
            "add_add_on" => new TimelineOp.AddAddOn(Json.Deserialize<TimelineOpAddAddOnVariant>(root, options)),
            "add_discount" => new TimelineOp.AddDiscount(Json.Deserialize<TimelineOpAddDiscountVariant>(root, options)),
            "remove" => new TimelineOp.Remove(Json.Deserialize<TimelineOpRemoveVariant>(root, options)),
            "set_term" => new TimelineOp.SetTerm(Json.Deserialize<TimelineOpSetTermVariant>(root, options)),
            var tag => new TimelineOp.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, TimelineOp value, JsonSerializerOptions options)
    {
        if (value is TimelineOp.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case TimelineOp.SetPhases variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case TimelineOp.AddAddOn variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case TimelineOp.AddDiscount variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case TimelineOp.Remove variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case TimelineOp.SetTerm variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
