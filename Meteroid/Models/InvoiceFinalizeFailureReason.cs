// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Why a draft could not be issued.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<InvoiceFinalizeFailureReason>))]
public readonly partial record struct InvoiceFinalizeFailureReason(string Value)
    : IStringEnum<InvoiceFinalizeFailureReason>
{
    /// <summary><c>usage</c></summary>
    public static InvoiceFinalizeFailureReason Usage { get; } = new("usage");

    /// <summary><c>tax</c></summary>
    public static InvoiceFinalizeFailureReason Tax { get; } = new("tax");

    /// <summary><c>credit</c></summary>
    public static InvoiceFinalizeFailureReason Credit { get; } = new("credit");

    /// <summary><c>unrated</c></summary>
    public static InvoiceFinalizeFailureReason Unrated { get; } = new("unrated");

    /// <summary><c>other</c></summary>
    public static InvoiceFinalizeFailureReason Other { get; } = new("other");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "usage" or "tax" or "credit" or "unrated" or "other";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>usage</c></summary>
        public const string Usage = "usage";

        /// <summary><c>tax</c></summary>
        public const string Tax = "tax";

        /// <summary><c>credit</c></summary>
        public const string Credit = "credit";

        /// <summary><c>unrated</c></summary>
        public const string Unrated = "unrated";

        /// <summary><c>other</c></summary>
        public const string Other = "other";
    }

    static InvoiceFinalizeFailureReason IStringEnum<InvoiceFinalizeFailureReason>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator InvoiceFinalizeFailureReason(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
