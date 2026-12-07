// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What the checkout buys: <c>self_serve</c> a new subscription, created when it is paid
/// (<c>POST /checkout-sessions</c>); <c>subscription_activation</c> the activation of a subscription
/// waiting for its checkout; <c>plan_change</c> a plan change of a subscription, from the customer
/// portal or a plan change asking <c>checkout</c>; <c>add_on_purchase</c> an add-on bought for a
/// subscription, from the customer portal.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<CheckoutKind>))]
public readonly partial record struct CheckoutKind(string Value) : IStringEnum<CheckoutKind>
{
    /// <summary><c>self_serve</c></summary>
    public static CheckoutKind SelfServe { get; } = new("self_serve");

    /// <summary><c>subscription_activation</c></summary>
    public static CheckoutKind SubscriptionActivation { get; } = new("subscription_activation");

    /// <summary><c>plan_change</c></summary>
    public static CheckoutKind PlanChange { get; } = new("plan_change");

    /// <summary><c>add_on_purchase</c></summary>
    public static CheckoutKind AddOnPurchase { get; } = new("add_on_purchase");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "self_serve" or "subscription_activation" or "plan_change" or "add_on_purchase";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>self_serve</c></summary>
        public const string SelfServe = "self_serve";

        /// <summary><c>subscription_activation</c></summary>
        public const string SubscriptionActivation = "subscription_activation";

        /// <summary><c>plan_change</c></summary>
        public const string PlanChange = "plan_change";

        /// <summary><c>add_on_purchase</c></summary>
        public const string AddOnPurchase = "add_on_purchase";
    }

    static CheckoutKind IStringEnum<CheckoutKind>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator CheckoutKind(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
