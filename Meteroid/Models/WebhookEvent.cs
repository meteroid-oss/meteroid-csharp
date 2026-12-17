// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Any event's payload, told apart by its <c>type</c>: what an endpoint receives, whichever event types it subscribes to.
/// </summary>
/// <remarks>
/// Match on the nested variant records. <see cref="Unrecognized"/> holds variants added to the API
/// after this SDK version, as raw JSON.
/// </remarks>
[JsonConverter(typeof(WebhookEventConverter))]
public abstract partial record WebhookEvent
{
    private WebhookEvent() { }

    /// <summary>The <c>type</c> tag of this variant.</summary>
    public abstract string Type { get; }

    /// <summary>The <c>addon.archived</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record AddonArchived(AddonArchivedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "addon.archived";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="AddonArchived"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(AddonArchivedEvent value) => new AddonArchived(value);

    /// <summary>The <c>addon.created</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record AddonCreated(AddonCreatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "addon.created";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="AddonCreated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(AddonCreatedEvent value) => new AddonCreated(value);

    /// <summary>The <c>addon.updated</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record AddonUpdated(AddonUpdatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "addon.updated";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="AddonUpdated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(AddonUpdatedEvent value) => new AddonUpdated(value);

    /// <summary>The <c>alert.triggered</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record AlertTriggered(AlertTriggeredEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "alert.triggered";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="AlertTriggered"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(AlertTriggeredEvent value) => new AlertTriggered(value);

    /// <summary>The <c>checkout_session.payment_kept_as_credit</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record CheckoutSessionPaymentKeptAsCredit(CheckoutSessionPaymentKeptAsCreditEvent Value)
        : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "checkout_session.payment_kept_as_credit";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="CheckoutSessionPaymentKeptAsCredit"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(CheckoutSessionPaymentKeptAsCreditEvent value) =>
        new CheckoutSessionPaymentKeptAsCredit(value);

    /// <summary>The <c>coupon.archived</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record CouponArchived(CouponArchivedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "coupon.archived";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="CouponArchived"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(CouponArchivedEvent value) => new CouponArchived(value);

    /// <summary>The <c>coupon.created</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record CouponCreated(CouponCreatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "coupon.created";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="CouponCreated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(CouponCreatedEvent value) => new CouponCreated(value);

    /// <summary>The <c>coupon.updated</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record CouponUpdated(CouponUpdatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "coupon.updated";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="CouponUpdated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(CouponUpdatedEvent value) => new CouponUpdated(value);

    /// <summary>The <c>credit_grant.expired</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record CreditGrantExpired(CreditGrantExpiredEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "credit_grant.expired";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="CreditGrantExpired"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(CreditGrantExpiredEvent value) => new CreditGrantExpired(value);

    /// <summary>The <c>credit_grant.updated</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record CreditGrantUpdated(CreditGrantUpdatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "credit_grant.updated";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="CreditGrantUpdated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(CreditGrantUpdatedEvent value) => new CreditGrantUpdated(value);

    /// <summary>The <c>credit_note.created</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record CreditNoteCreated(CreditNoteCreatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "credit_note.created";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="CreditNoteCreated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(CreditNoteCreatedEvent value) => new CreditNoteCreated(value);

    /// <summary>The <c>credit_note.finalized</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record CreditNoteFinalized(CreditNoteFinalizedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "credit_note.finalized";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="CreditNoteFinalized"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(CreditNoteFinalizedEvent value) => new CreditNoteFinalized(value);

    /// <summary>The <c>credit_note.voided</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record CreditNoteVoided(CreditNoteVoidedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "credit_note.voided";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="CreditNoteVoided"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(CreditNoteVoidedEvent value) => new CreditNoteVoided(value);

    /// <summary>The <c>customer.created</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record CustomerCreated(CustomerCreatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "customer.created";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="CustomerCreated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(CustomerCreatedEvent value) => new CustomerCreated(value);

    /// <summary>The <c>customer.updated</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record CustomerUpdated(CustomerUpdatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "customer.updated";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="CustomerUpdated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(CustomerUpdatedEvent value) => new CustomerUpdated(value);

    /// <summary>The <c>customer_signal.escalated</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record CustomerSignalEscalated(CustomerSignalEscalatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "customer_signal.escalated";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="CustomerSignalEscalated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(CustomerSignalEscalatedEvent value) =>
        new CustomerSignalEscalated(value);

    /// <summary>The <c>customer_signal.raised</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record CustomerSignalRaised(CustomerSignalRaisedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "customer_signal.raised";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="CustomerSignalRaised"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(CustomerSignalRaisedEvent value) => new CustomerSignalRaised(value);

    /// <summary>The <c>customer_signal.resolved</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record CustomerSignalResolved(CustomerSignalResolvedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "customer_signal.resolved";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="CustomerSignalResolved"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(CustomerSignalResolvedEvent value) =>
        new CustomerSignalResolved(value);

