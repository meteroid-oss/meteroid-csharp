// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a credit note is: <c>draft</c>, not issued yet, its credit not applied; <c>finalized</c>, issued,
/// its credit applied as its <c>type</c> says; <c>voided</c>, cancelled.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<CreditNoteStatus>))]
public readonly partial record struct CreditNoteStatus(string Value) : IStringEnum<CreditNoteStatus>
{
    /// <summary><c>draft</c></summary>
    public static CreditNoteStatus Draft { get; } = new("draft");

    /// <summary><c>finalized</c></summary>
    public static CreditNoteStatus Finalized { get; } = new("finalized");

    /// <summary><c>voided</c></summary>
    public static CreditNoteStatus Voided { get; } = new("voided");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "draft" or "finalized" or "voided";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>draft</c></summary>
        public const string Draft = "draft";

        /// <summary><c>finalized</c></summary>
        public const string Finalized = "finalized";

        /// <summary><c>voided</c></summary>
        public const string Voided = "voided";
    }

    static CreditNoteStatus IStringEnum<CreditNoteStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator CreditNoteStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
