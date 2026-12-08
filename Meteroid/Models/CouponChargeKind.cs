// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a charge bills for, as the plan editor names it: a fixed fee (every period or once),
/// seats, usage (its levels and included amounts too), or a credit pack.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<CouponChargeKind>))]
public readonly partial record struct CouponChargeKind(string Value) : IStringEnum<CouponChargeKind>
{
    /// <summary><c>fixed</c></summary>
    public static CouponChargeKind Fixed { get; } = new("fixed");

    /// <summary><c>seats</c></summary>
    public static CouponChargeKind Seats { get; } = new("seats");

    /// <summary><c>usage</c></summary>
    public static CouponChargeKind Usage { get; } = new("usage");

    /// <summary><c>credit</c></summary>
    public static CouponChargeKind Credit { get; } = new("credit");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "fixed" or "seats" or "usage" or "credit";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>fixed</c></summary>
        public const string Fixed = "fixed";

        /// <summary><c>seats</c></summary>
        public const string Seats = "seats";

        /// <summary><c>usage</c></summary>
        public const string Usage = "usage";

        /// <summary><c>credit</c></summary>
        public const string Credit = "credit";
    }

    static CouponChargeKind IStringEnum<CouponChargeKind>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator CouponChargeKind(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
