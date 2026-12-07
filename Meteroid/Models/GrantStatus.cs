// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a grant is: <c>pending</c> until its <c>effective_at</c>, then <c>active</c>, <c>depleted</c> once spent,
/// or <c>expired</c> once lapsed.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<GrantStatus>))]
public readonly partial record struct GrantStatus(string Value) : IStringEnum<GrantStatus>
{
    /// <summary><c>pending</c></summary>
    public static GrantStatus Pending { get; } = new("pending");

    /// <summary><c>active</c></summary>
    public static GrantStatus Active { get; } = new("active");

    /// <summary><c>depleted</c></summary>
    public static GrantStatus Depleted { get; } = new("depleted");

    /// <summary><c>expired</c></summary>
    public static GrantStatus Expired { get; } = new("expired");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "pending" or "active" or "depleted" or "expired";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>pending</c></summary>
        public const string Pending = "pending";

        /// <summary><c>active</c></summary>
        public const string Active = "active";

        /// <summary><c>depleted</c></summary>
        public const string Depleted = "depleted";

        /// <summary><c>expired</c></summary>
        public const string Expired = "expired";
    }

    static GrantStatus IStringEnum<GrantStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator GrantStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
