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
/// The floor on what a new subscription is billed each period: its plan's (<c>plan</c>), none
/// (<c>none</c>), or its own (<c>custom</c>, Enterprise).
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(SubscriptionMinimumInputConverter))]
public abstract partial record SubscriptionMinimumInput
{
    private SubscriptionMinimumInput() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>plan</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Plan(MinimumOfThePlan Value) : SubscriptionMinimumInput
    {
        /// <inheritdoc/>
        public override string Type => "plan";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Plan"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator SubscriptionMinimumInput(MinimumOfThePlan value) => new Plan(value);

    /// <summary>The <c>none</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record None(NoMinimum Value) : SubscriptionMinimumInput
    {
        /// <inheritdoc/>
        public override string Type => "none";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="None"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator SubscriptionMinimumInput(NoMinimum value) => new None(value);

    /// <summary>The <c>custom</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Custom(CustomMinimum Value) : SubscriptionMinimumInput
    {
        /// <inheritdoc/>
        public override string Type => "custom";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Custom"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator SubscriptionMinimumInput(CustomMinimum value) => new Custom(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : SubscriptionMinimumInput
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

internal sealed class SubscriptionMinimumInputConverter : JsonConverter<SubscriptionMinimumInput>
{
    public override SubscriptionMinimumInput Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "plan" => new SubscriptionMinimumInput.Plan(Json.Deserialize<MinimumOfThePlan>(root, options)),
            "none" => new SubscriptionMinimumInput.None(Json.Deserialize<NoMinimum>(root, options)),
            "custom" => new SubscriptionMinimumInput.Custom(Json.Deserialize<CustomMinimum>(root, options)),
            var tag => new SubscriptionMinimumInput.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, SubscriptionMinimumInput value, JsonSerializerOptions options)
    {
        if (value is SubscriptionMinimumInput.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case SubscriptionMinimumInput.Plan variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case SubscriptionMinimumInput.None variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case SubscriptionMinimumInput.Custom variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