    /// <summary>The <c>entitlement.limit_reached</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record EntitlementLimitReached(EntitlementLimitReachedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "entitlement.limit_reached";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="EntitlementLimitReached"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(EntitlementLimitReachedEvent value) =>
        new EntitlementLimitReached(value);

    /// <summary>The <c>entitlement.override_ended</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record EntitlementOverrideEnded(EntitlementOverrideEndedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "entitlement.override_ended";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="EntitlementOverrideEnded"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(EntitlementOverrideEndedEvent value) =>
        new EntitlementOverrideEnded(value);

    /// <summary>The <c>entitlement.override_ending_soon</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record EntitlementOverrideEndingSoon(EntitlementOverrideEndingSoonEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "entitlement.override_ending_soon";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="EntitlementOverrideEndingSoon"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(EntitlementOverrideEndingSoonEvent value) =>
        new EntitlementOverrideEndingSoon(value);

    /// <summary>The <c>entitlement.usage_threshold_reached</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record EntitlementUsageThresholdReached(EntitlementUsageThresholdReachedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "entitlement.usage_threshold_reached";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="EntitlementUsageThresholdReached"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(EntitlementUsageThresholdReachedEvent value) =>
        new EntitlementUsageThresholdReached(value);

    /// <summary>The <c>feature_request.created</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record FeatureRequestCreated(FeatureRequestCreatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "feature_request.created";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="FeatureRequestCreated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(FeatureRequestCreatedEvent value) => new FeatureRequestCreated(value);

    /// <summary>The <c>feature_request.resolved</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record FeatureRequestResolved(FeatureRequestResolvedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "feature_request.resolved";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="FeatureRequestResolved"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(FeatureRequestResolvedEvent value) =>
        new FeatureRequestResolved(value);

    /// <summary>The <c>invoice.accounting_pdf_generated</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record InvoiceAccountingPdfGenerated(InvoiceAccountingPdfGeneratedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "invoice.accounting_pdf_generated";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="InvoiceAccountingPdfGenerated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(InvoiceAccountingPdfGeneratedEvent value) =>
        new InvoiceAccountingPdfGenerated(value);

    /// <summary>The <c>invoice.closed</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record InvoiceClosed(InvoiceClosedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "invoice.closed";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="InvoiceClosed"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(InvoiceClosedEvent value) => new InvoiceClosed(value);

    /// <summary>The <c>invoice.consolidated</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record InvoiceConsolidated(InvoiceConsolidatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "invoice.consolidated";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="InvoiceConsolidated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(InvoiceConsolidatedEvent value) => new InvoiceConsolidated(value);

    /// <summary>The <c>invoice.created</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record InvoiceCreated(InvoiceCreatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "invoice.created";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="InvoiceCreated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(InvoiceCreatedEvent value) => new InvoiceCreated(value);

    /// <summary>The <c>invoice.deleted</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record InvoiceDeleted(InvoiceDeletedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "invoice.deleted";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="InvoiceDeleted"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(InvoiceDeletedEvent value) => new InvoiceDeleted(value);

    /// <summary>The <c>invoice.finalize_failed</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record InvoiceFinalizeFailed(InvoiceFinalizeFailedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "invoice.finalize_failed";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="InvoiceFinalizeFailed"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(InvoiceFinalizeFailedEvent value) => new InvoiceFinalizeFailed(value);

    /// <summary>The <c>invoice.finalized</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record InvoiceFinalized(InvoiceFinalizedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "invoice.finalized";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="InvoiceFinalized"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(InvoiceFinalizedEvent value) => new InvoiceFinalized(value);

    /// <summary>The <c>invoice.marked_uncollectible</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record InvoiceMarkedUncollectible(InvoiceMarkedUncollectibleEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "invoice.marked_uncollectible";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="InvoiceMarkedUncollectible"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(InvoiceMarkedUncollectibleEvent value) =>
        new InvoiceMarkedUncollectible(value);

    /// <summary>The <c>invoice.paid</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record InvoicePaid(InvoicePaidEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "invoice.paid";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="InvoicePaid"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(InvoicePaidEvent value) => new InvoicePaid(value);

    /// <summary>The <c>invoice.voided</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record InvoiceVoided(InvoiceVoidedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "invoice.voided";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="InvoiceVoided"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(InvoiceVoidedEvent value) => new InvoiceVoided(value);

    /// <summary>The <c>metric.archived</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record MetricArchived(MetricArchivedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "metric.archived";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="MetricArchived"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(MetricArchivedEvent value) => new MetricArchived(value);

    /// <summary>The <c>metric.created</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record MetricCreated(MetricCreatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "metric.created";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="MetricCreated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(MetricCreatedEvent value) => new MetricCreated(value);

    /// <summary>The <c>metric.updated</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record MetricUpdated(MetricUpdatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "metric.updated";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="MetricUpdated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(MetricUpdatedEvent value) => new MetricUpdated(value);

    /// <summary>The <c>offer.applied</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record OfferApplied(OfferAppliedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "offer.applied";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="OfferApplied"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(OfferAppliedEvent value) => new OfferApplied(value);

