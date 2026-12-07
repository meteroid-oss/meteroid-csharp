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
/// The early-termination fee: <c>fixed</c>, an amount; <c>percent_of_remaining</c>, a percent of the fixed
/// fees left to the term's end.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(TerminationFeeConverter))]
public abstract partial record TerminationFee
{
    private TerminationFee() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>fixed</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Fixed(FixedTerminationFee Value) : TerminationFee
    {
        /// <inheritdoc/>
        public override string Type => "fixed";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Fixed"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TerminationFee(FixedTerminationFee value) => new Fixed(value);

    /// <summary>The <c>percent_of_remaining</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record PercentOfRemaining(RemainingTermFee Value) : TerminationFee
    {
        /// <inheritdoc/>
        public override string Type => "percent_of_remaining";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="PercentOfRemaining"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TerminationFee(RemainingTermFee value) => new PercentOfRemaining(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : TerminationFee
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

internal sealed class TerminationFeeConverter : JsonConverter<TerminationFee>
{
    public override TerminationFee Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "fixed" => new TerminationFee.Fixed(Json.Deserialize<FixedTerminationFee>(root, options)),
            "percent_of_remaining" => new TerminationFee.PercentOfRemaining(
                Json.Deserialize<RemainingTermFee>(root, options)
            ),
            var tag => new TerminationFee.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, TerminationFee value, JsonSerializerOptions options)
    {
        if (value is TerminationFee.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case TerminationFee.Fixed variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case TerminationFee.PercentOfRemaining variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
