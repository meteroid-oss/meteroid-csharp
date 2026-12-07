// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Why an invoice was issued: <c>recurring</c>, a period of a subscription; <c>one_off</c>, by hand or
/// for a purchase; <c>adjustment</c>, what a subscription change billed at once (prorated seats, a
/// plan or level change…); <c>usage_threshold</c>, usage billed early, past its threshold; <c>final</c>,
/// what a subscription ended at once consumed after its period's own invoice.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<InvoiceType>))]
public readonly partial record struct InvoiceType(string Value) : IStringEnum<InvoiceType>
{
    /// <summary><c>recurring</c></summary>
    public static InvoiceType Recurring { get; } = new("recurring");

    /// <summary><c>one_off</c></summary>
    public static InvoiceType OneOff { get; } = new("one_off");

    /// <summary><c>adjustment</c></summary>
    public static InvoiceType Adjustment { get; } = new("adjustment");

    /// <summary><c>usage_threshold</c></summary>
    public static InvoiceType UsageThreshold { get; } = new("usage_threshold");

    /// <summary><c>final</c></summary>
    public static InvoiceType Final { get; } = new("final");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "recurring" or "one_off" or "adjustment" or "usage_threshold" or "final";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>recurring</c></summary>
        public const string Recurring = "recurring";

        /// <summary><c>one_off</c></summary>
        public const string OneOff = "one_off";

        /// <summary><c>adjustment</c></summary>
        public const string Adjustment = "adjustment";

        /// <summary><c>usage_threshold</c></summary>
        public const string UsageThreshold = "usage_threshold";

        /// <summary><c>final</c></summary>
        public const string Final = "final";
    }

    static InvoiceType IStringEnum<InvoiceType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator InvoiceType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
