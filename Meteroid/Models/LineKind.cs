// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a line bills: <c>charge</c>, what a charge billed; <c>minimum_shortfall</c>, what brings the
/// period up to the subscription's minimum; <c>credit</c>, credit sold, which paying the document
/// funds.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<LineKind>))]
public readonly partial record struct LineKind(string Value) : IStringEnum<LineKind>
{
    /// <summary><c>charge</c></summary>
    public static LineKind Charge { get; } = new("charge");

    /// <summary><c>minimum_shortfall</c></summary>
    public static LineKind MinimumShortfall { get; } = new("minimum_shortfall");

    /// <summary><c>credit</c></summary>
    public static LineKind Credit { get; } = new("credit");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "charge" or "minimum_shortfall" or "credit";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>charge</c></summary>
        public const string Charge = "charge";

        /// <summary><c>minimum_shortfall</c></summary>
        public const string MinimumShortfall = "minimum_shortfall";

        /// <summary><c>credit</c></summary>
        public const string Credit = "credit";
    }

    static LineKind IStringEnum<LineKind>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator LineKind(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
