// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Whether a charge bills each period (<c>recurring</c>) or once, on the first invoice (<c>one_time</c>).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<Recurrence>))]
public readonly partial record struct Recurrence(string Value) : IStringEnum<Recurrence>
{
    /// <summary><c>recurring</c></summary>
    public static Recurrence Recurring { get; } = new("recurring");

    /// <summary><c>one_time</c></summary>
    public static Recurrence OneTime { get; } = new("one_time");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "recurring" or "one_time";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>recurring</c></summary>
        public const string Recurring = "recurring";

        /// <summary><c>one_time</c></summary>
        public const string OneTime = "one_time";
    }

    static Recurrence IStringEnum<Recurrence>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator Recurrence(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
