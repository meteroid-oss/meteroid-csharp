// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a customer's usage does once the credit it can use runs out, in the words of a feature's
/// <c>at_limit</c>: what each subscription's plan says, or for this customer always refused at zero or
/// always invoiced past it.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<UsageAtZero>))]
public readonly partial record struct UsageAtZero(string Value) : IStringEnum<UsageAtZero>
{
    /// <summary><c>follow_plan</c></summary>
    public static UsageAtZero FollowPlan { get; } = new("follow_plan");

    /// <summary><c>deny_new</c></summary>
    public static UsageAtZero DenyNew { get; } = new("deny_new");

    /// <summary><c>allow_and_bill</c></summary>
    public static UsageAtZero AllowAndBill { get; } = new("allow_and_bill");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "follow_plan" or "deny_new" or "allow_and_bill";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>follow_plan</c></summary>
        public const string FollowPlan = "follow_plan";

        /// <summary><c>deny_new</c></summary>
        public const string DenyNew = "deny_new";

        /// <summary><c>allow_and_bill</c></summary>
        public const string AllowAndBill = "allow_and_bill";
    }

    static UsageAtZero IStringEnum<UsageAtZero>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator UsageAtZero(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
