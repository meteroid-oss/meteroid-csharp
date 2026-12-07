// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What counts a limit's usage.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<LimitCountedBy>))]
public readonly partial record struct LimitCountedBy(string Value) : IStringEnum<LimitCountedBy>
{
    /// <summary><c>events</c></summary>
    public static LimitCountedBy Events { get; } = new("events");

    /// <summary><c>app</c></summary>
    public static LimitCountedBy App { get; } = new("app");

    /// <summary><c>credits</c></summary>
    public static LimitCountedBy Credits { get; } = new("credits");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "events" or "app" or "credits";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>events</c></summary>
        public const string Events = "events";

        /// <summary><c>app</c></summary>
        public const string App = "app";

        /// <summary><c>credits</c></summary>
        public const string Credits = "credits";
    }

    static LimitCountedBy IStringEnum<LimitCountedBy>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator LimitCountedBy(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