    /// <summary>The <c>offer.grant_ended</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record OfferGrantEnded(OfferGrantEndedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "offer.grant_ended";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="OfferGrantEnded"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(OfferGrantEndedEvent value) => new OfferGrantEnded(value);

    /// <summary>The <c>payment.failed</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record PaymentFailed(PaymentFailedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "payment.failed";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="PaymentFailed"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(PaymentFailedEvent value) => new PaymentFailed(value);

    /// <summary>The <c>payment.reinstated</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record PaymentReinstated(PaymentReinstatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "payment.reinstated";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="PaymentReinstated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(PaymentReinstatedEvent value) => new PaymentReinstated(value);

    /// <summary>The <c>payment.reversed</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record PaymentReversed(PaymentReversedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "payment.reversed";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="PaymentReversed"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(PaymentReversedEvent value) => new PaymentReversed(value);

    /// <summary>The <c>payment.succeeded</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record PaymentSucceeded(PaymentSucceededEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "payment.succeeded";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="PaymentSucceeded"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(PaymentSucceededEvent value) => new PaymentSucceeded(value);

    /// <summary>The <c>plan.archived</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record PlanArchived(PlanArchivedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "plan.archived";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="PlanArchived"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(PlanArchivedEvent value) => new PlanArchived(value);

    /// <summary>The <c>plan.created</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record PlanCreated(PlanCreatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "plan.created";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="PlanCreated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(PlanCreatedEvent value) => new PlanCreated(value);

    /// <summary>The <c>plan.published</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record PlanPublished(PlanPublishedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "plan.published";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="PlanPublished"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(PlanPublishedEvent value) => new PlanPublished(value);

    /// <summary>The <c>product.archived</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record ProductArchived(ProductArchivedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "product.archived";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="ProductArchived"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(ProductArchivedEvent value) => new ProductArchived(value);

    /// <summary>The <c>product.created</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record ProductCreated(ProductCreatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "product.created";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="ProductCreated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(ProductCreatedEvent value) => new ProductCreated(value);

    /// <summary>The <c>product.updated</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record ProductUpdated(ProductUpdatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "product.updated";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="ProductUpdated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(ProductUpdatedEvent value) => new ProductUpdated(value);

    /// <summary>The <c>quote.accepted</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record QuoteAccepted(QuoteAcceptedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "quote.accepted";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="QuoteAccepted"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(QuoteAcceptedEvent value) => new QuoteAccepted(value);

    /// <summary>The <c>quote.cancelled</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record QuoteCancelled(QuoteCancelledEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "quote.cancelled";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="QuoteCancelled"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(QuoteCancelledEvent value) => new QuoteCancelled(value);

    /// <summary>The <c>quote.conversion_failed</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record QuoteConversionFailed(QuoteConversionFailedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "quote.conversion_failed";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="QuoteConversionFailed"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(QuoteConversionFailedEvent value) => new QuoteConversionFailed(value);

    /// <summary>The <c>quote.converted</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record QuoteConverted(QuoteConvertedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "quote.converted";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="QuoteConverted"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(QuoteConvertedEvent value) => new QuoteConverted(value);

    /// <summary>The <c>quote.declined</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record QuoteDeclined(QuoteDeclinedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "quote.declined";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="QuoteDeclined"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(QuoteDeclinedEvent value) => new QuoteDeclined(value);

    /// <summary>The <c>quote.expired</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record QuoteExpired(QuoteExpiredEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "quote.expired";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="QuoteExpired"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(QuoteExpiredEvent value) => new QuoteExpired(value);

    /// <summary>The <c>quote.sent</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record QuoteSent(QuoteSentEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "quote.sent";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="QuoteSent"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(QuoteSentEvent value) => new QuoteSent(value);

    /// <summary>The <c>refund.failed</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record RefundFailed(RefundFailedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "refund.failed";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="RefundFailed"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(RefundFailedEvent value) => new RefundFailed(value);

    /// <summary>The <c>refund.issued</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record RefundIssued(RefundIssuedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "refund.issued";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="RefundIssued"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(RefundIssuedEvent value) => new RefundIssued(value);

    /// <summary>The <c>refund.settled</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record RefundSettled(RefundSettledEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "refund.settled";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="RefundSettled"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(RefundSettledEvent value) => new RefundSettled(value);

    /// <summary>The <c>retention.contact_requested</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record RetentionContactRequested(RetentionContactRequestedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "retention.contact_requested";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="RetentionContactRequested"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(RetentionContactRequestedEvent value) =>
        new RetentionContactRequested(value);

    /// <summary>The <c>retention.session_completed</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record RetentionSessionCompleted(RetentionSessionCompletedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "retention.session_completed";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="RetentionSessionCompleted"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(RetentionSessionCompletedEvent value) =>
        new RetentionSessionCompleted(value);

    /// <summary>The <c>spend_limit.cleared</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record SpendLimitCleared(SpendLimitClearedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "spend_limit.cleared";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="SpendLimitCleared"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(SpendLimitClearedEvent value) => new SpendLimitCleared(value);

