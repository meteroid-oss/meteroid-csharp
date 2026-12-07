// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where an invoice is in its life: <c>draft</c>, still computed, its lines following the usage until
/// it is finalized; <c>finalized</c>, issued; <c>uncollectible</c>, issued then written off; <c>void</c>, issued
/// then cancelled; <c>closed</c>, never issued (a period that settled with nothing to bill, or a draft
/// deleted).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<InvoiceStatus>))]
public readonly partial record struct InvoiceStatus(string Value) : IStringEnum<InvoiceStatus>
{
    /// <summary><c>draft</c></summary>
    public static InvoiceStatus Draft { get; } = new("draft");

    /// <summary><c>finalized</c></summary>
    public static InvoiceStatus Finalized { get; } = new("finalized");

    /// <summary><c>uncollectible</c></summary>
    public static InvoiceStatus Uncollectible { get; } = new("uncollectible");

    /// <summary><c>void</c></summary>
    public static InvoiceStatus Void { get; } = new("void");

    /// <summary><c>closed</c></summary>
    public static InvoiceStatus Closed { get; } = new("closed");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "draft" or "finalized" or "uncollectible" or "void" or "closed";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>draft</c></summary>
        public const string Draft = "draft";

        /// <summary><c>finalized</c></summary>
        public const string Finalized = "finalized";

        /// <summary><c>uncollectible</c></summary>
        public const string Uncollectible = "uncollectible";

        /// <summary><c>void</c></summary>
        public const string Void = "void";

        /// <summary><c>closed</c></summary>
        public const string Closed = "closed";
    }

    static InvoiceStatus IStringEnum<InvoiceStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator InvoiceStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
