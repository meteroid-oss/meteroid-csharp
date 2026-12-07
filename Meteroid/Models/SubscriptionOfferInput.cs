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
/// What a new subscription is given beside its plan: the plan's start offer, none, or a catalog
/// offer. Left out: the plan's start offer, nothing when the customer already had it. Its trial
/// is the offer's unless <c>trial</c> asks none or its own.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(SubscriptionOfferInputConverter))]
public abstract partial record SubscriptionOfferInput
{
    private SubscriptionOfferInput() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>plan</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Plan(OfferOfThePlan Value) : SubscriptionOfferInput
    {
        /// <inheritdoc/>
        public override string Type => "plan";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Plan"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator SubscriptionOfferInput(OfferOfThePlan value) => new Plan(value);

    /// <summary>The <c>none</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record None(NoOffer Value) : SubscriptionOfferInput
    {
        /// <inheritdoc/>
        public override string Type => "none";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="None"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator SubscriptionOfferInput(NoOffer value) => new None(value);

    /// <summary>The <c>offer</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record Offer(NamedOffer Value) : SubscriptionOfferInput
    {
        /// <inheritdoc/>
        public override string Type => "offer";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="Offer"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator SubscriptionOfferInput(NamedOffer value) => new Offer(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : SubscriptionOfferInput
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

internal sealed class SubscriptionOfferInputConverter : JsonConverter<SubscriptionOfferInput>
{
    public override SubscriptionOfferInput Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "plan" => new SubscriptionOfferInput.Plan(Json.Deserialize<OfferOfThePlan>(root, options)),
            "none" => new SubscriptionOfferInput.None(Json.Deserialize<NoOffer>(root, options)),
            "offer" => new SubscriptionOfferInput.Offer(Json.Deserialize<NamedOffer>(root, options)),
            var tag => new SubscriptionOfferInput.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, SubscriptionOfferInput value, JsonSerializerOptions options)
    {
        if (value is SubscriptionOfferInput.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case SubscriptionOfferInput.Plan variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case SubscriptionOfferInput.None variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case SubscriptionOfferInput.Offer variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
