// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What happens to usage no rate matches: <c>hold</c> (the default), the invoice waits until the
/// usage is rated; <c>ignore</c>, the usage is left unbilled.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<Unmatched>))]
public readonly partial record struct Unmatched(string Value) : IStringEnum<Unmatched>
{
    /// <summary><c>hold</c></summary>
    public static Unmatched Hold { get; } = new("hold");

    /// <summary><c>ignore</c></summary>
    public static Unmatched Ignore { get; } = new("ignore");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "hold" or "ignore";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>hold</c></summary>
        public const string Hold = "hold";

        /// <summary><c>ignore</c></summary>
        public const string Ignore = "ignore";
    }

    static Unmatched IStringEnum<Unmatched>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator Unmatched(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