    /// <summary>The <c>spend_limit.reached</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record SpendLimitReached(SpendLimitReachedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "spend_limit.reached";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="SpendLimitReached"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(SpendLimitReachedEvent value) => new SpendLimitReached(value);

    /// <summary>The <c>spend_limit.threshold_reached</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record SpendLimitThresholdReached(SpendLimitThresholdReachedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "spend_limit.threshold_reached";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="SpendLimitThresholdReached"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(SpendLimitThresholdReachedEvent value) =>
        new SpendLimitThresholdReached(value);

    /// <summary>The <c>subscription.cancelled</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record SubscriptionCancelled(SubscriptionCancelledEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "subscription.cancelled";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="SubscriptionCancelled"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(SubscriptionCancelledEvent value) => new SubscriptionCancelled(value);

    /// <summary>The <c>subscription.created</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record SubscriptionCreated(SubscriptionCreatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "subscription.created";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="SubscriptionCreated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(SubscriptionCreatedEvent value) => new SubscriptionCreated(value);

    /// <summary>The <c>subscription.ended</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record SubscriptionEnded(SubscriptionEndedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "subscription.ended";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="SubscriptionEnded"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(SubscriptionEndedEvent value) => new SubscriptionEnded(value);

    /// <summary>The <c>subscription.price_change.applied</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record SubscriptionPriceChangeApplied(SubscriptionPriceChangeAppliedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "subscription.price_change.applied";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="SubscriptionPriceChangeApplied"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(SubscriptionPriceChangeAppliedEvent value) =>
        new SubscriptionPriceChangeApplied(value);

    /// <summary>The <c>subscription.price_change.scheduled</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record SubscriptionPriceChangeScheduled(SubscriptionPriceChangeScheduledEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "subscription.price_change.scheduled";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="SubscriptionPriceChangeScheduled"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(SubscriptionPriceChangeScheduledEvent value) =>
        new SubscriptionPriceChangeScheduled(value);

    /// <summary>The <c>subscription.price_change.withdrawn</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record SubscriptionPriceChangeWithdrawn(SubscriptionPriceChangeWithdrawnEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "subscription.price_change.withdrawn";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="SubscriptionPriceChangeWithdrawn"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(SubscriptionPriceChangeWithdrawnEvent value) =>
        new SubscriptionPriceChangeWithdrawn(value);

    /// <summary>The <c>subscription.renewal_upcoming</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record SubscriptionRenewalUpcoming(SubscriptionRenewalUpcomingEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "subscription.renewal_upcoming";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="SubscriptionRenewalUpcoming"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(SubscriptionRenewalUpcomingEvent value) =>
        new SubscriptionRenewalUpcoming(value);

    /// <summary>The <c>subscription.trial_ended</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record SubscriptionTrialEnded(SubscriptionTrialEndedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "subscription.trial_ended";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="SubscriptionTrialEnded"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(SubscriptionTrialEndedEvent value) =>
        new SubscriptionTrialEnded(value);

    /// <summary>The <c>subscription.trial_ending_soon</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record SubscriptionTrialEndingSoon(SubscriptionTrialEndingSoonEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "subscription.trial_ending_soon";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="SubscriptionTrialEndingSoon"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(SubscriptionTrialEndingSoonEvent value) =>
        new SubscriptionTrialEndingSoon(value);

    /// <summary>The <c>subscription.updated</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record SubscriptionUpdated(SubscriptionUpdatedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "subscription.updated";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="SubscriptionUpdated"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(SubscriptionUpdatedEvent value) => new SubscriptionUpdated(value);

    /// <summary>The <c>wallet.auto_top_up_cap_reached</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record WalletAutoTopUpCapReached(WalletAutoTopUpCapReachedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "wallet.auto_top_up_cap_reached";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="WalletAutoTopUpCapReached"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(WalletAutoTopUpCapReachedEvent value) =>
        new WalletAutoTopUpCapReached(value);

    /// <summary>The <c>wallet.auto_top_up_consent_changed</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record WalletAutoTopUpConsentChanged(WalletAutoTopUpConsentChangedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "wallet.auto_top_up_consent_changed";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="WalletAutoTopUpConsentChanged"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(WalletAutoTopUpConsentChangedEvent value) =>
        new WalletAutoTopUpConsentChanged(value);

    /// <summary>The <c>wallet.auto_top_up_failed</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record WalletAutoTopUpFailed(WalletAutoTopUpFailedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "wallet.auto_top_up_failed";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="WalletAutoTopUpFailed"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(WalletAutoTopUpFailedEvent value) => new WalletAutoTopUpFailed(value);

    /// <summary>The <c>wallet.auto_top_up_suspended</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record WalletAutoTopUpSuspended(WalletAutoTopUpSuspendedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "wallet.auto_top_up_suspended";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="WalletAutoTopUpSuspended"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(WalletAutoTopUpSuspendedEvent value) =>
        new WalletAutoTopUpSuspended(value);

