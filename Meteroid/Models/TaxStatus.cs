// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How the customer's invoices are taxed: normally, not at all (with an <c>exemption_reason</c>), or
/// with the tax due by the customer (reverse charge). <c>taxable</c>: taxed at the rates that apply
/// (the default); <c>exempt</c>: no tax, the <c>exemption_reason</c> printed; <c>reverse_charge</c>: no tax
/// charged, the customer accounts for it.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<TaxStatus>))]
public readonly partial record struct TaxStatus(string Value) : IStringEnum<TaxStatus>
{
    /// <summary><c>taxable</c></summary>
    public static TaxStatus Taxable { get; } = new("taxable");

    /// <summary><c>exempt</c></summary>
    public static TaxStatus Exempt { get; } = new("exempt");

    /// <summary><c>reverse_charge</c></summary>
    public static TaxStatus ReverseCharge { get; } = new("reverse_charge");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "taxable" or "exempt" or "reverse_charge";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>taxable</c></summary>
        public const string Taxable = "taxable";

        /// <summary><c>exempt</c></summary>
        public const string Exempt = "exempt";

        /// <summary><c>reverse_charge</c></summary>
        public const string ReverseCharge = "reverse_charge";
    }

    static TaxStatus IStringEnum<TaxStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator TaxStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
