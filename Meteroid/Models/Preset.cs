// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Shorthand filling <c>quantity</c> and <c>timing</c>; an explicit one contradicting it is refused
/// (<c>preset_conflict</c>). <c>flat_fee</c>, <c>seats</c> and <c>usage_levels</c> bill in advance, <c>usage</c> in
/// arrears, <c>one_time</c> once; a <c>credit_pack</c>'s price buys its <c>grant</c>. In responses, a hint.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<Preset>))]
public readonly partial record struct Preset(string Value) : IStringEnum<Preset>
{
    /// <summary><c>flat_fee</c></summary>
    public static Preset FlatFee { get; } = new("flat_fee");

    /// <summary><c>seats</c></summary>
    public static Preset Seats { get; } = new("seats");

    /// <summary><c>usage</c></summary>
    public static Preset Usage { get; } = new("usage");

    /// <summary><c>usage_levels</c></summary>
    public static Preset UsageLevels { get; } = new("usage_levels");

    /// <summary><c>one_time</c></summary>
    public static Preset OneTime { get; } = new("one_time");

    /// <summary><c>credit_pack</c></summary>
    public static Preset CreditPack { get; } = new("credit_pack");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "flat_fee" or "seats" or "usage" or "usage_levels" or "one_time" or "credit_pack";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>flat_fee</c></summary>
        public const string FlatFee = "flat_fee";

        /// <summary><c>seats</c></summary>
        public const string Seats = "seats";

        /// <summary><c>usage</c></summary>
        public const string Usage = "usage";

        /// <summary><c>usage_levels</c></summary>
        public const string UsageLevels = "usage_levels";

        /// <summary><c>one_time</c></summary>
        public const string OneTime = "one_time";

        /// <summary><c>credit_pack</c></summary>
        public const string CreditPack = "credit_pack";
    }

    static Preset IStringEnum<Preset>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator Preset(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
