// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How a period's usage is rounded once divided by <c>factor</c>: <c>up</c>, <c>down</c>, <c>nearest</c> (halves
/// away from zero), <c>nearest_half</c> (to the nearest 0.5), <c>nearest_decile</c> (to the nearest 0.1),
/// or <c>none</c> (kept as divided).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<Rounding>))]
public readonly partial record struct Rounding(string Value) : IStringEnum<Rounding>
{
    /// <summary><c>up</c></summary>
    public static Rounding Up { get; } = new("up");

    /// <summary><c>down</c></summary>
    public static Rounding Down { get; } = new("down");

    /// <summary><c>nearest</c></summary>
    public static Rounding Nearest { get; } = new("nearest");

    /// <summary><c>nearest_half</c></summary>
    public static Rounding NearestHalf { get; } = new("nearest_half");

    /// <summary><c>nearest_decile</c></summary>
    public static Rounding NearestDecile { get; } = new("nearest_decile");

    /// <summary><c>none</c></summary>
    public static Rounding None { get; } = new("none");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "up" or "down" or "nearest" or "nearest_half" or "nearest_decile" or "none";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>up</c></summary>
        public const string Up = "up";

        /// <summary><c>down</c></summary>
        public const string Down = "down";

        /// <summary><c>nearest</c></summary>
        public const string Nearest = "nearest";

        /// <summary><c>nearest_half</c></summary>
        public const string NearestHalf = "nearest_half";

        /// <summary><c>nearest_decile</c></summary>
        public const string NearestDecile = "nearest_decile";

        /// <summary><c>none</c></summary>
        public const string None = "none";
    }

    static Rounding IStringEnum<Rounding>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator Rounding(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
