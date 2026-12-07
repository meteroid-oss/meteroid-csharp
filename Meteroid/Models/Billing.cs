// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// When in its period a charge bills: <c>advance</c>, at the start of the period it pays for;
/// <c>arrears</c>, at the end, for what it used.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<Billing>))]
public readonly partial record struct Billing(string Value) : IStringEnum<Billing>
{
    /// <summary><c>advance</c></summary>
    public static Billing Advance { get; } = new("advance");

    /// <summary><c>arrears</c></summary>
    public static Billing Arrears { get; } = new("arrears");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "advance" or "arrears";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>advance</c></summary>
        public const string Advance = "advance";

        /// <summary><c>arrears</c></summary>
        public const string Arrears = "arrears";
    }

    static Billing IStringEnum<Billing>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator Billing(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
