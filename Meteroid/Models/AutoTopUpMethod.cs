// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// <c>fixed</c> buys <c>amount</c> each time the balance falls to the threshold; <c>to_target</c> buys back up
/// to <c>target</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<AutoTopUpMethod>))]
public readonly partial record struct AutoTopUpMethod(string Value) : IStringEnum<AutoTopUpMethod>
{
    /// <summary><c>fixed</c></summary>
    public static AutoTopUpMethod Fixed { get; } = new("fixed");

    /// <summary><c>to_target</c></summary>
    public static AutoTopUpMethod ToTarget { get; } = new("to_target");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "fixed" or "to_target";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>fixed</c></summary>
        public const string Fixed = "fixed";

        /// <summary><c>to_target</c></summary>
        public const string ToTarget = "to_target";
    }

    static AutoTopUpMethod IStringEnum<AutoTopUpMethod>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator AutoTopUpMethod(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
