// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What the limit's owner wants once it is reached. Meteroid only alerts and reports it: your
/// product stops usage, or not.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<SpendLimitAction>))]
public readonly partial record struct SpendLimitAction(string Value) : IStringEnum<SpendLimitAction>
{
    /// <summary><c>notify</c></summary>
    public static SpendLimitAction Notify { get; } = new("notify");

    /// <summary><c>stop</c></summary>
    public static SpendLimitAction Stop { get; } = new("stop");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "notify" or "stop";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>notify</c></summary>
        public const string Notify = "notify";

        /// <summary><c>stop</c></summary>
        public const string Stop = "stop";
    }

    static SpendLimitAction IStringEnum<SpendLimitAction>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator SpendLimitAction(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
