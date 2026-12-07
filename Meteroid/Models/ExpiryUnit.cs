// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What an expiry counts in: <c>days</c>, <c>months</c>, or <c>billing_period</c> (at the end of the period
/// invoiced, without a <c>value</c>).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<ExpiryUnit>))]
public readonly partial record struct ExpiryUnit(string Value) : IStringEnum<ExpiryUnit>
{
    /// <summary><c>days</c></summary>
    public static ExpiryUnit Days { get; } = new("days");

    /// <summary><c>months</c></summary>
    public static ExpiryUnit Months { get; } = new("months");

    /// <summary><c>billing_period</c></summary>
    public static ExpiryUnit BillingPeriod { get; } = new("billing_period");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "days" or "months" or "billing_period";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>days</c></summary>
        public const string Days = "days";

        /// <summary><c>months</c></summary>
        public const string Months = "months";

        /// <summary><c>billing_period</c></summary>
        public const string BillingPeriod = "billing_period";
    }

    static ExpiryUnit IStringEnum<ExpiryUnit>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator ExpiryUnit(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
