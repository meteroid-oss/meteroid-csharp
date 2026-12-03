// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<LimitCountedBy>))]
public readonly partial record struct LimitCountedBy(string Value) : IStringEnum<LimitCountedBy>
{
    /// <summary><c>EVENTS</c></summary>
    public static LimitCountedBy Events { get; } = new("EVENTS");

    /// <summary><c>APP</c></summary>
    public static LimitCountedBy App { get; } = new("APP");

    /// <summary><c>CREDITS</c></summary>
    public static LimitCountedBy Credits { get; } = new("CREDITS");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "EVENTS" or "APP" or "CREDITS";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>EVENTS</c></summary>
        public const string Events = "EVENTS";

        /// <summary><c>APP</c></summary>
        public const string App = "APP";

        /// <summary><c>CREDITS</c></summary>
        public const string Credits = "CREDITS";
    }

    static LimitCountedBy IStringEnum<LimitCountedBy>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator LimitCountedBy(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
