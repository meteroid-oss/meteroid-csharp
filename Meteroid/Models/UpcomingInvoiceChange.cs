// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What the next invoice settles besides renewing the period: <c>ends</c>, the subscription's final
/// invoice (cancelled, or reaching its end date); <c>plan_change</c>, a scheduled plan change takes
/// effect on its date; <c>amendment</c>, a scheduled amendment does.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<UpcomingInvoiceChange>))]
public readonly partial record struct UpcomingInvoiceChange(string Value) : IStringEnum<UpcomingInvoiceChange>
{
    /// <summary><c>ends</c></summary>
    public static UpcomingInvoiceChange Ends { get; } = new("ends");

    /// <summary><c>plan_change</c></summary>
    public static UpcomingInvoiceChange PlanChange { get; } = new("plan_change");

    /// <summary><c>amendment</c></summary>
    public static UpcomingInvoiceChange Amendment { get; } = new("amendment");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "ends" or "plan_change" or "amendment";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>ends</c></summary>
        public const string Ends = "ends";

        /// <summary><c>plan_change</c></summary>
        public const string PlanChange = "plan_change";

        /// <summary><c>amendment</c></summary>
        public const string Amendment = "amendment";
    }

    static UpcomingInvoiceChange IStringEnum<UpcomingInvoiceChange>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator UpcomingInvoiceChange(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
