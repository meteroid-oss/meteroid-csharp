// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a row sits in the order rows apply in, first to last: the feature's defaults for
/// everyone, its defaults where held, the plan, the plan version, the subscription, its add-ons,
/// the customer's override, and an override for one resource.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<EntitlementTier>))]
public readonly partial record struct EntitlementTier(string Value) : IStringEnum<EntitlementTier>
{
    /// <summary><c>default_for_everyone</c></summary>
    public static EntitlementTier DefaultForEveryone { get; } = new("default_for_everyone");

    /// <summary><c>default</c></summary>
    public static EntitlementTier Default { get; } = new("default");

    /// <summary><c>plan</c></summary>
    public static EntitlementTier Plan { get; } = new("plan");

    /// <summary><c>plan_version</c></summary>
    public static EntitlementTier PlanVersion { get; } = new("plan_version");

    /// <summary><c>subscription</c></summary>
    public static EntitlementTier Subscription { get; } = new("subscription");

    /// <summary><c>add_on</c></summary>
    public static EntitlementTier AddOn { get; } = new("add_on");

    /// <summary><c>customer_override</c></summary>
    public static EntitlementTier CustomerOverride { get; } = new("customer_override");

    /// <summary><c>override_for_resource</c></summary>
    public static EntitlementTier OverrideForResource { get; } = new("override_for_resource");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "default_for_everyone"
                or "default"
                or "plan"
                or "plan_version"
                or "subscription"
                or "add_on"
                or "customer_override"
                or "override_for_resource";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>default_for_everyone</c></summary>
        public const string DefaultForEveryone = "default_for_everyone";

        /// <summary><c>default</c></summary>
        public const string Default = "default";

        /// <summary><c>plan</c></summary>
        public const string Plan = "plan";

        /// <summary><c>plan_version</c></summary>
        public const string PlanVersion = "plan_version";

        /// <summary><c>subscription</c></summary>
        public const string Subscription = "subscription";

        /// <summary><c>add_on</c></summary>
        public const string AddOn = "add_on";

        /// <summary><c>customer_override</c></summary>
        public const string CustomerOverride = "customer_override";

        /// <summary><c>override_for_resource</c></summary>
        public const string OverrideForResource = "override_for_resource";
    }

    static EntitlementTier IStringEnum<EntitlementTier>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator EntitlementTier(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
