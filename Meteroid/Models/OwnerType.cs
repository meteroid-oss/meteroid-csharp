// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a row belongs to, which gives the order rows apply in.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<OwnerType>))]
public readonly partial record struct OwnerType(string Value) : IStringEnum<OwnerType>
{
    /// <summary><c>feature</c></summary>
    public static OwnerType Feature { get; } = new("feature");

    /// <summary><c>feature_everyone</c></summary>
    public static OwnerType FeatureEveryone { get; } = new("feature_everyone");

    /// <summary><c>plan</c></summary>
    public static OwnerType Plan { get; } = new("plan");

    /// <summary><c>plan_version</c></summary>
    public static OwnerType PlanVersion { get; } = new("plan_version");

    /// <summary><c>add_on</c></summary>
    public static OwnerType AddOn { get; } = new("add_on");

    /// <summary><c>subscription</c></summary>
    public static OwnerType Subscription { get; } = new("subscription");

    /// <summary><c>quote</c></summary>
    public static OwnerType Quote { get; } = new("quote");

    /// <summary><c>customer</c></summary>
    public static OwnerType Customer { get; } = new("customer");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "feature"
                or "feature_everyone"
                or "plan"
                or "plan_version"
                or "add_on"
                or "subscription"
                or "quote"
                or "customer";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>feature</c></summary>
        public const string Feature = "feature";

        /// <summary><c>feature_everyone</c></summary>
        public const string FeatureEveryone = "feature_everyone";

        /// <summary><c>plan</c></summary>
        public const string Plan = "plan";

        /// <summary><c>plan_version</c></summary>
        public const string PlanVersion = "plan_version";

        /// <summary><c>add_on</c></summary>
        public const string AddOn = "add_on";

        /// <summary><c>subscription</c></summary>
        public const string Subscription = "subscription";

        /// <summary><c>quote</c></summary>
        public const string Quote = "quote";

        /// <summary><c>customer</c></summary>
        public const string Customer = "customer";
    }

    static OwnerType IStringEnum<OwnerType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator OwnerType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
