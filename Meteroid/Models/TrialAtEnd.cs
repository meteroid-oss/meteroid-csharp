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
/// What a trial's end does: <c>convert</c> billing starts; <c>decide</c> nothing is billed until the trial
/// is ended, extended or cancelled; <c>cancel</c> the subscription ends; <c>switch</c> it moves to a plan.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(TrialAtEndConverter))]
public abstract partial record TrialAtEnd
{
    private TrialAtEnd() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>convert</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Convert(TrialConverts Value) : TrialAtEnd
    {
        /// <inheritdoc/>
        public override string Type => "convert";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Convert"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TrialAtEnd(TrialConverts value) => new Convert(value);

    /// <summary>The <c>decide</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Decide(TrialAwaitsDecision Value) : TrialAtEnd
    {
        /// <inheritdoc/>
        public override string Type => "decide";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Decide"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TrialAtEnd(TrialAwaitsDecision value) => new Decide(value);

    /// <summary>The <c>cancel</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Cancel(TrialCancels Value) : TrialAtEnd
    {
        /// <inheritdoc/>
        public override string Type => "cancel";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Cancel"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TrialAtEnd(TrialCancels value) => new Cancel(value);

    /// <summary>The <c>switch</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Switch(TrialSwitches Value) : TrialAtEnd
    {
        /// <inheritdoc/>
        public override string Type => "switch";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Switch"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TrialAtEnd(TrialSwitches value) => new Switch(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : TrialAtEnd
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

internal sealed class TrialAtEndConverter : JsonConverter<TrialAtEnd>
{
    public override TrialAtEnd Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "convert" => new TrialAtEnd.Convert(Json.Deserialize<TrialConverts>(root, options)),
            "decide" => new TrialAtEnd.Decide(Json.Deserialize<TrialAwaitsDecision>(root, options)),
            "cancel" => new TrialAtEnd.Cancel(Json.Deserialize<TrialCancels>(root, options)),
            "switch" => new TrialAtEnd.Switch(Json.Deserialize<TrialSwitches>(root, options)),
            var tag => new TrialAtEnd.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, TrialAtEnd value, JsonSerializerOptions options)
    {
        if (value is TrialAtEnd.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case TrialAtEnd.Convert variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case TrialAtEnd.Decide variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case TrialAtEnd.Cancel variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case TrialAtEnd.Switch variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
