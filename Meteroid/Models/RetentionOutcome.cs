// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How a portal cancel flow ended.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RetentionOutcome>))]
public readonly partial record struct RetentionOutcome(string Value) : IStringEnum<RetentionOutcome>
{
    /// <summary><c>saved</c></summary>
    public static RetentionOutcome Saved { get; } = new("saved");

    /// <summary><c>contact_requested</c></summary>
    public static RetentionOutcome ContactRequested { get; } = new("contact_requested");

    /// <summary><c>cancelled</c></summary>
    public static RetentionOutcome Cancelled { get; } = new("cancelled");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "saved" or "contact_requested" or "cancelled";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>saved</c></summary>
        public const string Saved = "saved";

        /// <summary><c>contact_requested</c></summary>
        public const string ContactRequested = "contact_requested";

        /// <summary><c>cancelled</c></summary>
        public const string Cancelled = "cancelled";
    }

    static RetentionOutcome IStringEnum<RetentionOutcome>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RetentionOutcome(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
