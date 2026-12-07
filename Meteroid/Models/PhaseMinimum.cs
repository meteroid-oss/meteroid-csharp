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
/// The minimum commitment a phase bills.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(PhaseMinimumConverter))]
public abstract partial record PhaseMinimum
{
    private PhaseMinimum() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>kept</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Kept(PhaseMinimumKeptVariant Value) : PhaseMinimum
    {
        /// <inheritdoc/>
        public override string Type => "kept";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Kept"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PhaseMinimum(PhaseMinimumKeptVariant value) => new Kept(value);

    /// <summary>The <c>ended</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Ended(PhaseMinimumEndedVariant Value) : PhaseMinimum
    {
        /// <inheritdoc/>
        public override string Type => "ended";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Ended"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PhaseMinimum(PhaseMinimumEndedVariant value) => new Ended(value);

    /// <summary>The <c>amount</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Amount(PhaseMinimumAmountVariant Value) : PhaseMinimum
    {
        /// <inheritdoc/>
        public override string Type => "amount";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Amount"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator PhaseMinimum(PhaseMinimumAmountVariant value) => new Amount(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : PhaseMinimum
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

internal sealed class PhaseMinimumConverter : JsonConverter<PhaseMinimum>
{
    public override PhaseMinimum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "kept" => new PhaseMinimum.Kept(Json.Deserialize<PhaseMinimumKeptVariant>(root, options)),
            "ended" => new PhaseMinimum.Ended(Json.Deserialize<PhaseMinimumEndedVariant>(root, options)),
            "amount" => new PhaseMinimum.Amount(Json.Deserialize<PhaseMinimumAmountVariant>(root, options)),
            var tag => new PhaseMinimum.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, PhaseMinimum value, JsonSerializerOptions options)
    {
        if (value is PhaseMinimum.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case PhaseMinimum.Kept variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PhaseMinimum.Ended variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case PhaseMinimum.Amount variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
