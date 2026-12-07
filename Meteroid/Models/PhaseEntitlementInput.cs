// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>PhaseEntitlementInput</c> object.</summary>
public sealed partial record PhaseEntitlementInput
{
    /// <summary>
    /// <c>set</c> when left out.
    /// </summary>
    [JsonPropertyName("effect")]
    public EntitlementEffect? Effect { get; init; }

    /// <summary>
    /// The feature, by code or id (or as read).
    /// </summary>
    [JsonPropertyName("feature")]
    public required PhaseEntitlementInputFeature Feature { get; init; }

    /// <summary>
    /// 1 to 120, shorter than the phase; the whole phase when left out.
    /// </summary>
    [JsonPropertyName("months")]
    public int? Months { get; init; }

    /// <summary>
    /// <c>entitlement</c>: names this variant of <c>PhasePromotionInput</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "entitlement";

    /// <summary>The <c>value</c> property.</summary>
    [JsonPropertyName("value")]
    public required EntitlementValue Value { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PhaseEntitlementInput? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Effect, other.Effect)
        && global::Meteroid.Equality.Equal(Feature, other.Feature)
        && global::Meteroid.Equality.Equal(Months, other.Months)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Effect));
        hash.Add(global::Meteroid.Equality.Hash(Feature));
        hash.Add(global::Meteroid.Equality.Hash(Months));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

/// <summary>
/// The <c>feature</c> value, one of <see cref="StringValue"/>, <see cref="CatalogRefInput"/>.
/// </summary>
/// <remarks>
/// Match on the nested variant records, or assign a variant's value directly. <see cref="Unrecognized"/>
/// holds any other JSON value, as sent by a newer API version.
/// </remarks>
[JsonConverter(typeof(PhaseEntitlementInputFeatureConverter))]
public abstract partial record PhaseEntitlementInputFeature
{
    private PhaseEntitlementInputFeature() { }

    /// <summary>A <c>string</c> value.</summary>
    /// <param name="Value">The value.</param>
    public sealed record StringValue(string Value) : PhaseEntitlementInputFeature;

    /// <summary>Wraps <paramref name="value"/> in <see cref="StringValue"/>.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator PhaseEntitlementInputFeature(string value) => new StringValue(value);

    /// <summary>The value if this is <see cref="StringValue"/>, else <c>null</c>.</summary>
    public string? AsString => this is StringValue variant ? variant.Value : default(string?);

    /// <summary>A <c>CatalogRefInput</c> value.</summary>
    /// <param name="Value">The value.</param>
    public sealed record CatalogRefInput(global::Meteroid.Models.CatalogRefInput Value) : PhaseEntitlementInputFeature;

    /// <summary>Wraps <paramref name="value"/> in <see cref="CatalogRefInput"/>.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator PhaseEntitlementInputFeature(global::Meteroid.Models.CatalogRefInput value) =>
        new CatalogRefInput(value);

    /// <summary>The value if this is <see cref="CatalogRefInput"/>, else <c>null</c>.</summary>
    public global::Meteroid.Models.CatalogRefInput? AsCatalogRefInput =>
        this is CatalogRefInput variant ? variant.Value : default(global::Meteroid.Models.CatalogRefInput?);

    /// <summary>A value of none of the known variants, kept as raw JSON.</summary>
    /// <param name="Raw">The JSON value.</param>
    public sealed record Unrecognized(JsonElement Raw) : PhaseEntitlementInputFeature
    {
        /// <inheritdoc/>
        public bool Equals(Unrecognized? other) => other is not null && global::Meteroid.Equality.Equal(Raw, other.Raw);

        /// <inheritdoc/>
        public override int GetHashCode() => global::Meteroid.Equality.Hash(Raw);
    }
}

internal sealed class PhaseEntitlementInputFeatureConverter : JsonConverter<PhaseEntitlementInputFeature>
{
    public override PhaseEntitlementInputFeature Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        if (
            global::Meteroid.UnionRules.Is(root, "object")
            && Json.TryDeserialize<global::Meteroid.Models.CatalogRefInput>(root, options, out var value0)
        )
        {
            return new PhaseEntitlementInputFeature.CatalogRefInput(value0);
        }
        if (root.ValueKind == JsonValueKind.String)
        {
            return new PhaseEntitlementInputFeature.StringValue(root.GetString()!);
        }
        return new PhaseEntitlementInputFeature.Unrecognized(root.Clone());
    }

    public override void Write(Utf8JsonWriter writer, PhaseEntitlementInputFeature value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case PhaseEntitlementInputFeature.StringValue variant:
                writer.WriteStringValue(variant.Value);
                break;
            case PhaseEntitlementInputFeature.CatalogRefInput variant:
                JsonSerializer.Serialize(
                    writer,
                    variant.Value,
                    Json.TypeInfo<global::Meteroid.Models.CatalogRefInput>(options)
                );
                break;
            case PhaseEntitlementInputFeature.Unrecognized unrecognized:
                unrecognized.Raw.WriteTo(writer);
                break;
        }
    }
}
