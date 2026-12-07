// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How a filter compares an event's property with its <c>values</c>: <c>equal</c> and <c>in</c> keep an event
/// whose property is one of them, <c>not_equal</c> and <c>not_in</c> one whose property is none of them.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<FilterOp>))]
public readonly partial record struct FilterOp(string Value) : IStringEnum<FilterOp>
{
    /// <summary><c>equal</c></summary>
    public static FilterOp Equal { get; } = new("equal");

    /// <summary><c>not_equal</c></summary>
    public static FilterOp NotEqual { get; } = new("not_equal");

    /// <summary><c>in</c></summary>
    public static FilterOp In { get; } = new("in");

    /// <summary><c>not_in</c></summary>
    public static FilterOp NotIn { get; } = new("not_in");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "equal" or "not_equal" or "in" or "not_in";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>equal</c></summary>
        public const string Equal = "equal";

        /// <summary><c>not_equal</c></summary>
        public const string NotEqual = "not_equal";

        /// <summary><c>in</c></summary>
        public const string In = "in";

        /// <summary><c>not_in</c></summary>
        public const string NotIn = "not_in";
    }

    static FilterOp IStringEnum<FilterOp>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator FilterOp(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
