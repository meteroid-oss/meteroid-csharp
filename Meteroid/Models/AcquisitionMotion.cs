// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How the customer was acquired.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<AcquisitionMotion>))]
public readonly partial record struct AcquisitionMotion(string Value) : IStringEnum<AcquisitionMotion>
{
    /// <summary><c>self_serve</c></summary>
    public static AcquisitionMotion SelfServe { get; } = new("self_serve");

    /// <summary><c>sales</c></summary>
    public static AcquisitionMotion Sales { get; } = new("sales");

    /// <summary><c>partner</c></summary>
    public static AcquisitionMotion Partner { get; } = new("partner");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "self_serve" or "sales" or "partner";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>self_serve</c></summary>
        public const string SelfServe = "self_serve";

        /// <summary><c>sales</c></summary>
        public const string Sales = "sales";

        /// <summary><c>partner</c></summary>
        public const string Partner = "partner";
    }

    static AcquisitionMotion IStringEnum<AcquisitionMotion>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator AcquisitionMotion(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
