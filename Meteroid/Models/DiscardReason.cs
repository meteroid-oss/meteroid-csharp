// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<DiscardReason>))]
public readonly partial record struct DiscardReason(string Value) : IStringEnum<DiscardReason>
{
    /// <summary><c>REPLACED_BY_HIGHER_TIER</c></summary>
    public static DiscardReason ReplacedByHigherTier { get; } = new("REPLACED_BY_HIGHER_TIER");

    /// <summary><c>LOST_WITHIN_TIER</c></summary>
    public static DiscardReason LostWithinTier { get; } = new("LOST_WITHIN_TIER");

    /// <summary><c>NO_EFFECT</c></summary>
    public static DiscardReason NoEffect { get; } = new("NO_EFFECT");

    /// <summary><c>NO_BASE_ON_LEVEL</c></summary>
    public static DiscardReason NoBaseOnLevel { get; } = new("NO_BASE_ON_LEVEL");

    /// <summary><c>EFFECT_NOT_ALLOWED</c></summary>
    public static DiscardReason EffectNotAllowed { get; } = new("EFFECT_NOT_ALLOWED");

    /// <summary><c>CONDITION_NOT_MET</c></summary>
    public static DiscardReason ConditionNotMet { get; } = new("CONDITION_NOT_MET");

    /// <summary><c>NOT_IN_EFFECT</c></summary>
    public static DiscardReason NotInEffect { get; } = new("NOT_IN_EFFECT");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "REPLACED_BY_HIGHER_TIER"
                or "LOST_WITHIN_TIER"
                or "NO_EFFECT"
                or "NO_BASE_ON_LEVEL"
                or "EFFECT_NOT_ALLOWED"
                or "CONDITION_NOT_MET"
                or "NOT_IN_EFFECT";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>REPLACED_BY_HIGHER_TIER</c></summary>
        public const string ReplacedByHigherTier = "REPLACED_BY_HIGHER_TIER";

        /// <summary><c>LOST_WITHIN_TIER</c></summary>
        public const string LostWithinTier = "LOST_WITHIN_TIER";

        /// <summary><c>NO_EFFECT</c></summary>
        public const string NoEffect = "NO_EFFECT";

        /// <summary><c>NO_BASE_ON_LEVEL</c></summary>
        public const string NoBaseOnLevel = "NO_BASE_ON_LEVEL";

        /// <summary><c>EFFECT_NOT_ALLOWED</c></summary>
        public const string EffectNotAllowed = "EFFECT_NOT_ALLOWED";

        /// <summary><c>CONDITION_NOT_MET</c></summary>
        public const string ConditionNotMet = "CONDITION_NOT_MET";

        /// <summary><c>NOT_IN_EFFECT</c></summary>
        public const string NotInEffect = "NOT_IN_EFFECT";
    }

    static DiscardReason IStringEnum<DiscardReason>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator DiscardReason(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
