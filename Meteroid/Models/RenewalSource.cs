// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What dates a renewal: the contract term, an annual or semiannual period, an end date, or a
/// scheduled cancellation.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RenewalSource>))]
public readonly partial record struct RenewalSource(string Value) : IStringEnum<RenewalSource>
{
    /// <summary><c>term</c></summary>
    public static RenewalSource Term { get; } = new("term");

    /// <summary><c>period</c></summary>
    public static RenewalSource Period { get; } = new("period");

    /// <summary><c>end_date</c></summary>
    public static RenewalSource EndDate { get; } = new("end_date");

    /// <summary><c>cancellation</c></summary>
    public static RenewalSource Cancellation { get; } = new("cancellation");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "term" or "period" or "end_date" or "cancellation";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>term</c></summary>
        public const string Term = "term";

        /// <summary><c>period</c></summary>
        public const string Period = "period";

        /// <summary><c>end_date</c></summary>
        public const string EndDate = "end_date";

        /// <summary><c>cancellation</c></summary>
        public const string Cancellation = "cancellation";
    }

    static RenewalSource IStringEnum<RenewalSource>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RenewalSource(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
