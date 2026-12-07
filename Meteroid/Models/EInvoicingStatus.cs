// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Whether the structured e-invoice was produced with the PDF: <c>generated</c>, or <c>failed</c> when
/// the document did not satisfy the standard (the PDF was issued all the same).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<EInvoicingStatus>))]
public readonly partial record struct EInvoicingStatus(string Value) : IStringEnum<EInvoicingStatus>
{
    /// <summary><c>generated</c></summary>
    public static EInvoicingStatus Generated { get; } = new("generated");

    /// <summary><c>failed</c></summary>
    public static EInvoicingStatus Failed { get; } = new("failed");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "generated" or "failed";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>generated</c></summary>
        public const string Generated = "generated";

        /// <summary><c>failed</c></summary>
        public const string Failed = "failed";
    }

    static EInvoicingStatus IStringEnum<EInvoicingStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator EInvoicingStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
