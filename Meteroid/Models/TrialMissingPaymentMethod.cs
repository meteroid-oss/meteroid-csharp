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
/// What a converting trial's end does if the subscription is charged automatically and has no
/// payment method then: <c>await_payment</c>, <c>cancel</c>, <c>switch</c> or <c>convert</c>. A subscription paid by
/// invoice converts and is invoiced on its terms.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(TrialMissingPaymentMethodConverter))]
public abstract partial record TrialMissingPaymentMethod
{
    private TrialMissingPaymentMethod() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>await_payment</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record AwaitPayment(global::Meteroid.Models.AwaitPayment Value) : TrialMissingPaymentMethod
    {
        /// <inheritdoc/>
        public override string Type => "await_payment";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="AwaitPayment"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TrialMissingPaymentMethod(global::Meteroid.Models.AwaitPayment value) =>
        new AwaitPayment(value);

    /// <summary>The <c>cancel</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Cancel(CancelWithoutPaymentMethod Value) : TrialMissingPaymentMethod
    {
        /// <inheritdoc/>
        public override string Type => "cancel";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Cancel"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TrialMissingPaymentMethod(CancelWithoutPaymentMethod value) => new Cancel(value);

    /// <summary>The <c>switch</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Switch(SwitchWithoutPaymentMethod Value) : TrialMissingPaymentMethod
    {
        /// <inheritdoc/>
        public override string Type => "switch";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Switch"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TrialMissingPaymentMethod(SwitchWithoutPaymentMethod value) => new Switch(value);

    /// <summary>The <c>convert</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Convert(ConvertWithoutPaymentMethod Value) : TrialMissingPaymentMethod
    {
        /// <inheritdoc/>
        public override string Type => "convert";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Convert"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator TrialMissingPaymentMethod(ConvertWithoutPaymentMethod value) => new Convert(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : TrialMissingPaymentMethod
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

internal sealed class TrialMissingPaymentMethodConverter : JsonConverter<TrialMissingPaymentMethod>
{
    public override TrialMissingPaymentMethod Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "await_payment" => new TrialMissingPaymentMethod.AwaitPayment(
                Json.Deserialize<AwaitPayment>(root, options)
            ),
            "cancel" => new TrialMissingPaymentMethod.Cancel(
                Json.Deserialize<CancelWithoutPaymentMethod>(root, options)
            ),
            "switch" => new TrialMissingPaymentMethod.Switch(
                Json.Deserialize<SwitchWithoutPaymentMethod>(root, options)
            ),
            "convert" => new TrialMissingPaymentMethod.Convert(
                Json.Deserialize<ConvertWithoutPaymentMethod>(root, options)
            ),
            var tag => new TrialMissingPaymentMethod.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, TrialMissingPaymentMethod value, JsonSerializerOptions options)
    {
        if (value is TrialMissingPaymentMethod.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case TrialMissingPaymentMethod.AwaitPayment variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case TrialMissingPaymentMethod.Cancel variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case TrialMissingPaymentMethod.Switch variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case TrialMissingPaymentMethod.Convert variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
