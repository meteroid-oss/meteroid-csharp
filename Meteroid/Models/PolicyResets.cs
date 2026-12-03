// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<PolicyResets>))]
public readonly partial record struct PolicyResets(string Value) : IStringEnum<PolicyResets>
{
    /// <summary><c>BILLING_CYCLE</c></summary>
    public static PolicyResets BillingCycle { get; } = new("BILLING_CYCLE");

    /// <summary><c>CALENDAR</c></summary>
    public static PolicyResets Calendar { get; } = new("CALENDAR");

    /// <summary><c>FIXED</c></summary>
    public static PolicyResets Fixed { get; } = new("FIXED");

    /// <summary><c>SLIDING</c></summary>
    public static PolicyResets Sliding { get; } = new("SLIDING");

    /// <summary><c>NEVER</c></summary>
    public static PolicyResets Never { get; } = new("NEVER");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "BILLING_CYCLE" or "CALENDAR" or "FIXED" or "SLIDING" or "NEVER";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>BILLING_CYCLE</c></summary>
        public const string BillingCycle = "BILLING_CYCLE";

        /// <summary><c>CALENDAR</c></summary>
        public const string Calendar = "CALENDAR";

        /// <summary><c>FIXED</c></summary>
        public const string Fixed = "FIXED";

        /// <summary><c>SLIDING</c></summary>
        public const string Sliding = "SLIDING";

        /// <summary><c>NEVER</c></summary>
        public const string Never = "NEVER";
    }

    static PolicyResets IStringEnum<PolicyResets>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator PolicyResets(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
