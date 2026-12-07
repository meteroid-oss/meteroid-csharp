// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Why a tax applies at no rate: <c>reverse_charge</c>, the tax is due by the customer;
/// <c>tax_exempt</c>, the customer is exempt; <c>not_registered</c>, no tax applied and no reason is known
/// (no country, tax resolved outside Meteroid…); <c>export</c>, sold outside the seller's territory;
/// <c>no_vat_territory</c>, taxable where VAT does not apply in the seller's own territory.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<TaxExemption>))]
public readonly partial record struct TaxExemption(string Value) : IStringEnum<TaxExemption>
{
    /// <summary><c>reverse_charge</c></summary>
    public static TaxExemption ReverseCharge { get; } = new("reverse_charge");

    /// <summary><c>tax_exempt</c></summary>
    public static TaxExemption TaxExempt { get; } = new("tax_exempt");

    /// <summary><c>not_registered</c></summary>
    public static TaxExemption NotRegistered { get; } = new("not_registered");

    /// <summary><c>export</c></summary>
    public static TaxExemption Export { get; } = new("export");

    /// <summary><c>no_vat_territory</c></summary>
    public static TaxExemption NoVatTerritory { get; } = new("no_vat_territory");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value is "reverse_charge" or "tax_exempt" or "not_registered" or "export" or "no_vat_territory";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>reverse_charge</c></summary>
        public const string ReverseCharge = "reverse_charge";

        /// <summary><c>tax_exempt</c></summary>
        public const string TaxExempt = "tax_exempt";

        /// <summary><c>not_registered</c></summary>
        public const string NotRegistered = "not_registered";

        /// <summary><c>export</c></summary>
        public const string Export = "export";

        /// <summary><c>no_vat_territory</c></summary>
        public const string NoVatTerritory = "no_vat_territory";
    }

    static TaxExemption IStringEnum<TaxExemption>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator TaxExemption(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
