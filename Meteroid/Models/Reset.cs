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
/// When the usage counted against a limit starts again from zero.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(ResetConverter))]
public abstract partial record Reset
{
    private Reset() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>billing_cycle</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record BillingCycle(BillingCycleReset Value) : Reset
    {
        /// <inheritdoc/>
        public override string Type => "billing_cycle";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="BillingCycle"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator Reset(BillingCycleReset value) => new BillingCycle(value);

    /// <summary>The <c>never</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Never(NeverReset Value) : Reset
    {
        /// <inheritdoc/>
        public override string Type => "never";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Never"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator Reset(NeverReset value) => new Never(value);

    /// <summary>The <c>calendar</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Calendar(CalendarReset Value) : Reset
    {
        /// <inheritdoc/>
        public override string Type => "calendar";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Calendar"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator Reset(CalendarReset value) => new Calendar(value);

    /// <summary>The <c>fixed_window</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record FixedWindow(FixedWindowReset Value) : Reset
    {
        /// <inheritdoc/>
        public override string Type => "fixed_window";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="FixedWindow"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator Reset(FixedWindowReset value) => new FixedWindow(value);

    /// <summary>The <c>sliding_window</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record SlidingWindow(SlidingWindowReset Value) : Reset
    {
        /// <inheritdoc/>
        public override string Type => "sliding_window";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="SlidingWindow"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator Reset(SlidingWindowReset value) => new SlidingWindow(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : Reset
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

internal sealed class ResetConverter : JsonConverter<Reset>
{
    public override Reset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "billing_cycle" => new Reset.BillingCycle(Json.Deserialize<BillingCycleReset>(root, options)),
            "never" => new Reset.Never(Json.Deserialize<NeverReset>(root, options)),
            "calendar" => new Reset.Calendar(Json.Deserialize<CalendarReset>(root, options)),
            "fixed_window" => new Reset.FixedWindow(Json.Deserialize<FixedWindowReset>(root, options)),
            "sliding_window" => new Reset.SlidingWindow(Json.Deserialize<SlidingWindowReset>(root, options)),
            var tag => new Reset.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, Reset value, JsonSerializerOptions options)
    {
        if (value is Reset.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case Reset.BillingCycle variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case Reset.Never variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case Reset.Calendar variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case Reset.FixedWindow variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case Reset.SlidingWindow variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