    /// <summary>The <c>wallet.balance_low</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record WalletBalanceLow(WalletBalanceLowEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "wallet.balance_low";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="WalletBalanceLow"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(WalletBalanceLowEvent value) => new WalletBalanceLow(value);

    /// <summary>The <c>wallet.credit_recovered</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record WalletCreditRecovered(WalletCreditRecoveredEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "wallet.credit_recovered";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="WalletCreditRecovered"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(WalletCreditRecoveredEvent value) => new WalletCreditRecovered(value);

    /// <summary>The <c>wallet.credit_unrecovered</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record WalletCreditUnrecovered(WalletCreditUnrecoveredEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "wallet.credit_unrecovered";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="WalletCreditUnrecovered"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(WalletCreditUnrecoveredEvent value) =>
        new WalletCreditUnrecovered(value);

    /// <summary>The <c>wallet.debited</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record WalletDebited(WalletDebitedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "wallet.debited";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="WalletDebited"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(WalletDebitedEvent value) => new WalletDebited(value);

    /// <summary>The <c>wallet.depleted</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record WalletDepleted(WalletDepletedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "wallet.depleted";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="WalletDepleted"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(WalletDepletedEvent value) => new WalletDepleted(value);

    /// <summary>The <c>wallet.funded</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record WalletFunded(WalletFundedEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "wallet.funded";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="WalletFunded"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(WalletFundedEvent value) => new WalletFunded(value);

    /// <summary>The <c>wallet.recovered</c> variant.</summary>
    /// <param name="Value">The fields of the variant.</param>
    public sealed record WalletRecovered(WalletRecoveredEvent Value) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => "wallet.recovered";
    }

    /// <summary>Wraps <paramref name="value"/> in <see cref="WalletRecovered"/>.</summary>
    /// <param name="value">The fields of the variant.</param>
    public static implicit operator WebhookEvent(WalletRecoveredEvent value) => new WalletRecovered(value);

    /// <summary>A variant unknown to this SDK version, kept as the raw JSON object.</summary>
    /// <param name="Tag">The <c>type</c> of the variant.</param>
    /// <param name="Raw">The whole JSON object.</param>
    public sealed record Unrecognized(string Tag, JsonElement Raw) : WebhookEvent
    {
        /// <inheritdoc/>
        public override string Type => Tag;

        /// <inheritdoc/>
        public bool Equals(Unrecognized? other) =>
            other is not null
            && base.Equals(other)
            && Tag == other.Tag
            && global::Meteroid.Equality.Equal(Raw, other.Raw);

        /// <inheritdoc/>
        public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), Tag);
    }
}

