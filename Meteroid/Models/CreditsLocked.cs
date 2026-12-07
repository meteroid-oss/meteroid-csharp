// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Why the dashboard does not edit a grant's credits from the grant: they are edited on the
/// credit charges.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<CreditsLocked>))]
public readonly partial record struct CreditsLocked(string Value) : IStringEnum<CreditsLocked>
{
    /// <summary><c>published</c></summary>
    public static CreditsLocked Published { get; } = new("published");

    /// <summary><c>several_charges</c></summary>
    public static CreditsLocked SeveralCharges { get; } = new("several_charges");

    /// <summary><c>varies</c></summary>
    public static CreditsLocked Varies { get; } = new("varies");

    /// <summary><c>add_on</c></summary>
    public static CreditsLocked AddOn { get; } = new("add_on");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "published" or "several_charges" or "varies" or "add_on";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>published</c></summary>
        public const string Published = "published";

        /// <summary><c>several_charges</c></summary>
        public const string SeveralCharges = "several_charges";

        /// <summary><c>varies</c></summary>
        public const string Varies = "varies";

        /// <summary><c>add_on</c></summary>
        public const string AddOn = "add_on";
    }

    static CreditsLocked IStringEnum<CreditsLocked>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator CreditsLocked(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
