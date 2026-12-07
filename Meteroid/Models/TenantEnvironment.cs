// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// The tenant's environment: <c>production</c> bills for real; the others are for tests.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<TenantEnvironment>))]
public readonly partial record struct TenantEnvironment(string Value) : IStringEnum<TenantEnvironment>
{
    /// <summary><c>production</c></summary>
    public static TenantEnvironment Production { get; } = new("production");

    /// <summary><c>staging</c></summary>
    public static TenantEnvironment Staging { get; } = new("staging");

    /// <summary><c>qa</c></summary>
    public static TenantEnvironment Qa { get; } = new("qa");

    /// <summary><c>development</c></summary>
    public static TenantEnvironment Development { get; } = new("development");

    /// <summary><c>sandbox</c></summary>
    public static TenantEnvironment Sandbox { get; } = new("sandbox");

    /// <summary><c>demo</c></summary>
    public static TenantEnvironment Demo { get; } = new("demo");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "production" or "staging" or "qa" or "development" or "sandbox" or "demo";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>production</c></summary>
        public const string Production = "production";

        /// <summary><c>staging</c></summary>
        public const string Staging = "staging";

        /// <summary><c>qa</c></summary>
        public const string Qa = "qa";

        /// <summary><c>development</c></summary>
        public const string Development = "development";

        /// <summary><c>sandbox</c></summary>
        public const string Sandbox = "sandbox";

        /// <summary><c>demo</c></summary>
        public const string Demo = "demo";
    }

    static TenantEnvironment IStringEnum<TenantEnvironment>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator TenantEnvironment(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
