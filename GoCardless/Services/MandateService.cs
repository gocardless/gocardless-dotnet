using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using GoCardless.Internals;
using GoCardless.Resources;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GoCardless.Services
{
    /// <summary>
    /// Service class for working with mandate resources.
    ///
    /// Mandates represent the Direct Debit mandate with a <a
    /// href="https://docs.gocardless.com/docs/api-reference/customer">customer</a>.
    ///
    /// GoCardless will notify you via a <a
    /// href="https://docs.gocardless.com/docs/api-reference/webhooks">webhook</a>
    /// whenever the status of a mandate changes.
    /// </summary>
    public class MandateService
    {
        private readonly GoCardlessClient _goCardlessClient;

        /// <summary>
        /// Constructor. Users of this library should not call this.
        /// An instance of this class can be accessed through an initialised
        /// GoCardlessClient.
        /// </summary>
        public MandateService(GoCardlessClient goCardlessClient)
        {
            _goCardlessClient = goCardlessClient;
        }

        /// <summary>
        /// Creates a new mandate object.
        /// </summary>
        /// <param name="request">An optional `MandateCreateRequest` representing the body for this create request.</param>
        /// <param name="customiseRequestMessage">An optional `RequestSettings` allowing you to configure the request</param>
        /// <returns>A single mandate resource</returns>
        public Task<MandateResponse> CreateAsync(
            MandateCreateRequest request = null,
            RequestSettings customiseRequestMessage = null
        )
        {
            request = request ?? new MandateCreateRequest();

            var urlParams = new List<KeyValuePair<string, object>> { };

            return _goCardlessClient.ExecuteAsync<MandateResponse>(
                "POST",
                "/mandates",
                urlParams,
                request,
                id => GetAsync(id, null, customiseRequestMessage),
                "mandates",
                customiseRequestMessage
            );
        }

        /// <summary>
        /// Returns a <a
        /// href="https://docs.gocardless.com/docs/api-reference/data-conventions#cursor-pagination">cursor-paginated</a>
        /// list of your mandates.
        /// </summary>
        /// <param name="request">An optional `MandateListRequest` representing the query parameters for this list request.</param>
        /// <param name="customiseRequestMessage">An optional `RequestSettings` allowing you to configure the request</param>
        /// <returns>A set of mandate resources</returns>
        public Task<MandateListResponse> ListAsync(
            MandateListRequest request = null,
            RequestSettings customiseRequestMessage = null
        )
        {
            request = request ?? new MandateListRequest();

            var urlParams = new List<KeyValuePair<string, object>> { };

            return _goCardlessClient.ExecuteAsync<MandateListResponse>(
                "GET",
                "/mandates",
                urlParams,
                request,
                null,
                null,
                customiseRequestMessage
            );
        }

        /// <summary>
        /// Get a lazily enumerated list of mandates.
        /// This acts like the #list method, but paginates for you automatically.
        /// </summary>
        /// <param name="request">An optional `MandateListRequest` representing the query parameters for this list request.</param>
        /// <param name="customiseRequestMessage">An optional `RequestSettings` allowing you to configure the request</param>
        public IEnumerable<Mandate> All(
            MandateListRequest request = null,
            RequestSettings customiseRequestMessage = null
        )
        {
            request = request ?? new MandateListRequest();

            string cursor = null;
            do
            {
                request.After = cursor;

                var result = Task.Run(() => ListAsync(request, customiseRequestMessage)).Result;
                foreach (var item in result.Mandates)
                {
                    yield return item;
                }
                cursor = result.Meta?.Cursors?.After;
            } while (cursor != null);
        }

        /// <summary>
        /// Get a lazily enumerated list of mandates.
        /// This acts like the #list method, but paginates for you automatically.
        /// </summary>
        /// <param name="request">An optional `MandateListRequest` representing the query parameters for this list request.</param>
        /// <param name="customiseRequestMessage">An optional `RequestSettings` allowing you to configure the request</param>
        public IEnumerable<Task<IReadOnlyList<Mandate>>> AllAsync(
            MandateListRequest request = null,
            RequestSettings customiseRequestMessage = null
        )
        {
            request = request ?? new MandateListRequest();

            return new TaskEnumerable<IReadOnlyList<Mandate>, string>(async after =>
            {
                request.After = after;
                var list = await this.ListAsync(request, customiseRequestMessage);
                return Tuple.Create(list.Mandates, list.Meta?.Cursors?.After);
            });
        }

        /// <summary>
        /// Retrieves the details of an existing mandate.
        /// </summary>
        /// <param name="identity">
        /// Unique identifier, beginning with "MD". Note that this prefix may not apply to mandates
        /// created before 2016.
        /// </param>
        /// <param name="request">An optional `MandateGetRequest` representing the query parameters for this get request.</param>
        /// <param name="customiseRequestMessage">An optional `RequestSettings` allowing you to configure the request</param>
        /// <returns>A single mandate resource</returns>
        public Task<MandateResponse> GetAsync(
            string identity,
            MandateGetRequest request = null,
            RequestSettings customiseRequestMessage = null
        )
        {
            request = request ?? new MandateGetRequest();
            if (string.IsNullOrWhiteSpace(identity))
                throw new ArgumentException(nameof(identity));

            var urlParams = new List<KeyValuePair<string, object>>
            {
                new KeyValuePair<string, object>("identity", identity),
            };

            return _goCardlessClient.ExecuteAsync<MandateResponse>(
                "GET",
                "/mandates/:identity",
                urlParams,
                request,
                null,
                null,
                customiseRequestMessage
            );
        }

        /// <summary>
        /// Updates a mandate object. This accepts only the metadata parameter.
        /// </summary>
        /// <param name="identity">
        /// Unique identifier, beginning with "MD". Note that this prefix may not apply to mandates
        /// created before 2016.
        /// </param>
        /// <param name="request">An optional `MandateUpdateRequest` representing the body for this update request.</param>
        /// <param name="customiseRequestMessage">An optional `RequestSettings` allowing you to configure the request</param>
        /// <returns>A single mandate resource</returns>
        public Task<MandateResponse> UpdateAsync(
            string identity,
            MandateUpdateRequest request = null,
            RequestSettings customiseRequestMessage = null
        )
        {
            request = request ?? new MandateUpdateRequest();
            if (string.IsNullOrWhiteSpace(identity))
                throw new ArgumentException(nameof(identity));

            var urlParams = new List<KeyValuePair<string, object>>
            {
                new KeyValuePair<string, object>("identity", identity),
            };

            return _goCardlessClient.ExecuteAsync<MandateResponse>(
                "PUT",
                "/mandates/:identity",
                urlParams,
                request,
                null,
                "mandates",
                customiseRequestMessage
            );
        }

        /// <summary>
        /// Immediately cancels a mandate and all associated cancellable
        /// payments. Any metadata supplied to this endpoint will be stored on
        /// the mandate cancellation event it causes.
        ///
        /// This will fail with a <c>cancellation_failed</c> error if the
        /// mandate is already cancelled.
        /// </summary>
        /// <param name="identity">
        /// Unique identifier, beginning with "MD". Note that this prefix may not apply to mandates
        /// created before 2016.
        /// </param>
        /// <param name="request">An optional `MandateCancelRequest` representing the body for this cancel request.</param>
        /// <param name="customiseRequestMessage">An optional `RequestSettings` allowing you to configure the request</param>
        /// <returns>A single mandate resource</returns>
        public Task<MandateResponse> CancelAsync(
            string identity,
            MandateCancelRequest request = null,
            RequestSettings customiseRequestMessage = null
        )
        {
            request = request ?? new MandateCancelRequest();
            if (string.IsNullOrWhiteSpace(identity))
                throw new ArgumentException(nameof(identity));

            var urlParams = new List<KeyValuePair<string, object>>
            {
                new KeyValuePair<string, object>("identity", identity),
            };

            return _goCardlessClient.ExecuteAsync<MandateResponse>(
                "POST",
                "/mandates/:identity/actions/cancel",
                urlParams,
                request,
                null,
                "data",
                customiseRequestMessage
            );
        }

        /// <summary>
        /// <a name="mandate_not_inactive"></a>Reinstates a cancelled or expired
        /// mandate to the banks. You will receive a
        /// <c>resubmission_requested</c> webhook, but after that reinstating
        /// the mandate follows the same process as its initial creation, so you
        /// will receive a <c>submitted</c> webhook, followed by a
        /// <c>reinstated</c> or <c>failed</c> webhook up to two working days
        /// later. Any metadata supplied to this endpoint will be stored on the
        /// <c>resubmission_requested</c> event it causes.
        ///
        /// This will fail with a <c>mandate_not_inactive</c> error if the
        /// mandate is already being submitted, or is active.
        ///
        /// Mandates can be resubmitted up to 10 times.
        /// </summary>
        /// <param name="identity">
        /// Unique identifier, beginning with "MD". Note that this prefix may not apply to mandates
        /// created before 2016.
        /// </param>
        /// <param name="request">An optional `MandateReinstateRequest` representing the body for this reinstate request.</param>
        /// <param name="customiseRequestMessage">An optional `RequestSettings` allowing you to configure the request</param>
        /// <returns>A single mandate resource</returns>
        public Task<MandateResponse> ReinstateAsync(
            string identity,
            MandateReinstateRequest request = null,
            RequestSettings customiseRequestMessage = null
        )
        {
            request = request ?? new MandateReinstateRequest();
            if (string.IsNullOrWhiteSpace(identity))
                throw new ArgumentException(nameof(identity));

            var urlParams = new List<KeyValuePair<string, object>>
            {
                new KeyValuePair<string, object>("identity", identity),
            };

            return _goCardlessClient.ExecuteAsync<MandateResponse>(
                "POST",
                "/mandates/:identity/actions/reinstate",
                urlParams,
                request,
                null,
                "data",
                customiseRequestMessage
            );
        }
    }

    /// <summary>
    /// Creates a new mandate object.
    /// </summary>
    public class MandateCreateRequest : IHasIdempotencyKey
    {
        /// <summary>
        /// This field is ACH specific, sometimes referred to as <a
        /// href="https://www.moderntreasury.com/learn/sec-codes">SEC code</a>.
        ///
        /// This is the way that the payer gives authorisation to the merchant.
        /// web: Authorisation is Internet Initiated or via Mobile Entry (maps
        /// to SEC code: WEB)
        /// telephone: Authorisation is provided orally over telephone (maps to
        /// SEC code: TEL)
        /// paper: Authorisation is provided in writing and signed, or similarly
        /// authenticated (maps to SEC code: PPD)
        /// </summary>
        [JsonProperty("authorisation_source")]
        public MandateAuthorisationSource? AuthorisationSource { get; set; }

        /// <summary>
        /// This field is ACH specific, sometimes referred to as <a
        /// href="https://www.moderntreasury.com/learn/sec-codes">SEC code</a>.
        ///
        /// This is the way that the payer gives authorisation to the merchant.
        /// web: Authorisation is Internet Initiated or via Mobile Entry (maps
        /// to SEC code: WEB)
        /// telephone: Authorisation is provided orally over telephone (maps to
        /// SEC code: TEL)
        /// paper: Authorisation is provided in writing and signed, or similarly
        /// authenticated (maps to SEC code: PPD)
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public enum MandateAuthorisationSource
        {
            /// <summary>`authorisation_source` with a value of "web"</summary>
            [EnumMember(Value = "web")]
            Web,

            /// <summary>`authorisation_source` with a value of "telephone"</summary>
            [EnumMember(Value = "telephone")]
            Telephone,

            /// <summary>`authorisation_source` with a value of "paper"</summary>
            [EnumMember(Value = "paper")]
            Paper,
        }

        /// <summary>
        /// Linked resources.
        /// </summary>
        [JsonProperty("links")]
        public MandateLinks Links { get; set; }

        /// <summary>
        /// Linked resources for a Mandate.
        /// </summary>
        public class MandateLinks
        {
            /// <summary>
            /// ID of the associated <a
            /// href="https://docs.gocardless.com/docs/api-reference/creditor">creditor</a>.
            /// Only required if your account manages multiple creditors.
            /// </summary>
            [JsonProperty("creditor")]
            public string Creditor { get; set; }

            /// <summary>
            /// ID of the associated <a
            /// href="https://docs.gocardless.com/docs/api-reference/customer-bank-account">customer
            /// bank account</a> which the mandate is created and submits
            /// payments against.
            /// </summary>
            [JsonProperty("customer_bank_account")]
            public string CustomerBankAccount { get; set; }
        }

        /// <summary>
        /// Key-value store of custom data. Up to 3 keys are permitted, with key
        /// names up to 50 characters and values up to 500 characters.
        /// </summary>
        [JsonProperty("metadata")]
        public IDictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// For ACH customers only. Required for ACH customers. A string
        /// containing the IP address of the payer to whom the mandate belongs
        /// (i.e. as a result of their completion of a mandate setup flow in
        /// their browser).
        ///
        /// Not required for creating offline mandates where
        /// <c>authorisation_source</c> is set to telephone or paper.
        /// </summary>
        [JsonProperty("payer_ip_address")]
        public string PayerIpAddress { get; set; }

        /// <summary>
        /// Unique reference. Different schemes have different length and <a
        /// href="https://docs.gocardless.com/docs/api-reference/character-sets">character
        /// set</a> requirements. GoCardless will generate a unique reference
        /// satisfying the different scheme requirements if this field is left
        /// blank.
        /// </summary>
        [JsonProperty("reference")]
        public string Reference { get; set; }

        /// <summary>
        /// <a name="mandates_scheme"></a>Bank payment scheme to which this
        /// mandate and associated payments are submitted. Can be supplied or
        /// automatically detected from the customer's bank account.
        /// </summary>
        [JsonProperty("scheme")]
        public string Scheme { get; set; }

        /// <summary>
        /// A unique key to ensure that this request only succeeds once, allowing you to safely retry request errors such as network failures.
        /// Any requests, where supported, to create a resource with a key that has previously been used will not succeed.
        /// See: https://developer.gocardless.com/api-reference/#making-requests-idempotency-keys
        /// </summary>
        [JsonIgnore]
        public string IdempotencyKey { get; set; }
    }

    /// <summary>
    /// Returns a <a
    /// href="https://docs.gocardless.com/docs/api-reference/data-conventions#cursor-pagination">cursor-paginated</a>
    /// list of your mandates.
    /// </summary>
    public class MandateListRequest
    {
        /// <summary>
        /// Cursor pointing to the start of the desired set.
        /// </summary>
        [JsonProperty("after")]
        public string After { get; set; }

        /// <summary>
        /// Cursor pointing to the end of the desired set.
        /// </summary>
        [JsonProperty("before")]
        public string Before { get; set; }

        /// <summary>
        /// Limit to records created within certain times.
        /// </summary>
        [JsonProperty("created_at")]
        public CreatedAtParam CreatedAt { get; set; }

        /// <summary>
        /// Specify filters to limit records by creation time.
        /// </summary>
        public class CreatedAtParam
        {
            /// <summary>
            /// Limit to records created after the specified date-time.
            /// </summary>
            [JsonProperty("gt")]
            public DateTimeOffset? GreaterThan { get; set; }

            /// <summary>
            /// Limit to records created on or after the specified date-time.
            /// </summary>
            [JsonProperty("gte")]
            public DateTimeOffset? GreaterThanOrEqual { get; set; }

            /// <summary>
            /// Limit to records created before the specified date-time.
            /// </summary>
            [JsonProperty("lt")]
            public DateTimeOffset? LessThan { get; set; }

            /// <summary>
            /// Limit to records created on or before the specified date-time.
            /// </summary>
            [JsonProperty("lte")]
            public DateTimeOffset? LessThanOrEqual { get; set; }
        }

        /// <summary>
        /// ID of a <a
        /// href="https://docs.gocardless.com/docs/api-reference/creditor">creditor</a>.
        /// If specified, this endpoint will return all mandates for the given
        /// creditor. Cannot be used in conjunction with <c>customer</c> or
        /// <c>customer_bank_account</c>
        /// </summary>
        [JsonProperty("creditor")]
        public string Creditor { get; set; }

        /// <summary>
        /// ID of a <a
        /// href="https://docs.gocardless.com/docs/api-reference/customer">customer</a>.
        /// If specified, this endpoint will return all mandates for the given
        /// customer. Cannot be used in conjunction with
        /// <c>customer_bank_account</c> or <c>creditor</c>
        /// </summary>
        [JsonProperty("customer")]
        public string Customer { get; set; }

        /// <summary>
        /// ID of a <a
        /// href="https://docs.gocardless.com/docs/api-reference/customer-bank-account">customer
        /// bank account</a>. If specified, this endpoint will return all
        /// mandates for the given bank account. Cannot be used in conjunction
        /// with <c>customer</c> or <c>creditor</c>
        /// </summary>
        [JsonProperty("customer_bank_account")]
        public string CustomerBankAccount { get; set; }

        /// <summary>
        /// Includes linked resources in the response. Use <c>customer</c> to
        /// embed customer details, or <c>bank_account</c> to embed bank account
        /// details.
        /// </summary>
        [JsonProperty("include")]
        public string[] Include { get; set; }

        /// <summary>
        /// Number of records to return.
        /// </summary>
        [JsonProperty("limit")]
        public int? Limit { get; set; }

        /// <summary>
        /// Mandate type
        /// </summary>
        [JsonProperty("mandate_type")]
        public string MandateType { get; set; }

        /// <summary>
        /// Mandate type
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public enum MandateMandateType
        {
            /// <summary>`mandate_type` with a value of "bank_debit"</summary>
            [EnumMember(Value = "bank_debit")]
            BankDebit,

            /// <summary>`mandate_type` with a value of "instant"</summary>
            [EnumMember(Value = "instant")]
            Instant,

            /// <summary>`mandate_type` with a value of "recurring"</summary>
            [EnumMember(Value = "recurring")]
            Recurring,

            /// <summary>`mandate_type` with a value of "vrp_commercial"</summary>
            [EnumMember(Value = "vrp_commercial")]
            VrpCommercial,

            /// <summary>`mandate_type` with a value of "vrp_sweeping"</summary>
            [EnumMember(Value = "vrp_sweeping")]
            VrpSweeping,
        }

        /// <summary>
        /// Unique reference. Different schemes have different length and <a
        /// href="https://docs.gocardless.com/docs/api-reference/character-sets">character
        /// set</a> requirements. GoCardless will generate a unique reference
        /// satisfying the different scheme requirements if this field is left
        /// blank.
        /// </summary>
        [JsonProperty("reference")]
        public string Reference { get; set; }

        /// <summary>
        /// Scheme you'd like to retrieve mandates for
        /// </summary>
        [JsonProperty("scheme")]
        public string[] Scheme { get; set; }

        /// <summary>
        /// One or more valid statuses
        /// </summary>
        [JsonProperty("status")]
        public MandateStatus[] Status { get; set; }

        /// <summary>
        /// One of:
        ///
        /// <ul>
        /// <li><c>pending_customer_approval</c>: the mandate has not yet been
        /// signed by the second customer</li>
        /// <li><c>pending_submission</c>: the mandate has not yet been
        /// submitted to the customer's bank</li>
        /// <li><c>pending_migration</c>: the mandate has been migrated to
        /// GoCardless and is waiting submission</li>
        /// <li><c>submitted</c>: the mandate has been submitted to the
        /// customer's bank but has not been processed yet</li>
        /// <li><c>active</c>: the mandate has been successfully set up by the
        /// customer's bank</li>
        /// <li><c>suspended_by_payer</c>: the mandate has been suspended by
        /// payer</li>
        /// <li><c>failed</c>: the mandate could not be created</li>
        /// <li><c>cancelled</c>: the mandate has been cancelled</li>
        /// <li><c>expired</c>: the mandate has expired due to dormancy</li>
        /// <li><c>consumed</c>: the mandate has been consumed and cannot be
        /// reused (note that this only applies to schemes that are per-payment
        /// authorised)</li>
        /// <li><c>blocked</c>: the mandate has been blocked and payments cannot
        /// be created</li>
        /// </ul>
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public enum MandateStatus
        {
            /// <summary>`status` with a value of "pending_customer_approval"</summary>
            [EnumMember(Value = "pending_customer_approval")]
            PendingCustomerApproval,

            /// <summary>`status` with a value of "pending_submission"</summary>
            [EnumMember(Value = "pending_submission")]
            PendingSubmission,

            /// <summary>`status` with a value of "submitted"</summary>
            [EnumMember(Value = "submitted")]
            Submitted,

            /// <summary>`status` with a value of "active"</summary>
            [EnumMember(Value = "active")]
            Active,

            /// <summary>`status` with a value of "failed"</summary>
            [EnumMember(Value = "failed")]
            Failed,

            /// <summary>`status` with a value of "cancelled"</summary>
            [EnumMember(Value = "cancelled")]
            Cancelled,

            /// <summary>`status` with a value of "expired"</summary>
            [EnumMember(Value = "expired")]
            Expired,

            /// <summary>`status` with a value of "consumed"</summary>
            [EnumMember(Value = "consumed")]
            Consumed,

            /// <summary>`status` with a value of "blocked"</summary>
            [EnumMember(Value = "blocked")]
            Blocked,

            /// <summary>`status` with a value of "suspended_by_payer"</summary>
            [EnumMember(Value = "suspended_by_payer")]
            SuspendedByPayer,

            /// <summary>`status` with a value of "pending_migration"</summary>
            [EnumMember(Value = "pending_migration")]
            PendingMigration,
        }
    }

    /// <summary>
    /// Retrieves the details of an existing mandate.
    /// </summary>
    public class MandateGetRequest { }

    /// <summary>
    /// Updates a mandate object. This accepts only the metadata parameter.
    /// </summary>
    public class MandateUpdateRequest
    {
        /// <summary>
        /// Key-value store of custom data. Up to 3 keys are permitted, with key
        /// names up to 50 characters and values up to 500 characters.
        /// </summary>
        [JsonProperty("metadata")]
        public IDictionary<string, string> Metadata { get; set; }
    }

    /// <summary>
    /// Immediately cancels a mandate and all associated cancellable payments.
    /// Any metadata supplied to this endpoint will be stored on the mandate
    /// cancellation event it causes.
    ///
    /// This will fail with a <c>cancellation_failed</c> error if the mandate is
    /// already cancelled.
    /// </summary>
    public class MandateCancelRequest
    {
        /// <summary>
        /// Key-value store of custom data. Up to 3 keys are permitted, with key
        /// names up to 50 characters and values up to 500 characters.
        /// </summary>
        [JsonProperty("metadata")]
        public IDictionary<string, string> Metadata { get; set; }
    }

    /// <summary>
    /// <a name="mandate_not_inactive"></a>Reinstates a cancelled or expired
    /// mandate to the banks. You will receive a <c>resubmission_requested</c>
    /// webhook, but after that reinstating the mandate follows the same process
    /// as its initial creation, so you will receive a <c>submitted</c> webhook,
    /// followed by a <c>reinstated</c> or <c>failed</c> webhook up to two
    /// working days later. Any metadata supplied to this endpoint will be
    /// stored on the <c>resubmission_requested</c> event it causes.
    ///
    /// This will fail with a <c>mandate_not_inactive</c> error if the mandate
    /// is already being submitted, or is active.
    ///
    /// Mandates can be resubmitted up to 10 times.
    /// </summary>
    public class MandateReinstateRequest
    {
        /// <summary>
        /// Key-value store of custom data. Up to 3 keys are permitted, with key
        /// names up to 50 characters and values up to 500 characters.
        /// </summary>
        [JsonProperty("metadata")]
        public IDictionary<string, string> Metadata { get; set; }
    }

    /// <summary>
    /// An API response for a request returning a single mandate.
    /// </summary>
    public class MandateResponse : ApiResponse
    {
        /// <summary>
        /// The mandate from the response.
        /// </summary>
        [JsonProperty("mandates")]
        public Mandate Mandate { get; private set; }
    }

    /// <summary>
    /// An API response for a request returning a list of mandates.
    /// </summary>
    public class MandateListResponse : ApiResponse
    {
        /// <summary>
        /// The list of mandates from the response.
        /// </summary>
        [JsonProperty("mandates")]
        public IReadOnlyList<Mandate> Mandates { get; private set; }

        /// <summary>
        /// Response metadata (e.g. pagination cursors)
        /// </summary>
        public Meta Meta { get; private set; }
    }
}
