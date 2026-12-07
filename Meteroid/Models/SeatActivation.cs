// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// When the seats an increase adds are in force: <c>immediate</c> at once, their prorated invoice
/// issued beside them as the subscription's invoicing says; <c>on_payment</c> once the invoice billing
/// them is paid, the change <c>pending_payment</c> until then (an increase billing nothing applies at
/// once).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<SeatActivation>))]
public readonly partial record struct SeatActivation(string Value) : IStringEnum<SeatActivation>
{
    /// <summary><c>immediate</c></summary>
    public static SeatActivation Immediate { get; } = new("immediate");

    /// <summary><c>on_payment</c></summary>
    public static SeatActivation OnPayment { get; } = new("on_payment");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "immediate" or "on_payment";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>immediate</c></summary>
        public const string Immediate = "immediate";

        /// <summary><c>on_payment</c></summary>
        public const string OnPayment = "on_payment";
    }

    static SeatActivation IStringEnum<SeatActivation>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator SeatActivation(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
