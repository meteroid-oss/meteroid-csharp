// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Why an endpoint receives nothing.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<DisabledReason>))]
public readonly partial record struct DisabledReason(string Value) : IStringEnum<DisabledReason>
{
    /// <summary><c>manual</c></summary>
    public static DisabledReason Manual { get; } = new("manual");

    /// <summary><c>auto_failures</c></summary>
    public static DisabledReason AutoFailures { get; } = new("auto_failures");

    /// <summary><c>gone</c></summary>
    public static DisabledReason Gone { get; } = new("gone");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "manual" or "auto_failures" or "gone";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>manual</c></summary>
        public const string Manual = "manual";

        /// <summary><c>auto_failures</c></summary>
        public const string AutoFailures = "auto_failures";

        /// <summary><c>gone</c></summary>
        public const string Gone = "gone";
    }

    static DisabledReason IStringEnum<DisabledReason>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator DisabledReason(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
