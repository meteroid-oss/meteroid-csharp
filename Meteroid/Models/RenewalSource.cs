// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What dates the renewal: the contract term, an annual or semiannual period, an end date, or a
/// scheduled cancellation.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RenewalSource>))]
public readonly partial record struct RenewalSource(string Value) : IStringEnum<RenewalSource>
{
    /// <summary><c>TERM</c></summary>
    public static RenewalSource Term { get; } = new("TERM");

    /// <summary><c>PERIOD</c></summary>
    public static RenewalSource Period { get; } = new("PERIOD");

    /// <summary><c>END_DATE</c></summary>
    public static RenewalSource EndDate { get; } = new("END_DATE");

    /// <summary><c>CANCELLATION</c></summary>
    public static RenewalSource Cancellation { get; } = new("CANCELLATION");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "TERM" or "PERIOD" or "END_DATE" or "CANCELLATION";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>TERM</c></summary>
        public const string Term = "TERM";

        /// <summary><c>PERIOD</c></summary>
        public const string Period = "PERIOD";

        /// <summary><c>END_DATE</c></summary>
        public const string EndDate = "END_DATE";

        /// <summary><c>CANCELLATION</c></summary>
        public const string Cancellation = "CANCELLATION";
    }

    static RenewalSource IStringEnum<RenewalSource>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RenewalSource(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
