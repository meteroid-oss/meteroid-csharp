// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<EntitlementTier>))]
public readonly partial record struct EntitlementTier(string Value) : IStringEnum<EntitlementTier>
{
    /// <summary><c>DEFAULT</c></summary>
    public static EntitlementTier Default { get; } = new("DEFAULT");

    /// <summary><c>PLAN</c></summary>
    public static EntitlementTier Plan { get; } = new("PLAN");

    /// <summary><c>PLAN_VERSION</c></summary>
    public static EntitlementTier PlanVersion { get; } = new("PLAN_VERSION");

    /// <summary><c>SUBSCRIPTION</c></summary>
    public static EntitlementTier Subscription { get; } = new("SUBSCRIPTION");

    /// <summary><c>ADD_ON</c></summary>
    public static EntitlementTier AddOn { get; } = new("ADD_ON");

    /// <summary><c>CUSTOMER</c></summary>
    public static EntitlementTier Customer { get; } = new("CUSTOMER");

    /// <summary><c>RESOURCE_OVERRIDE</c></summary>
    public static EntitlementTier ResourceOverride { get; } = new("RESOURCE_OVERRIDE");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "DEFAULT"
                or "PLAN"
                or "PLAN_VERSION"
                or "SUBSCRIPTION"
                or "ADD_ON"
                or "CUSTOMER"
                or "RESOURCE_OVERRIDE";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>DEFAULT</c></summary>
        public const string Default = "DEFAULT";

        /// <summary><c>PLAN</c></summary>
        public const string Plan = "PLAN";

        /// <summary><c>PLAN_VERSION</c></summary>
        public const string PlanVersion = "PLAN_VERSION";

        /// <summary><c>SUBSCRIPTION</c></summary>
        public const string Subscription = "SUBSCRIPTION";

        /// <summary><c>ADD_ON</c></summary>
        public const string AddOn = "ADD_ON";

        /// <summary><c>CUSTOMER</c></summary>
        public const string Customer = "CUSTOMER";

        /// <summary><c>RESOURCE_OVERRIDE</c></summary>
        public const string ResourceOverride = "RESOURCE_OVERRIDE";
    }

    static EntitlementTier IStringEnum<EntitlementTier>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator EntitlementTier(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
