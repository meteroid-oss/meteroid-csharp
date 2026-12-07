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
/// How long something lasts from where it counts: <c>forever</c>, <c>days</c>, <c>months</c>,
/// <c>until_billing_starts</c>, or the first <c>invoices</c> (coupons made before durations in months).
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(DurationConverter))]
public abstract partial record Duration
{
    private Duration() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>forever</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Forever(ForeverDuration Value) : Duration
    {
        /// <inheritdoc/>
        public override string Type => "forever";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Forever"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator Duration(ForeverDuration value) => new Forever(value);

    /// <summary>The <c>days</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Days(DaysDuration Value) : Duration
    {
        /// <inheritdoc/>
        public override string Type => "days";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Days"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator Duration(DaysDuration value) => new Days(value);

    /// <summary>The <c>months</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Months(MonthsDuration Value) : Duration
    {
        /// <inheritdoc/>
        public override string Type => "months";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Months"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator Duration(MonthsDuration value) => new Months(value);

    /// <summary>The <c>until_billing_starts</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record UntilBillingStarts(UntilBillingStartsDuration Value) : Duration
    {
        /// <inheritdoc/>
        public override string Type => "until_billing_starts";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="UntilBillingStarts"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator Duration(UntilBillingStartsDuration value) => new UntilBillingStarts(value);

    /// <summary>The <c>invoices</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Invoices(InvoicesDuration Value) : Duration
    {
        /// <inheritdoc/>
        public override string Type => "invoices";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Invoices"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator Duration(InvoicesDuration value) => new Invoices(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : Duration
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

internal sealed class DurationConverter : JsonConverter<Duration>
{
    public override Duration Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "forever" => new Duration.Forever(Json.Deserialize<ForeverDuration>(root, options)),
            "days" => new Duration.Days(Json.Deserialize<DaysDuration>(root, options)),
            "months" => new Duration.Months(Json.Deserialize<MonthsDuration>(root, options)),
            "until_billing_starts" => new Duration.UntilBillingStarts(
                Json.Deserialize<UntilBillingStartsDuration>(root, options)
            ),
            "invoices" => new Duration.Invoices(Json.Deserialize<InvoicesDuration>(root, options)),
            var tag => new Duration.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, Duration value, JsonSerializerOptions options)
    {
        if (value is Duration.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case Duration.Forever variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case Duration.Days variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case Duration.Months variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case Duration.UntilBillingStarts variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case Duration.Invoices variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
