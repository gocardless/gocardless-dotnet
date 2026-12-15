using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using GoCardless.Internals;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GoCardless.Resources
{
    /// <summary>
    /// Represents a refund resource.
    ///
    /// Refund objects represent (partial) refunds of a <a
    /// href="https://docs.gocardless.com/docs/api-reference/payment">payment</a>
    /// back to the <a
    /// href="https://docs.gocardless.com/docs/api-reference/customer">customer</a>.
    ///
    /// GoCardless will notify you via a <a
    /// href="https://docs.gocardless.com/docs/api-reference/webhooks">webhook</a>
    /// whenever a refund is created, and will update the <c>amount_refunded</c>
    /// property of the payment.
    /// </summary>
    public class Refund
    {
        /// <summary>
        /// Amount in minor unit (e.g. pence in GBP, cents in EUR).
        /// </summary>
        [JsonProperty("amount")]
        public int? Amount { get; set; }

        /// <summary>
        /// Fixed <a
        /// href="https://docs.gocardless.com/docs/api-reference/data-conventions#dates-and-times">timestamp</a>,
        /// recording when this resource was created.
        /// </summary>
        [JsonProperty("created_at")]
        public DateTimeOffset? CreatedAt { get; set; }

        /// <summary>
        /// <a href="https://en.wikipedia.org/wiki/ISO_4217#Active_codes">ISO
        /// 4217</a> currency code. This is set to the currency of the refund's
        /// <a
        /// href="https://docs.gocardless.com/docs/api-reference/payment">payment</a>.
        /// </summary>
        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("fx")]
        public RefundFx Fx { get; set; }

        /// <summary>
        /// Unique identifier, beginning with "RF".
        /// </summary>
        [JsonProperty("id")]
        public string Id { get; set; }

        /// <summary>
        /// Resources linked to this Refund.
        /// </summary>
        [JsonProperty("links")]
        public RefundLinks Links { get; set; }

        /// <summary>
        /// Key-value store of custom data. Up to 3 keys are permitted, with key
        /// names up to 50 characters and values up to 500 characters.
        /// </summary>
        [JsonProperty("metadata")]
        public IDictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// An optional reference that will appear on your customer's bank
        /// statement. The character limit for this reference is dependent on
        /// the scheme.<br></br> ACH <ul>
        /// <li>10 characters</li>
        /// </ul><br></br> Autogiro <ul>
        /// <li>11 characters</li>
        /// </ul><br></br> Bacs <ul>
        /// <li>10 characters</li>
        /// </ul><br></br> BECS <ul>
        /// <li>30 characters</li>
        /// </ul><br></br> BECS NZ <ul>
        /// <li>12 characters</li>
        /// </ul><br></br> Betalingsservice <ul>
        /// <li>30 characters</li>
        /// </ul><br></br> Faster Payments <ul>
        /// <li>18 characters</li>
        /// </ul><br></br> PAD <ul>
        /// <li>scheme doesn't offer references</li>
        /// </ul><br></br> PayTo <ul>
        /// <li>18 characters</li>
        /// </ul><br></br> SEPA <ul>
        /// <li>140 characters</li>
        /// </ul><br></br> Note that this reference must be unique (for each
        /// merchant) for the BECS scheme as it is a scheme
        /// requirement.<br></br> Whether a custom reference can be specified
        /// also depends on the scheme:<br></br> ACH, Autogiro, BECS, BECS NZ,
        /// Betalingsservice, PAD, SEPA Core <ul>
        /// <li>supported</li>
        /// </ul><br></br> Bacs <ul>
        /// <li>supported, but only with your own Service User Number (SUN)</li>
        /// </ul><br></br> Faster Payments <ul>
        /// <li>supported for one-off Instant Bank Pay payments and VRP
        /// payments, but only for payments with direct settlement. This
        /// requires an invoiced package and the out-of-flow of funds upgrade.
        /// For VRP payments, custom references are only available with select
        /// banks</li>
        /// </ul><br></br> PayTo <ul>
        /// <li>supported, with no direct settlement restriction</li>
        /// </ul><br></br> SEPA Credit Transfer and SEPA Instant Credit Transfer
        /// (Open Banking) - not supported <p
        /// class="restricted-notice">Restricted: You can only specify a payment
        /// reference for Bacs payments (that is, when collecting from the UK)
        /// if you're on the <a href="https://gocardless.com/pricing">GoCardless
        /// Plus, Pro or Enterprise packages</a> and are using your own SUN.</p>
        /// <p class="restricted-notice">Restricted: You can only specify a
        /// payment reference for Faster Payments if the payment uses direct
        /// settlement, you're on an invoiced package and you have the
        /// out-of-flow of funds upgrade. For VRP payments, custom references
        /// are only available with select banks. Otherwise the reference is
        /// generated by GoCardless.</p>
        /// </summary>
        [JsonProperty("reference")]
        public string Reference { get; set; }

        /// <summary>
        /// One of:
        ///
        /// <ul>
        /// <li><c>created</c>: the refund has been created</li>
        /// <li><c>pending_submission</c>: the refund has been created, but not
        /// yet submitted to the banks</li>
        /// <li><c>submitted</c>: the refund has been submitted to the
        /// banks</li>
        /// <li><c>paid</c>:  the refund has been included in a <a
        /// href="https://docs.gocardless.com/docs/api-reference/payout">payout</a></li>
        /// <li><c>cancelled</c>: the refund has been cancelled</li>
        /// <li><c>bounced</c>: the refund has failed to be paid</li>
        /// <li><c>funds_returned</c>: the refund has had its funds
        /// returned</li>
        /// </ul>
        /// </summary>
        [JsonProperty("status")]
        public RefundStatus? Status { get; set; }
    }

    /// <summary>
    /// Represents a refund fx resource.
    /// </summary>
    public class RefundFx
    {
        /// <summary>
        /// Estimated rate that will be used in the foreign exchange of the
        /// <c>amount</c> into the <c>fx_currency</c>.
        /// This will vary based on the prevailing market rate until the moment
        /// that it is paid out.
        /// Present only before a resource is paid out. Has up to 10 decimal
        /// places.
        /// </summary>
        [JsonProperty("estimated_exchange_rate")]
        public string EstimatedExchangeRate { get; set; }

        /// <summary>
        /// Rate used in the foreign exchange of the <c>amount</c> into the
        /// <c>fx_currency</c>.
        /// Present only after a resource is paid out. Has up to 10 decimal
        /// places.
        /// </summary>
        [JsonProperty("exchange_rate")]
        public string ExchangeRate { get; set; }

        /// <summary>
        /// Amount that was paid out in the <c>fx_currency</c> after foreign
        /// exchange.
        /// Present only after the resource has been paid out.
        /// </summary>
        [JsonProperty("fx_amount")]
        public int? FxAmount { get; set; }

        /// <summary>
        /// <a href="https://en.wikipedia.org/wiki/ISO_4217#Active_codes">ISO
        /// 4217</a> code for the currency in which amounts will be paid out
        /// (after foreign exchange). Currently "AUD", "CAD", "DKK", "EUR",
        /// "GBP", "NZD", "SEK" and "USD" are supported. Present only if payouts
        /// will be (or were) made via foreign exchange.
        /// </summary>
        [JsonProperty("fx_currency")]
        public RefundFxFxCurrency? FxCurrency { get; set; }
    }

    /// <summary>
    /// <a href="https://en.wikipedia.org/wiki/ISO_4217#Active_codes">ISO 4217</a> code for the
    /// currency in which amounts will be paid out (after foreign exchange). Currently "AUD", "CAD",
    /// "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported. Present only if payouts will be
    /// (or were) made via foreign exchange.
    /// </summary>
    [JsonConverter(typeof(GcStringEnumConverter), (int)Unknown)]
    public enum RefundFxFxCurrency
    {
        /// <summary>Unknown status</summary>
        [EnumMember(Value = "unknown")]
        Unknown = 0,

        /// <summary>`fx_currency` with a value of "AUD"</summary>
        [EnumMember(Value = "AUD")]
        AUD,

        /// <summary>`fx_currency` with a value of "CAD"</summary>
        [EnumMember(Value = "CAD")]
        CAD,

        /// <summary>`fx_currency` with a value of "DKK"</summary>
        [EnumMember(Value = "DKK")]
        DKK,

        /// <summary>`fx_currency` with a value of "EUR"</summary>
        [EnumMember(Value = "EUR")]
        EUR,

        /// <summary>`fx_currency` with a value of "GBP"</summary>
        [EnumMember(Value = "GBP")]
        GBP,

        /// <summary>`fx_currency` with a value of "NZD"</summary>
        [EnumMember(Value = "NZD")]
        NZD,

        /// <summary>`fx_currency` with a value of "SEK"</summary>
        [EnumMember(Value = "SEK")]
        SEK,

        /// <summary>`fx_currency` with a value of "USD"</summary>
        [EnumMember(Value = "USD")]
        USD,
    }

    /// <summary>
    /// Resources linked to this Refund
    /// </summary>
    public class RefundLinks
    {
        /// <summary>
        /// ID of the <a
        /// href="https://docs.gocardless.com/docs/api-reference/mandate">mandate</a>
        /// against which the refund is being made.
        /// </summary>
        [JsonProperty("mandate")]
        public string Mandate { get; set; }

        /// <summary>
        /// ID of the <a
        /// href="https://docs.gocardless.com/docs/api-reference/payment">payment</a>
        /// against which the refund is being made.
        /// </summary>
        [JsonProperty("payment")]
        public string Payment { get; set; }
    }

    /// <summary>
    /// One of:
    ///
    /// <ul>
    /// <li><c>created</c>: the refund has been created</li>
    /// <li><c>pending_submission</c>: the refund has been created, but not yet submitted to the
    /// banks</li>
    /// <li><c>submitted</c>: the refund has been submitted to the banks</li>
    /// <li><c>paid</c>:  the refund has been included in a <a
    /// href="https://docs.gocardless.com/docs/api-reference/payout">payout</a></li>
    /// <li><c>cancelled</c>: the refund has been cancelled</li>
    /// <li><c>bounced</c>: the refund has failed to be paid</li>
    /// <li><c>funds_returned</c>: the refund has had its funds returned</li>
    /// </ul>
    /// </summary>
    [JsonConverter(typeof(GcStringEnumConverter), (int)Unknown)]
    public enum RefundStatus
    {
        /// <summary>Unknown status</summary>
        [EnumMember(Value = "unknown")]
        Unknown = 0,

        /// <summary>`status` with a value of "created"</summary>
        [EnumMember(Value = "created")]
        Created,

        /// <summary>`status` with a value of "pending_submission"</summary>
        [EnumMember(Value = "pending_submission")]
        PendingSubmission,

        /// <summary>`status` with a value of "submitted"</summary>
        [EnumMember(Value = "submitted")]
        Submitted,

        /// <summary>`status` with a value of "paid"</summary>
        [EnumMember(Value = "paid")]
        Paid,

        /// <summary>`status` with a value of "cancelled"</summary>
        [EnumMember(Value = "cancelled")]
        Cancelled,

        /// <summary>`status` with a value of "bounced"</summary>
        [EnumMember(Value = "bounced")]
        Bounced,

        /// <summary>`status` with a value of "funds_returned"</summary>
        [EnumMember(Value = "funds_returned")]
        FundsReturned,
    }
}
