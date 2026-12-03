// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What created a subscription, on a <c>subscription.created</c> it was not asked for alone.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<SubscriptionOrigin>))]
public readonly partial record struct SubscriptionOrigin(string Value) : IStringEnum<SubscriptionOrigin>
{
    /// <summary><c>signup_plan_backfill</c></summary>
    public static SubscriptionOrigin SignupPlanBackfill { get; } = new("signup_plan_backfill");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "signup_plan_backfill";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>signup_plan_backfill</c></summary>
        public const string SignupPlanBackfill = "signup_plan_backfill";
    }

    static SubscriptionOrigin IStringEnum<SubscriptionOrigin>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator SubscriptionOrigin(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
