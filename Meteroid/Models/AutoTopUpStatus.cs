// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Whether automatic top-up charges: <c>active</c> charges at the threshold; <c>disabled</c> is turned
/// off, its terms kept; <c>suspended</c> stopped after failed or reversed payments, a price increase
/// or a change of the customer's currency, or until the customer confirms terms an operator
/// changed.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<AutoTopUpStatus>))]
public readonly partial record struct AutoTopUpStatus(string Value) : IStringEnum<AutoTopUpStatus>
{
    /// <summary><c>active</c></summary>
    public static AutoTopUpStatus Active { get; } = new("active");

    /// <summary><c>disabled</c></summary>
    public static AutoTopUpStatus Disabled { get; } = new("disabled");

    /// <summary><c>suspended</c></summary>
    public static AutoTopUpStatus Suspended { get; } = new("suspended");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "active" or "disabled" or "suspended";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>active</c></summary>
        public const string Active = "active";

        /// <summary><c>disabled</c></summary>
        public const string Disabled = "disabled";

        /// <summary><c>suspended</c></summary>
        public const string Suspended = "suspended";
    }

    static AutoTopUpStatus IStringEnum<AutoTopUpStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator AutoTopUpStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
