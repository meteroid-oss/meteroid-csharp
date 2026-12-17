// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// An event type, as a payload's <c>type</c> names it: the resource and what happened to it
/// (<c>invoice.paid</c>).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<EventType>))]
public readonly partial record struct EventType(string Value) : IStringEnum<EventType>
{
    /// <summary><c>metric.created</c></summary>
    public static EventType MetricCreated { get; } = new("metric.created");

    /// <summary><c>customer.created</c></summary>
    public static EventType CustomerCreated { get; } = new("customer.created");

    /// <summary><c>customer.updated</c></summary>
    public static EventType CustomerUpdated { get; } = new("customer.updated");

    /// <summary><c>subscription.created</c></summary>
    public static EventType SubscriptionCreated { get; } = new("subscription.created");

    /// <summary><c>subscription.updated</c></summary>
    public static EventType SubscriptionUpdated { get; } = new("subscription.updated");

    /// <summary><c>subscription.cancelled</c></summary>
    public static EventType SubscriptionCancelled { get; } = new("subscription.cancelled");

    /// <summary><c>subscription.ended</c></summary>
    public static EventType SubscriptionEnded { get; } = new("subscription.ended");

    /// <summary><c>invoice.created</c></summary>
    public static EventType InvoiceCreated { get; } = new("invoice.created");

    /// <summary><c>invoice.finalized</c></summary>
    public static EventType InvoiceFinalized { get; } = new("invoice.finalized");

    /// <summary><c>invoice.paid</c></summary>
    public static EventType InvoicePaid { get; } = new("invoice.paid");

    /// <summary><c>invoice.voided</c></summary>
    public static EventType InvoiceVoided { get; } = new("invoice.voided");

    /// <summary><c>invoice.closed</c></summary>
    public static EventType InvoiceClosed { get; } = new("invoice.closed");

    /// <summary><c>invoice.marked_uncollectible</c></summary>
    public static EventType InvoiceMarkedUncollectible { get; } = new("invoice.marked_uncollectible");

    /// <summary><c>invoice.consolidated</c></summary>
    public static EventType InvoiceConsolidated { get; } = new("invoice.consolidated");

    /// <summary><c>invoice.deleted</c></summary>
    public static EventType InvoiceDeleted { get; } = new("invoice.deleted");

    /// <summary><c>invoice.accounting_pdf_generated</c></summary>
    public static EventType InvoiceAccountingPdfGenerated { get; } = new("invoice.accounting_pdf_generated");

    /// <summary><c>quote.accepted</c></summary>
    public static EventType QuoteAccepted { get; } = new("quote.accepted");

    /// <summary><c>quote.converted</c></summary>
    public static EventType QuoteConverted { get; } = new("quote.converted");

    /// <summary><c>quote.sent</c></summary>
    public static EventType QuoteSent { get; } = new("quote.sent");

    /// <summary><c>quote.declined</c></summary>
    public static EventType QuoteDeclined { get; } = new("quote.declined");

    /// <summary><c>quote.cancelled</c></summary>
    public static EventType QuoteCancelled { get; } = new("quote.cancelled");

    /// <summary><c>quote.expired</c></summary>
    public static EventType QuoteExpired { get; } = new("quote.expired");

    /// <summary><c>quote.conversion_failed</c></summary>
    public static EventType QuoteConversionFailed { get; } = new("quote.conversion_failed");

    /// <summary><c>credit_note.created</c></summary>
    public static EventType CreditNoteCreated { get; } = new("credit_note.created");

    /// <summary><c>credit_note.finalized</c></summary>
    public static EventType CreditNoteFinalized { get; } = new("credit_note.finalized");

    /// <summary><c>credit_note.voided</c></summary>
    public static EventType CreditNoteVoided { get; } = new("credit_note.voided");

    /// <summary><c>plan.created</c></summary>
    public static EventType PlanCreated { get; } = new("plan.created");

    /// <summary><c>plan.published</c></summary>
    public static EventType PlanPublished { get; } = new("plan.published");

    /// <summary><c>plan.archived</c></summary>
    public static EventType PlanArchived { get; } = new("plan.archived");

    /// <summary><c>product.created</c></summary>
    public static EventType ProductCreated { get; } = new("product.created");

    /// <summary><c>product.updated</c></summary>
    public static EventType ProductUpdated { get; } = new("product.updated");

    /// <summary><c>product.archived</c></summary>
    public static EventType ProductArchived { get; } = new("product.archived");

    /// <summary><c>metric.updated</c></summary>
    public static EventType MetricUpdated { get; } = new("metric.updated");

    /// <summary><c>metric.archived</c></summary>
    public static EventType MetricArchived { get; } = new("metric.archived");

    /// <summary><c>coupon.created</c></summary>
    public static EventType CouponCreated { get; } = new("coupon.created");

    /// <summary><c>coupon.updated</c></summary>
    public static EventType CouponUpdated { get; } = new("coupon.updated");

    /// <summary><c>coupon.archived</c></summary>
    public static EventType CouponArchived { get; } = new("coupon.archived");

    /// <summary><c>addon.created</c></summary>
    public static EventType AddonCreated { get; } = new("addon.created");

    /// <summary><c>addon.updated</c></summary>
    public static EventType AddonUpdated { get; } = new("addon.updated");

    /// <summary><c>addon.archived</c></summary>
    public static EventType AddonArchived { get; } = new("addon.archived");

    /// <summary><c>refund.issued</c></summary>
    public static EventType RefundIssued { get; } = new("refund.issued");

    /// <summary><c>refund.settled</c></summary>
    public static EventType RefundSettled { get; } = new("refund.settled");

    /// <summary><c>refund.failed</c></summary>
    public static EventType RefundFailed { get; } = new("refund.failed");

    /// <summary><c>payment.reversed</c></summary>
    public static EventType PaymentReversed { get; } = new("payment.reversed");

    /// <summary><c>payment.reinstated</c></summary>
    public static EventType PaymentReinstated { get; } = new("payment.reinstated");

    /// <summary><c>payment.failed</c></summary>
    public static EventType PaymentFailed { get; } = new("payment.failed");

    /// <summary><c>payment.succeeded</c></summary>
    public static EventType PaymentSucceeded { get; } = new("payment.succeeded");

    /// <summary><c>wallet.funded</c></summary>
    public static EventType WalletFunded { get; } = new("wallet.funded");

    /// <summary><c>wallet.debited</c></summary>
    public static EventType WalletDebited { get; } = new("wallet.debited");

    /// <summary><c>wallet.balance_low</c></summary>
    public static EventType WalletBalanceLow { get; } = new("wallet.balance_low");

    /// <summary><c>wallet.credit_unrecovered</c></summary>
    public static EventType WalletCreditUnrecovered { get; } = new("wallet.credit_unrecovered");

    /// <summary><c>wallet.credit_recovered</c></summary>
    public static EventType WalletCreditRecovered { get; } = new("wallet.credit_recovered");

    /// <summary><c>wallet.auto_top_up_failed</c></summary>
    public static EventType WalletAutoTopUpFailed { get; } = new("wallet.auto_top_up_failed");

    /// <summary><c>wallet.auto_top_up_suspended</c></summary>
    public static EventType WalletAutoTopUpSuspended { get; } = new("wallet.auto_top_up_suspended");

    /// <summary><c>wallet.auto_top_up_consent_changed</c></summary>
    public static EventType WalletAutoTopUpConsentChanged { get; } = new("wallet.auto_top_up_consent_changed");

    /// <summary><c>wallet.depleted</c></summary>
    public static EventType WalletDepleted { get; } = new("wallet.depleted");

    /// <summary><c>wallet.recovered</c></summary>
    public static EventType WalletRecovered { get; } = new("wallet.recovered");

    /// <summary><c>wallet.auto_top_up_cap_reached</c></summary>
    public static EventType WalletAutoTopUpCapReached { get; } = new("wallet.auto_top_up_cap_reached");

    /// <summary><c>credit_grant.expired</c></summary>
    public static EventType CreditGrantExpired { get; } = new("credit_grant.expired");

    /// <summary><c>credit_grant.updated</c></summary>
    public static EventType CreditGrantUpdated { get; } = new("credit_grant.updated");

    /// <summary><c>entitlement.usage_threshold_reached</c></summary>
    public static EventType EntitlementUsageThresholdReached { get; } = new("entitlement.usage_threshold_reached");

    /// <summary><c>entitlement.limit_reached</c></summary>
    public static EventType EntitlementLimitReached { get; } = new("entitlement.limit_reached");

    /// <summary><c>spend_limit.threshold_reached</c></summary>
    public static EventType SpendLimitThresholdReached { get; } = new("spend_limit.threshold_reached");

    /// <summary><c>spend_limit.reached</c></summary>
    public static EventType SpendLimitReached { get; } = new("spend_limit.reached");

    /// <summary><c>spend_limit.cleared</c></summary>
    public static EventType SpendLimitCleared { get; } = new("spend_limit.cleared");

    /// <summary><c>checkout_session.payment_kept_as_credit</c></summary>
    public static EventType CheckoutSessionPaymentKeptAsCredit { get; } =
        new("checkout_session.payment_kept_as_credit");

    /// <summary><c>retention.session_completed</c></summary>
    public static EventType RetentionSessionCompleted { get; } = new("retention.session_completed");

    /// <summary><c>retention.contact_requested</c></summary>
    public static EventType RetentionContactRequested { get; } = new("retention.contact_requested");

    /// <summary><c>feature_request.created</c></summary>
    public static EventType FeatureRequestCreated { get; } = new("feature_request.created");

    /// <summary><c>feature_request.resolved</c></summary>
    public static EventType FeatureRequestResolved { get; } = new("feature_request.resolved");

    /// <summary><c>alert.triggered</c></summary>
    public static EventType AlertTriggered { get; } = new("alert.triggered");

    /// <summary><c>subscription.renewal_upcoming</c></summary>
    public static EventType SubscriptionRenewalUpcoming { get; } = new("subscription.renewal_upcoming");

    /// <summary><c>invoice.finalize_failed</c></summary>
    public static EventType InvoiceFinalizeFailed { get; } = new("invoice.finalize_failed");

    /// <summary><c>entitlement.override_ending_soon</c></summary>
    public static EventType EntitlementOverrideEndingSoon { get; } = new("entitlement.override_ending_soon");

    /// <summary><c>entitlement.override_ended</c></summary>
    public static EventType EntitlementOverrideEnded { get; } = new("entitlement.override_ended");

    /// <summary><c>subscription.trial_ending_soon</c></summary>
    public static EventType SubscriptionTrialEndingSoon { get; } = new("subscription.trial_ending_soon");

    /// <summary><c>customer_signal.raised</c></summary>
    public static EventType CustomerSignalRaised { get; } = new("customer_signal.raised");

    /// <summary><c>customer_signal.escalated</c></summary>
    public static EventType CustomerSignalEscalated { get; } = new("customer_signal.escalated");

    /// <summary><c>customer_signal.resolved</c></summary>
    public static EventType CustomerSignalResolved { get; } = new("customer_signal.resolved");

    /// <summary><c>subscription.trial_ended</c></summary>
    public static EventType SubscriptionTrialEnded { get; } = new("subscription.trial_ended");

    /// <summary><c>offer.applied</c></summary>
    public static EventType OfferApplied { get; } = new("offer.applied");

    /// <summary><c>offer.grant_ended</c></summary>
    public static EventType OfferGrantEnded { get; } = new("offer.grant_ended");

    /// <summary><c>subscription.price_change.scheduled</c></summary>
    public static EventType SubscriptionPriceChangeScheduled { get; } = new("subscription.price_change.scheduled");

    /// <summary><c>subscription.price_change.applied</c></summary>
    public static EventType SubscriptionPriceChangeApplied { get; } = new("subscription.price_change.applied");

    /// <summary><c>subscription.price_change.withdrawn</c></summary>
    public static EventType SubscriptionPriceChangeWithdrawn { get; } = new("subscription.price_change.withdrawn");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "metric.created"
                or "customer.created"
                or "customer.updated"
                or "subscription.created"
                or "subscription.updated"
                or "subscription.cancelled"
                or "subscription.ended"
                or "invoice.created"
                or "invoice.finalized"
                or "invoice.paid"
                or "invoice.voided"
                or "invoice.closed"
                or "invoice.marked_uncollectible"
                or "invoice.consolidated"
                or "invoice.deleted"
                or "invoice.accounting_pdf_generated"
                or "quote.accepted"
                or "quote.converted"
                or "quote.sent"
                or "quote.declined"
                or "quote.cancelled"
                or "quote.expired"
                or "quote.conversion_failed"
                or "credit_note.created"
                or "credit_note.finalized"
                or "credit_note.voided"
                or "plan.created"
                or "plan.published"
                or "plan.archived"
                or "product.created"
                or "product.updated"
                or "product.archived"
                or "metric.updated"
                or "metric.archived"
                or "coupon.created"
                or "coupon.updated"
                or "coupon.archived"
                or "addon.created"
                or "addon.updated"
                or "addon.archived"
                or "refund.issued"
                or "refund.settled"
                or "refund.failed"
                or "payment.reversed"
                or "payment.reinstated"
                or "payment.failed"
                or "payment.succeeded"
                or "wallet.funded"
                or "wallet.debited"
                or "wallet.balance_low"
                or "wallet.credit_unrecovered"
                or "wallet.credit_recovered"
                or "wallet.auto_top_up_failed"
                or "wallet.auto_top_up_suspended"
                or "wallet.auto_top_up_consent_changed"
                or "wallet.depleted"
                or "wallet.recovered"
                or "wallet.auto_top_up_cap_reached"
                or "credit_grant.expired"
                or "credit_grant.updated"
                or "entitlement.usage_threshold_reached"
                or "entitlement.limit_reached"
                or "spend_limit.threshold_reached"
                or "spend_limit.reached"
                or "spend_limit.cleared"
                or "checkout_session.payment_kept_as_credit"
                or "retention.session_completed"
                or "retention.contact_requested"
                or "feature_request.created"
                or "feature_request.resolved"
                or "alert.triggered"
                or "subscription.renewal_upcoming"
                or "invoice.finalize_failed"
                or "entitlement.override_ending_soon"
                or "entitlement.override_ended"
                or "subscription.trial_ending_soon"
                or "customer_signal.raised"
                or "customer_signal.escalated"
                or "customer_signal.resolved"
                or "subscription.trial_ended"
                or "offer.applied"
                or "offer.grant_ended"
                or "subscription.price_change.scheduled"
                or "subscription.price_change.applied"
                or "subscription.price_change.withdrawn";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>metric.created</c></summary>
        public const string MetricCreated = "metric.created";

        /// <summary><c>customer.created</c></summary>
        public const string CustomerCreated = "customer.created";

        /// <summary><c>customer.updated</c></summary>
        public const string CustomerUpdated = "customer.updated";

        /// <summary><c>subscription.created</c></summary>
        public const string SubscriptionCreated = "subscription.created";

        /// <summary><c>subscription.updated</c></summary>
        public const string SubscriptionUpdated = "subscription.updated";

        /// <summary><c>subscription.cancelled</c></summary>
        public const string SubscriptionCancelled = "subscription.cancelled";

        /// <summary><c>subscription.ended</c></summary>
        public const string SubscriptionEnded = "subscription.ended";

        /// <summary><c>invoice.created</c></summary>
        public const string InvoiceCreated = "invoice.created";

        /// <summary><c>invoice.finalized</c></summary>
        public const string InvoiceFinalized = "invoice.finalized";

        /// <summary><c>invoice.paid</c></summary>
        public const string InvoicePaid = "invoice.paid";

        /// <summary><c>invoice.voided</c></summary>
        public const string InvoiceVoided = "invoice.voided";

        /// <summary><c>invoice.closed</c></summary>
        public const string InvoiceClosed = "invoice.closed";

        /// <summary><c>invoice.marked_uncollectible</c></summary>
        public const string InvoiceMarkedUncollectible = "invoice.marked_uncollectible";

        /// <summary><c>invoice.consolidated</c></summary>
        public const string InvoiceConsolidated = "invoice.consolidated";

        /// <summary><c>invoice.deleted</c></summary>
        public const string InvoiceDeleted = "invoice.deleted";

        /// <summary><c>invoice.accounting_pdf_generated</c></summary>
        public const string InvoiceAccountingPdfGenerated = "invoice.accounting_pdf_generated";

        /// <summary><c>quote.accepted</c></summary>
        public const string QuoteAccepted = "quote.accepted";

        /// <summary><c>quote.converted</c></summary>
        public const string QuoteConverted = "quote.converted";

        /// <summary><c>quote.sent</c></summary>
        public const string QuoteSent = "quote.sent";

        /// <summary><c>quote.declined</c></summary>
        public const string QuoteDeclined = "quote.declined";

        /// <summary><c>quote.cancelled</c></summary>
        public const string QuoteCancelled = "quote.cancelled";

        /// <summary><c>quote.expired</c></summary>
        public const string QuoteExpired = "quote.expired";

        /// <summary><c>quote.conversion_failed</c></summary>
        public const string QuoteConversionFailed = "quote.conversion_failed";

        /// <summary><c>credit_note.created</c></summary>
        public const string CreditNoteCreated = "credit_note.created";

        /// <summary><c>credit_note.finalized</c></summary>
        public const string CreditNoteFinalized = "credit_note.finalized";

        /// <summary><c>credit_note.voided</c></summary>
        public const string CreditNoteVoided = "credit_note.voided";

        /// <summary><c>plan.created</c></summary>
        public const string PlanCreated = "plan.created";

        /// <summary><c>plan.published</c></summary>
        public const string PlanPublished = "plan.published";

        /// <summary><c>plan.archived</c></summary>
        public const string PlanArchived = "plan.archived";

        /// <summary><c>product.created</c></summary>
        public const string ProductCreated = "product.created";

        /// <summary><c>product.updated</c></summary>
        public const string ProductUpdated = "product.updated";

        /// <summary><c>product.archived</c></summary>
        public const string ProductArchived = "product.archived";

        /// <summary><c>metric.updated</c></summary>
        public const string MetricUpdated = "metric.updated";

        /// <summary><c>metric.archived</c></summary>
        public const string MetricArchived = "metric.archived";

        /// <summary><c>coupon.created</c></summary>
        public const string CouponCreated = "coupon.created";

        /// <summary><c>coupon.updated</c></summary>
        public const string CouponUpdated = "coupon.updated";

        /// <summary><c>coupon.archived</c></summary>
        public const string CouponArchived = "coupon.archived";

        /// <summary><c>addon.created</c></summary>
        public const string AddonCreated = "addon.created";

        /// <summary><c>addon.updated</c></summary>
        public const string AddonUpdated = "addon.updated";

        /// <summary><c>addon.archived</c></summary>
        public const string AddonArchived = "addon.archived";

        /// <summary><c>refund.issued</c></summary>
        public const string RefundIssued = "refund.issued";

        /// <summary><c>refund.settled</c></summary>
        public const string RefundSettled = "refund.settled";

        /// <summary><c>refund.failed</c></summary>
        public const string RefundFailed = "refund.failed";

        /// <summary><c>payment.reversed</c></summary>
        public const string PaymentReversed = "payment.reversed";

        /// <summary><c>payment.reinstated</c></summary>
        public const string PaymentReinstated = "payment.reinstated";

        /// <summary><c>payment.failed</c></summary>
        public const string PaymentFailed = "payment.failed";

        /// <summary><c>payment.succeeded</c></summary>
        public const string PaymentSucceeded = "payment.succeeded";

        /// <summary><c>wallet.funded</c></summary>
        public const string WalletFunded = "wallet.funded";

        /// <summary><c>wallet.debited</c></summary>
        public const string WalletDebited = "wallet.debited";

        /// <summary><c>wallet.balance_low</c></summary>
        public const string WalletBalanceLow = "wallet.balance_low";

        /// <summary><c>wallet.credit_unrecovered</c></summary>
        public const string WalletCreditUnrecovered = "wallet.credit_unrecovered";

        /// <summary><c>wallet.credit_recovered</c></summary>
        public const string WalletCreditRecovered = "wallet.credit_recovered";

        /// <summary><c>wallet.auto_top_up_failed</c></summary>
        public const string WalletAutoTopUpFailed = "wallet.auto_top_up_failed";

        /// <summary><c>wallet.auto_top_up_suspended</c></summary>
        public const string WalletAutoTopUpSuspended = "wallet.auto_top_up_suspended";

        /// <summary><c>wallet.auto_top_up_consent_changed</c></summary>
        public const string WalletAutoTopUpConsentChanged = "wallet.auto_top_up_consent_changed";

        /// <summary><c>wallet.depleted</c></summary>
        public const string WalletDepleted = "wallet.depleted";

        /// <summary><c>wallet.recovered</c></summary>
        public const string WalletRecovered = "wallet.recovered";

        /// <summary><c>wallet.auto_top_up_cap_reached</c></summary>
        public const string WalletAutoTopUpCapReached = "wallet.auto_top_up_cap_reached";

        /// <summary><c>credit_grant.expired</c></summary>
        public const string CreditGrantExpired = "credit_grant.expired";

        /// <summary><c>credit_grant.updated</c></summary>
        public const string CreditGrantUpdated = "credit_grant.updated";

        /// <summary><c>entitlement.usage_threshold_reached</c></summary>
        public const string EntitlementUsageThresholdReached = "entitlement.usage_threshold_reached";

        /// <summary><c>entitlement.limit_reached</c></summary>
        public const string EntitlementLimitReached = "entitlement.limit_reached";

        /// <summary><c>spend_limit.threshold_reached</c></summary>
        public const string SpendLimitThresholdReached = "spend_limit.threshold_reached";

        /// <summary><c>spend_limit.reached</c></summary>
        public const string SpendLimitReached = "spend_limit.reached";

        /// <summary><c>spend_limit.cleared</c></summary>
        public const string SpendLimitCleared = "spend_limit.cleared";

        /// <summary><c>checkout_session.payment_kept_as_credit</c></summary>
        public const string CheckoutSessionPaymentKeptAsCredit = "checkout_session.payment_kept_as_credit";

        /// <summary><c>retention.session_completed</c></summary>
        public const string RetentionSessionCompleted = "retention.session_completed";

        /// <summary><c>retention.contact_requested</c></summary>
        public const string RetentionContactRequested = "retention.contact_requested";

        /// <summary><c>feature_request.created</c></summary>
        public const string FeatureRequestCreated = "feature_request.created";

        /// <summary><c>feature_request.resolved</c></summary>
        public const string FeatureRequestResolved = "feature_request.resolved";

        /// <summary><c>alert.triggered</c></summary>
        public const string AlertTriggered = "alert.triggered";

        /// <summary><c>subscription.renewal_upcoming</c></summary>
        public const string SubscriptionRenewalUpcoming = "subscription.renewal_upcoming";

        /// <summary><c>invoice.finalize_failed</c></summary>
        public const string InvoiceFinalizeFailed = "invoice.finalize_failed";

        /// <summary><c>entitlement.override_ending_soon</c></summary>
        public const string EntitlementOverrideEndingSoon = "entitlement.override_ending_soon";

        /// <summary><c>entitlement.override_ended</c></summary>
        public const string EntitlementOverrideEnded = "entitlement.override_ended";

        /// <summary><c>subscription.trial_ending_soon</c></summary>
        public const string SubscriptionTrialEndingSoon = "subscription.trial_ending_soon";

        /// <summary><c>customer_signal.raised</c></summary>
        public const string CustomerSignalRaised = "customer_signal.raised";

        /// <summary><c>customer_signal.escalated</c></summary>
        public const string CustomerSignalEscalated = "customer_signal.escalated";

        /// <summary><c>customer_signal.resolved</c></summary>
        public const string CustomerSignalResolved = "customer_signal.resolved";

        /// <summary><c>subscription.trial_ended</c></summary>
        public const string SubscriptionTrialEnded = "subscription.trial_ended";

        /// <summary><c>offer.applied</c></summary>
        public const string OfferApplied = "offer.applied";

        /// <summary><c>offer.grant_ended</c></summary>
        public const string OfferGrantEnded = "offer.grant_ended";

        /// <summary><c>subscription.price_change.scheduled</c></summary>
        public const string SubscriptionPriceChangeScheduled = "subscription.price_change.scheduled";

        /// <summary><c>subscription.price_change.applied</c></summary>
        public const string SubscriptionPriceChangeApplied = "subscription.price_change.applied";

        /// <summary><c>subscription.price_change.withdrawn</c></summary>
        public const string SubscriptionPriceChangeWithdrawn = "subscription.price_change.withdrawn";
    }

    static EventType IStringEnum<EventType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator EventType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}