internal sealed class WebhookEventConverter : JsonConverter<WebhookEvent>
{
    public override WebhookEvent Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        return Json.Tag(root, "type") switch
        {
            "addon.archived" => new WebhookEvent.AddonArchived(Json.Deserialize<AddonArchivedEvent>(root, options)),
            "addon.created" => new WebhookEvent.AddonCreated(Json.Deserialize<AddonCreatedEvent>(root, options)),
            "addon.updated" => new WebhookEvent.AddonUpdated(Json.Deserialize<AddonUpdatedEvent>(root, options)),
            "alert.triggered" => new WebhookEvent.AlertTriggered(Json.Deserialize<AlertTriggeredEvent>(root, options)),
            "checkout_session.payment_kept_as_credit" => new WebhookEvent.CheckoutSessionPaymentKeptAsCredit(
                Json.Deserialize<CheckoutSessionPaymentKeptAsCreditEvent>(root, options)
            ),
            "coupon.archived" => new WebhookEvent.CouponArchived(Json.Deserialize<CouponArchivedEvent>(root, options)),
            "coupon.created" => new WebhookEvent.CouponCreated(Json.Deserialize<CouponCreatedEvent>(root, options)),
            "coupon.updated" => new WebhookEvent.CouponUpdated(Json.Deserialize<CouponUpdatedEvent>(root, options)),
            "credit_grant.expired" => new WebhookEvent.CreditGrantExpired(
                Json.Deserialize<CreditGrantExpiredEvent>(root, options)
            ),
            "credit_grant.updated" => new WebhookEvent.CreditGrantUpdated(
                Json.Deserialize<CreditGrantUpdatedEvent>(root, options)
            ),
            "credit_note.created" => new WebhookEvent.CreditNoteCreated(
                Json.Deserialize<CreditNoteCreatedEvent>(root, options)
            ),
            "credit_note.finalized" => new WebhookEvent.CreditNoteFinalized(
                Json.Deserialize<CreditNoteFinalizedEvent>(root, options)
            ),
            "credit_note.voided" => new WebhookEvent.CreditNoteVoided(
                Json.Deserialize<CreditNoteVoidedEvent>(root, options)
            ),
            "customer.created" => new WebhookEvent.CustomerCreated(
                Json.Deserialize<CustomerCreatedEvent>(root, options)
            ),
            "customer.updated" => new WebhookEvent.CustomerUpdated(
                Json.Deserialize<CustomerUpdatedEvent>(root, options)
            ),
            "customer_signal.escalated" => new WebhookEvent.CustomerSignalEscalated(
                Json.Deserialize<CustomerSignalEscalatedEvent>(root, options)
            ),
            "customer_signal.raised" => new WebhookEvent.CustomerSignalRaised(
                Json.Deserialize<CustomerSignalRaisedEvent>(root, options)
            ),
            "customer_signal.resolved" => new WebhookEvent.CustomerSignalResolved(
                Json.Deserialize<CustomerSignalResolvedEvent>(root, options)
            ),
            "entitlement.limit_reached" => new WebhookEvent.EntitlementLimitReached(
                Json.Deserialize<EntitlementLimitReachedEvent>(root, options)
            ),
            "entitlement.override_ended" => new WebhookEvent.EntitlementOverrideEnded(
                Json.Deserialize<EntitlementOverrideEndedEvent>(root, options)
            ),
            "entitlement.override_ending_soon" => new WebhookEvent.EntitlementOverrideEndingSoon(
                Json.Deserialize<EntitlementOverrideEndingSoonEvent>(root, options)
            ),
            "entitlement.usage_threshold_reached" => new WebhookEvent.EntitlementUsageThresholdReached(
                Json.Deserialize<EntitlementUsageThresholdReachedEvent>(root, options)
            ),
            "feature_request.created" => new WebhookEvent.FeatureRequestCreated(
                Json.Deserialize<FeatureRequestCreatedEvent>(root, options)
            ),
            "feature_request.resolved" => new WebhookEvent.FeatureRequestResolved(
                Json.Deserialize<FeatureRequestResolvedEvent>(root, options)
            ),
            "invoice.accounting_pdf_generated" => new WebhookEvent.InvoiceAccountingPdfGenerated(
                Json.Deserialize<InvoiceAccountingPdfGeneratedEvent>(root, options)
            ),
            "invoice.closed" => new WebhookEvent.InvoiceClosed(Json.Deserialize<InvoiceClosedEvent>(root, options)),
            "invoice.consolidated" => new WebhookEvent.InvoiceConsolidated(
                Json.Deserialize<InvoiceConsolidatedEvent>(root, options)
            ),
            "invoice.created" => new WebhookEvent.InvoiceCreated(Json.Deserialize<InvoiceCreatedEvent>(root, options)),
            "invoice.deleted" => new WebhookEvent.InvoiceDeleted(Json.Deserialize<InvoiceDeletedEvent>(root, options)),
            "invoice.finalize_failed" => new WebhookEvent.InvoiceFinalizeFailed(
                Json.Deserialize<InvoiceFinalizeFailedEvent>(root, options)
            ),
            "invoice.finalized" => new WebhookEvent.InvoiceFinalized(
                Json.Deserialize<InvoiceFinalizedEvent>(root, options)
            ),
            "invoice.marked_uncollectible" => new WebhookEvent.InvoiceMarkedUncollectible(
                Json.Deserialize<InvoiceMarkedUncollectibleEvent>(root, options)
            ),
            "invoice.paid" => new WebhookEvent.InvoicePaid(Json.Deserialize<InvoicePaidEvent>(root, options)),
            "invoice.voided" => new WebhookEvent.InvoiceVoided(Json.Deserialize<InvoiceVoidedEvent>(root, options)),
            "metric.archived" => new WebhookEvent.MetricArchived(Json.Deserialize<MetricArchivedEvent>(root, options)),
            "metric.created" => new WebhookEvent.MetricCreated(Json.Deserialize<MetricCreatedEvent>(root, options)),
            "metric.updated" => new WebhookEvent.MetricUpdated(Json.Deserialize<MetricUpdatedEvent>(root, options)),
            "offer.applied" => new WebhookEvent.OfferApplied(Json.Deserialize<OfferAppliedEvent>(root, options)),
            "offer.grant_ended" => new WebhookEvent.OfferGrantEnded(
                Json.Deserialize<OfferGrantEndedEvent>(root, options)
            ),
            "payment.failed" => new WebhookEvent.PaymentFailed(Json.Deserialize<PaymentFailedEvent>(root, options)),
            "payment.reinstated" => new WebhookEvent.PaymentReinstated(
                Json.Deserialize<PaymentReinstatedEvent>(root, options)
            ),
            "payment.reversed" => new WebhookEvent.PaymentReversed(
                Json.Deserialize<PaymentReversedEvent>(root, options)
            ),
            "payment.succeeded" => new WebhookEvent.PaymentSucceeded(
                Json.Deserialize<PaymentSucceededEvent>(root, options)
            ),
            "plan.archived" => new WebhookEvent.PlanArchived(Json.Deserialize<PlanArchivedEvent>(root, options)),
            "plan.created" => new WebhookEvent.PlanCreated(Json.Deserialize<PlanCreatedEvent>(root, options)),
            "plan.published" => new WebhookEvent.PlanPublished(Json.Deserialize<PlanPublishedEvent>(root, options)),
            "product.archived" => new WebhookEvent.ProductArchived(
                Json.Deserialize<ProductArchivedEvent>(root, options)
            ),
            "product.created" => new WebhookEvent.ProductCreated(Json.Deserialize<ProductCreatedEvent>(root, options)),
            "product.updated" => new WebhookEvent.ProductUpdated(Json.Deserialize<ProductUpdatedEvent>(root, options)),
            "quote.accepted" => new WebhookEvent.QuoteAccepted(Json.Deserialize<QuoteAcceptedEvent>(root, options)),
            "quote.cancelled" => new WebhookEvent.QuoteCancelled(Json.Deserialize<QuoteCancelledEvent>(root, options)),
            "quote.conversion_failed" => new WebhookEvent.QuoteConversionFailed(
                Json.Deserialize<QuoteConversionFailedEvent>(root, options)
            ),
            "quote.converted" => new WebhookEvent.QuoteConverted(Json.Deserialize<QuoteConvertedEvent>(root, options)),
            "quote.declined" => new WebhookEvent.QuoteDeclined(Json.Deserialize<QuoteDeclinedEvent>(root, options)),
            "quote.expired" => new WebhookEvent.QuoteExpired(Json.Deserialize<QuoteExpiredEvent>(root, options)),
            "quote.sent" => new WebhookEvent.QuoteSent(Json.Deserialize<QuoteSentEvent>(root, options)),
            "refund.failed" => new WebhookEvent.RefundFailed(Json.Deserialize<RefundFailedEvent>(root, options)),
            "refund.issued" => new WebhookEvent.RefundIssued(Json.Deserialize<RefundIssuedEvent>(root, options)),
            "refund.settled" => new WebhookEvent.RefundSettled(Json.Deserialize<RefundSettledEvent>(root, options)),
            "retention.contact_requested" => new WebhookEvent.RetentionContactRequested(
                Json.Deserialize<RetentionContactRequestedEvent>(root, options)
            ),
            "retention.session_completed" => new WebhookEvent.RetentionSessionCompleted(
                Json.Deserialize<RetentionSessionCompletedEvent>(root, options)
            ),
            "spend_limit.cleared" => new WebhookEvent.SpendLimitCleared(
                Json.Deserialize<SpendLimitClearedEvent>(root, options)
            ),
            "spend_limit.reached" => new WebhookEvent.SpendLimitReached(
                Json.Deserialize<SpendLimitReachedEvent>(root, options)
            ),
            "spend_limit.threshold_reached" => new WebhookEvent.SpendLimitThresholdReached(
                Json.Deserialize<SpendLimitThresholdReachedEvent>(root, options)
            ),
            "subscription.cancelled" => new WebhookEvent.SubscriptionCancelled(
                Json.Deserialize<SubscriptionCancelledEvent>(root, options)
            ),
            "subscription.created" => new WebhookEvent.SubscriptionCreated(
                Json.Deserialize<SubscriptionCreatedEvent>(root, options)
            ),
            "subscription.ended" => new WebhookEvent.SubscriptionEnded(
                Json.Deserialize<SubscriptionEndedEvent>(root, options)
            ),
            "subscription.price_change.applied" => new WebhookEvent.SubscriptionPriceChangeApplied(
                Json.Deserialize<SubscriptionPriceChangeAppliedEvent>(root, options)
            ),
            "subscription.price_change.scheduled" => new WebhookEvent.SubscriptionPriceChangeScheduled(
                Json.Deserialize<SubscriptionPriceChangeScheduledEvent>(root, options)
            ),
            "subscription.price_change.withdrawn" => new WebhookEvent.SubscriptionPriceChangeWithdrawn(
                Json.Deserialize<SubscriptionPriceChangeWithdrawnEvent>(root, options)
            ),
            "subscription.renewal_upcoming" => new WebhookEvent.SubscriptionRenewalUpcoming(
                Json.Deserialize<SubscriptionRenewalUpcomingEvent>(root, options)
            ),
            "subscription.trial_ended" => new WebhookEvent.SubscriptionTrialEnded(
                Json.Deserialize<SubscriptionTrialEndedEvent>(root, options)
            ),
            "subscription.trial_ending_soon" => new WebhookEvent.SubscriptionTrialEndingSoon(
                Json.Deserialize<SubscriptionTrialEndingSoonEvent>(root, options)
            ),
            "subscription.updated" => new WebhookEvent.SubscriptionUpdated(
                Json.Deserialize<SubscriptionUpdatedEvent>(root, options)
            ),
            "wallet.auto_top_up_cap_reached" => new WebhookEvent.WalletAutoTopUpCapReached(
                Json.Deserialize<WalletAutoTopUpCapReachedEvent>(root, options)
            ),
            "wallet.auto_top_up_consent_changed" => new WebhookEvent.WalletAutoTopUpConsentChanged(
                Json.Deserialize<WalletAutoTopUpConsentChangedEvent>(root, options)
            ),
            "wallet.auto_top_up_failed" => new WebhookEvent.WalletAutoTopUpFailed(
                Json.Deserialize<WalletAutoTopUpFailedEvent>(root, options)
            ),
            "wallet.auto_top_up_suspended" => new WebhookEvent.WalletAutoTopUpSuspended(
                Json.Deserialize<WalletAutoTopUpSuspendedEvent>(root, options)
            ),
            "wallet.balance_low" => new WebhookEvent.WalletBalanceLow(
                Json.Deserialize<WalletBalanceLowEvent>(root, options)
            ),
            "wallet.credit_recovered" => new WebhookEvent.WalletCreditRecovered(
                Json.Deserialize<WalletCreditRecoveredEvent>(root, options)
            ),
            "wallet.credit_unrecovered" => new WebhookEvent.WalletCreditUnrecovered(
                Json.Deserialize<WalletCreditUnrecoveredEvent>(root, options)
            ),
            "wallet.debited" => new WebhookEvent.WalletDebited(Json.Deserialize<WalletDebitedEvent>(root, options)),
            "wallet.depleted" => new WebhookEvent.WalletDepleted(Json.Deserialize<WalletDepletedEvent>(root, options)),
            "wallet.funded" => new WebhookEvent.WalletFunded(Json.Deserialize<WalletFundedEvent>(root, options)),
            "wallet.recovered" => new WebhookEvent.WalletRecovered(
                Json.Deserialize<WalletRecoveredEvent>(root, options)
            ),
            var tag => new WebhookEvent.Unrecognized(tag ?? string.Empty, root.Clone()),
        };
    }

    public override void Write(Utf8JsonWriter writer, WebhookEvent value, JsonSerializerOptions options)
    {
        if (value is WebhookEvent.Unrecognized unrecognized)
        {
            unrecognized.Raw.WriteTo(writer);
            return;
        }
        var fields = new List<KeyValuePair<string, JsonNode?>>();
        switch (value)
        {
            case WebhookEvent.AddonArchived variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.AddonCreated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.AddonUpdated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.AlertTriggered variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.CheckoutSessionPaymentKeptAsCredit variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.CouponArchived variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.CouponCreated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.CouponUpdated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.CreditGrantExpired variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.CreditGrantUpdated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.CreditNoteCreated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.CreditNoteFinalized variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.CreditNoteVoided variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.CustomerCreated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.CustomerUpdated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.CustomerSignalEscalated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.CustomerSignalRaised variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.CustomerSignalResolved variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.EntitlementLimitReached variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.EntitlementOverrideEnded variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.EntitlementOverrideEndingSoon variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.EntitlementUsageThresholdReached variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.FeatureRequestCreated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.FeatureRequestResolved variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.InvoiceAccountingPdfGenerated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.InvoiceClosed variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.InvoiceConsolidated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.InvoiceCreated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.InvoiceDeleted variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.InvoiceFinalizeFailed variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.InvoiceFinalized variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.InvoiceMarkedUncollectible variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.InvoicePaid variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.InvoiceVoided variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.MetricArchived variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.MetricCreated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.MetricUpdated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.OfferApplied variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.OfferGrantEnded variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.PaymentFailed variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.PaymentReinstated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.PaymentReversed variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.PaymentSucceeded variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.PlanArchived variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.PlanCreated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.PlanPublished variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.ProductArchived variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.ProductCreated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.ProductUpdated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.QuoteAccepted variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.QuoteCancelled variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.QuoteConversionFailed variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.QuoteConverted variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.QuoteDeclined variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.QuoteExpired variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.QuoteSent variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.RefundFailed variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.RefundIssued variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.RefundSettled variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.RetentionContactRequested variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.RetentionSessionCompleted variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.SpendLimitCleared variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.SpendLimitReached variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.SpendLimitThresholdReached variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.SubscriptionCancelled variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.SubscriptionCreated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.SubscriptionEnded variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.SubscriptionPriceChangeApplied variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.SubscriptionPriceChangeScheduled variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.SubscriptionPriceChangeWithdrawn variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.SubscriptionRenewalUpcoming variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.SubscriptionTrialEnded variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.SubscriptionTrialEndingSoon variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.SubscriptionUpdated variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.WalletAutoTopUpCapReached variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.WalletAutoTopUpConsentChanged variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.WalletAutoTopUpFailed variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.WalletAutoTopUpSuspended variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.WalletBalanceLow variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.WalletCreditRecovered variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.WalletCreditUnrecovered variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.WalletDebited variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.WalletDepleted variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.WalletFunded variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
            case WebhookEvent.WalletRecovered variant:
                fields.AddRange(Json.ToObject(variant.Value, options));
                break;
        }
        Json.WriteTagged(writer, "type", value.Type, fields, options);
    }
}
