// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Why a row changed nothing.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<DiscardReason>))]
public readonly partial record struct DiscardReason(string Value) : IStringEnum<DiscardReason>
{
    /// <summary><c>replaced_by_higher_tier</c></summary>
    public static DiscardReason ReplacedByHigherTier { get; } = new("replaced_by_higher_tier");

    /// <summary><c>lost_within_tier</c></summary>
    public static DiscardReason LostWithinTier { get; } = new("lost_within_tier");

    /// <summary><c>no_effect</c></summary>
    public static DiscardReason NoEffect { get; } = new("no_effect");

    /// <summary><c>no_base_on_level</c></summary>
    public static DiscardReason NoBaseOnLevel { get; } = new("no_base_on_level");

    /// <summary><c>effect_not_allowed</c></summary>
    public static DiscardReason EffectNotAllowed { get; } = new("effect_not_allowed");

    /// <summary><c>condition_not_met</c></summary>
    public static DiscardReason ConditionNotMet { get; } = new("condition_not_met");

    /// <summary><c>not_in_effect</c></summary>
    public static DiscardReason NotInEffect { get; } = new("not_in_effect");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "replaced_by_higher_tier"
                or "lost_within_tier"
                or "no_effect"
                or "no_base_on_level"
                or "effect_not_allowed"
                or "condition_not_met"
                or "not_in_effect";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>replaced_by_higher_tier</c></summary>
        public const string ReplacedByHigherTier = "replaced_by_higher_tier";

        /// <summary><c>lost_within_tier</c></summary>
        public const string LostWithinTier = "lost_within_tier";

        /// <summary><c>no_effect</c></summary>
        public const string NoEffect = "no_effect";

        /// <summary><c>no_base_on_level</c></summary>
        public const string NoBaseOnLevel = "no_base_on_level";

        /// <summary><c>effect_not_allowed</c></summary>
        public const string EffectNotAllowed = "effect_not_allowed";

        /// <summary><c>condition_not_met</c></summary>
        public const string ConditionNotMet = "condition_not_met";

        /// <summary><c>not_in_effect</c></summary>
        public const string NotInEffect = "not_in_effect";
    }

    static DiscardReason IStringEnum<DiscardReason>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator DiscardReason(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
