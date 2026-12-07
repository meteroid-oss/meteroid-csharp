// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// The status a one-off invoice is created in.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<NewInvoiceStatus>))]
public readonly partial record struct NewInvoiceStatus(string Value) : IStringEnum<NewInvoiceStatus>
{
    /// <summary><c>draft</c></summary>
    public static NewInvoiceStatus Draft { get; } = new("draft");

    /// <summary><c>finalized</c></summary>
    public static NewInvoiceStatus Finalized { get; } = new("finalized");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "draft" or "finalized";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>draft</c></summary>
        public const string Draft = "draft";

        /// <summary><c>finalized</c></summary>
        public const string Finalized = "finalized";
    }

    static NewInvoiceStatus IStringEnum<NewInvoiceStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator NewInvoiceStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
