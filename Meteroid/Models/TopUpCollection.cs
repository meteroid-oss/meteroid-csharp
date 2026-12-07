// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How a top-up is paid: <c>charge</c> a saved payment method now, or <c>send_invoice</c> and grant the
/// credit once it is paid.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<TopUpCollection>))]
public readonly partial record struct TopUpCollection(string Value) : IStringEnum<TopUpCollection>
{
    /// <summary><c>charge</c></summary>
    public static TopUpCollection Charge { get; } = new("charge");

    /// <summary><c>send_invoice</c></summary>
    public static TopUpCollection SendInvoice { get; } = new("send_invoice");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "charge" or "send_invoice";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>charge</c></summary>
        public const string Charge = "charge";

        /// <summary><c>send_invoice</c></summary>
        public const string SendInvoice = "send_invoice";
    }

    static TopUpCollection IStringEnum<TopUpCollection>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator TopUpCollection(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
