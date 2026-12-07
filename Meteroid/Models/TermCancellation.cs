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
/// When the subscription may be cancelled before its term ends: <c>anytime</c>; <c>at_term_end</c> only
/// (a lock-in); <c>with_fee</c>, earlier with an early-termination fee. A lock-in or a fee is
/// Enterprise's full contract terms.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(TermCancellationConverter))]
public abstract partial record TermCancellation
{
    private TermCancellation() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>anytime</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Anytime(CancellableAnytime Value) : TermCancellation
    {
        /// <inheritdoc/>
        public override string Type => "anytime";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Anytime"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TermCancellation(CancellableAnytime value) => new Anytime(value);

    /// <summary>The <c>at_term_end</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record AtTermEnd(CancellableAtTermEnd Value) : TermCancellation
    {
        /// <inheritdoc/>
        public override string Type => "at_term_end";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="AtTermEnd"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TermCancellation(CancellableAtTermEnd value) => new AtTermEnd(value);

    /// <summary>The <c>with_fee</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record WithFee(CancellableWithFee Value) : TermCancellation
    {
        /// <inheritdoc/>
        public override string Type => "with_fee";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="WithFee"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TermCancellation(CancellableWithFee value) => new WithFee(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : TermCancellation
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

internal sealed class TermCancellationConverter : JsonConverter<TermCancellation>
{
    public override TermCancellation Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "anytime" => new TermCancellation.Anytime(Json.Deserialize<CancellableAnytime>(root, options)),
            "at_term_end" => new TermCancellation.AtTermEnd(Json.Deserialize<CancellableAtTermEnd>(root, options)),
            "with_fee" => new TermCancellation.WithFee(Json.Deserialize<CancellableWithFee>(root, options)),
            var tag => new TermCancellation.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, TermCancellation value, JsonSerializerOptions options)
    {
        if (value is TermCancellation.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case TermCancellation.Anytime variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case TermCancellation.AtTermEnd variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case TermCancellation.WithFee variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
