// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Which way a change goes: <c>downgrade</c> when any part of it gets less (a cheaper fee, less
/// credit, a shorter cadence, fewer seats, a lower level; a cancellation is one); <c>upgrade</c> when
/// a part gets more and none less; <c>lateral</c> when none changes either way.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<Direction>))]
public readonly partial record struct Direction(string Value) : IStringEnum<Direction>
{
    /// <summary><c>upgrade</c></summary>
    public static Direction Upgrade { get; } = new("upgrade");

    /// <summary><c>downgrade</c></summary>
    public static Direction Downgrade { get; } = new("downgrade");

    /// <summary><c>lateral</c></summary>
    public static Direction Lateral { get; } = new("lateral");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "upgrade" or "downgrade" or "lateral";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>upgrade</c></summary>
        public const string Upgrade = "upgrade";

        /// <summary><c>downgrade</c></summary>
        public const string Downgrade = "downgrade";

        /// <summary><c>lateral</c></summary>
        public const string Lateral = "lateral";
    }

    static Direction IStringEnum<Direction>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator Direction(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
