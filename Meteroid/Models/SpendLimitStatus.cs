// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where the spend stands against the limit.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<SpendLimitStatus>))]
public readonly partial record struct SpendLimitStatus(string Value) : IStringEnum<SpendLimitStatus>
{
    /// <summary><c>measuring</c></summary>
    public static SpendLimitStatus Measuring { get; } = new("measuring");

    /// <summary><c>ok</c></summary>
    public static SpendLimitStatus Ok { get; } = new("ok");

    /// <summary><c>warning</c></summary>
    public static SpendLimitStatus Warning { get; } = new("warning");

    /// <summary><c>reached</c></summary>
    public static SpendLimitStatus Reached { get; } = new("reached");

    /// <summary><c>inactive</c></summary>
    public static SpendLimitStatus Inactive { get; } = new("inactive");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "measuring" or "ok" or "warning" or "reached" or "inactive";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>measuring</c></summary>
        public const string Measuring = "measuring";

        /// <summary><c>ok</c></summary>
        public const string Ok = "ok";

        /// <summary><c>warning</c></summary>
        public const string Warning = "warning";

        /// <summary><c>reached</c></summary>
        public const string Reached = "reached";

        /// <summary><c>inactive</c></summary>
        public const string Inactive = "inactive";
    }

    static SpendLimitStatus IStringEnum<SpendLimitStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator SpendLimitStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
