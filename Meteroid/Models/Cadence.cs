// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How often a price bills: <c>monthly</c>, <c>quarterly</c>, <c>semiannual</c> (every 6 months) or <c>annual</c>.
/// Usage and one-time prices read their usage or fee whatever it is.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<Cadence>))]
public readonly partial record struct Cadence(string Value) : IStringEnum<Cadence>
{
    /// <summary><c>monthly</c></summary>
    public static Cadence Monthly { get; } = new("monthly");

    /// <summary><c>quarterly</c></summary>
    public static Cadence Quarterly { get; } = new("quarterly");

    /// <summary><c>semiannual</c></summary>
    public static Cadence Semiannual { get; } = new("semiannual");

    /// <summary><c>annual</c></summary>
    public static Cadence Annual { get; } = new("annual");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "monthly" or "quarterly" or "semiannual" or "annual";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>monthly</c></summary>
        public const string Monthly = "monthly";

        /// <summary><c>quarterly</c></summary>
        public const string Quarterly = "quarterly";

        /// <summary><c>semiannual</c></summary>
        public const string Semiannual = "semiannual";

        /// <summary><c>annual</c></summary>
        public const string Annual = "annual";
    }

    static Cadence IStringEnum<Cadence>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator Cadence(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
