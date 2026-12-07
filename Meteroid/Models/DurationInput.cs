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
/// How long something lasts, as written: <c>forever</c>, <c>days</c>, <c>months</c> or <c>until_billing_starts</c>.
/// Each use takes some of them.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(DurationInputConverter))]
public abstract partial record DurationInput
{
    private DurationInput() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>forever</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Forever(ForeverDuration Value) : DurationInput
    {
        /// <inheritdoc/>
        public override string Type => "forever";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Forever"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator DurationInput(ForeverDuration value) => new Forever(value);

    /// <summary>The <c>days</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Days(DaysDuration Value) : DurationInput
    {
        /// <inheritdoc/>
        public override string Type => "days";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Days"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator DurationInput(DaysDuration value) => new Days(value);

    /// <summary>The <c>months</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Months(MonthsDuration Value) : DurationInput
    {
        /// <inheritdoc/>
        public override string Type => "months";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Months"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator DurationInput(MonthsDuration value) => new Months(value);

    /// <summary>The <c>until_billing_starts</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record UntilBillingStarts(UntilBillingStartsDuration Value) : DurationInput
    {
        /// <inheritdoc/>
        public override string Type => "until_billing_starts";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="UntilBillingStarts"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator DurationInput(UntilBillingStartsDuration value) => new UntilBillingStarts(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : DurationInput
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

internal sealed class DurationInputConverter : JsonConverter<DurationInput>
{
    public override DurationInput Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "forever" => new DurationInput.Forever(Json.Deserialize<ForeverDuration>(root, options)),
            "days" => new DurationInput.Days(Json.Deserialize<DaysDuration>(root, options)),
            "months" => new DurationInput.Months(Json.Deserialize<MonthsDuration>(root, options)),
            "until_billing_starts" => new DurationInput.UntilBillingStarts(
                Json.Deserialize<UntilBillingStartsDuration>(root, options)
            ),
            var tag => new DurationInput.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, DurationInput value, JsonSerializerOptions options)
    {
        if (value is DurationInput.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case DurationInput.Forever variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case DurationInput.Days variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case DurationInput.Months variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case DurationInput.UntilBillingStarts variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
