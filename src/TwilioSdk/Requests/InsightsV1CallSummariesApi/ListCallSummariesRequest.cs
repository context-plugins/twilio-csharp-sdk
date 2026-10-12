using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.InsightsV1CallSummariesApi;

/// <summary>
/// The inputs of the ListCallSummaries operation.
/// </summary>
public sealed record ListCallSummariesRequest
{
    /// <summary>
    /// A calling party. Could be an E.164 number, a SIP URI, or a Twilio Client registered name.
    /// </summary>
    public string? From { get; init; }

    /// <summary>
    /// A called party. Could be an E.164 number, a SIP URI, or a Twilio Client registered name.
    /// </summary>
    public string? To { get; init; }

    /// <summary>
    /// An origination carrier.
    /// </summary>
    public string? FromCarrier { get; init; }

    /// <summary>
    /// A destination carrier.
    /// </summary>
    public string? ToCarrier { get; init; }

    /// <summary>
    /// A source country code based on phone number in From.
    /// </summary>
    public string? FromCountryCode { get; init; }

    /// <summary>
    /// A destination country code. Based on phone number in To.
    /// </summary>
    public string? ToCountryCode { get; init; }

    /// <summary>
    /// A boolean flag indicating whether or not the caller was verified using SHAKEN/STIR.One of 'true' or 'false'.
    /// </summary>
    public bool? VerifiedCaller { get; init; }

    /// <summary>
    /// A boolean flag indicating the presence of one or more <see href="https://www.twilio.com/docs/voice/voice-insights/api/call/details-call-tags">Voice Insights Call Tags</see>.
    /// </summary>
    public bool? HasTag { get; init; }

    /// <summary>
    /// A Start time of the calls. xm (x minutes), xh (x hours), xd (x days), 1w, 30m, 3d, 4w or datetime-ISO. Defaults to 4h.
    /// </summary>
    public string? StartTime { get; init; }

    /// <summary>
    /// An End Time of the calls. xm (x minutes), xh (x hours), xd (x days), 1w, 30m, 3d, 4w or datetime-ISO. Defaults to 0m.
    /// </summary>
    public string? EndTime { get; init; }

    /// <summary>
    /// A Call Type of the calls. One of <c>carrier</c>, <c>sip</c>, <c>trunking</c> or <c>client</c>.
    /// </summary>
    public string? CallType { get; init; }

    /// <summary>
    /// A Call State of the calls. One of <c>ringing</c>, <c>completed</c>, <c>busy</c>, <c>fail</c>, <c>noanswer</c>, <c>canceled</c>, <c>answered</c>, <c>undialed</c>.
    /// </summary>
    public string? CallState { get; init; }

    /// <summary>
    /// A Direction of the calls. One of <c>outbound_api</c>, <c>outbound_dial</c>, <c>inbound</c>, <c>trunking_originating</c>, <c>trunking_terminating</c>.
    /// </summary>
    public string? Direction { get; init; }

    /// <summary>
    /// A Processing State of the Call Summaries. One of <c>completed</c>, <c>partial</c> or <c>all</c>.
    /// </summary>
    public CallSummariesEnumProcessingStateRequest? ProcessingState { get; init; }

    /// <summary>
    /// A Sort By criterion for the returned list of Call Summaries. One of <c>start_time</c> or <c>end_time</c>.
    /// </summary>
    public CallSummariesEnumSortBy? SortBy { get; init; }

    /// <summary>
    /// A unique SID identifier of a Subaccount.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public string? Subaccount { get; init; }

    /// <summary>
    /// A boolean flag indicating an abnormal session where the last SIP response was not 200 OK.
    /// </summary>
    public bool? AbnormalSession { get; init; }

    /// <summary>
    /// An Answered By value for the calls based on <c>Answering Machine Detection (AMD)</c>. One of <c>unknown</c>, <c>machine_start</c>, <c>machine_end_beep</c>, <c>machine_end_silence</c>, <c>machine_end_other</c>, <c>human</c> or <c>fax</c>.
    /// </summary>
    public CallSummariesEnumAnsweredBy? AnsweredBy { get; init; }

    /// <summary>
    /// Either machine or human.
    /// </summary>
    public string? AnsweredByAnnotation { get; init; }

    /// <summary>
    /// A Connectivity Issue with the calls. One of <c>no_connectivity_issue</c>, <c>invalid_number</c>, <c>caller_id</c>, <c>dropped_call</c>, or <c>number_reachability</c>.
    /// </summary>
    public string? ConnectivityIssueAnnotation { get; init; }

    /// <summary>
    /// A subjective Quality Issue with the calls. One of <c>no_quality_issue</c>, <c>low_volume</c>, <c>choppy_robotic</c>, <c>echo</c>, <c>dtmf</c>, <c>latency</c>, <c>owa</c>, <c>static_noise</c>.
    /// </summary>
    public string? QualityIssueAnnotation { get; init; }

    /// <summary>
    /// A boolean flag indicating spam calls.
    /// </summary>
    public bool? SpamAnnotation { get; init; }

    /// <summary>
    /// A Call Score of the calls. Use a range of 1-5 to indicate the call experience score, with the following mapping as a reference for the rated call [5: Excellent, 4: Good, 3 : Fair, 2 : Poor, 1: Bad].
    /// </summary>
    public string? CallScoreAnnotation { get; init; }

    /// <summary>
    /// A boolean flag indicating whether or not the calls were branded using Twilio Branded Calls. One of 'true' or 'false'
    /// </summary>
    public bool? BrandedEnabled { get; init; }

    /// <summary>
    /// A boolean flag indicating whether or not the phone number had voice integrity enabled.One of 'true' or 'false'
    /// </summary>
    public bool? VoiceIntegrityEnabled { get; init; }

    /// <summary>
    /// A unique SID identifier of the Branded Call.
    /// </summary>
    public string? BrandedBundleSid { get; init; }

    /// <summary>
    /// Indicates whether the branded logo was displayed during the in_brand branded call. Possible values are true (logo was present) or false (logo was not present).
    /// </summary>
    public bool? BrandedLogo { get; init; }

    /// <summary>
    /// Indicates whether the Branded Call is in_band vs out_of_band.
    /// </summary>
    public string? BrandedType { get; init; }

    /// <summary>
    /// Specifies the user-defined purpose for the call, as provided during the setup of in_band branded calling.
    /// </summary>
    public string? BrandedUseCase { get; init; }

    /// <summary>
    /// Specifies the user-defined reason for the call, which will be displayed to the end user on their mobile device during an in_band branded call.
    /// </summary>
    public string? BrandedCallReason { get; init; }

    /// <summary>
    /// A unique SID identifier of the Voice Integrity Profile.
    /// </summary>
    public string? VoiceIntegrityBundleSid { get; init; }

    /// <summary>
    /// A Voice Integrity Use Case . Is of type enum. One of 'abandoned_cart', 'appointment_reminders', 'appointment_scheduling', 'asset_management', 'automated_support', 'call_tracking', 'click_to_call', 'contact_tracing', 'contactless_delivery', 'customer_support', 'dating/social', 'delivery_notifications', 'distance_learning', 'emergency_notifications', 'employee_notifications', 'exam_proctoring', 'field_notifications', 'first_responder', 'fraud_alerts', 'group_messaging', 'identify_&amp;_verification', 'intelligent_routing', 'lead_alerts', 'lead_distribution', 'lead_generation', 'lead_management', 'lead_nurturing', 'marketing_events', 'mass_alerts', 'meetings/collaboration', 'order_notifications', 'outbound_dialer', 'pharmacy', 'phone_system', 'purchase_confirmation', 'remote_appointments', 'rewards_program', 'self-service', 'service_alerts', 'shift_management', 'survey/research', 'telehealth', 'telemarketing', 'therapy_(individual+group)'.
    /// </summary>
    public string? VoiceIntegrityUseCase { get; init; }

    /// <summary>
    /// A Business Identity of the calls. Is of type enum. One of 'direct_customer', 'isv_reseller_or_partner'.
    /// </summary>
    public string? BusinessProfileIdentity { get; init; }

    /// <summary>
    /// A Business Industry of the calls. Is of type enum. One of 'automotive', 'agriculture', 'banking', 'consumer', 'construction', 'education', 'engineering', 'energy', 'oil_and_gas', 'fast_moving_consumer_goods', 'financial', 'fintech', 'food_and_beverage', 'government', 'healthcare', 'hospitality', 'insurance', 'legal', 'manufacturing', 'media', 'online', 'professional_services', 'raw_materials', 'real_estate', 'religion', 'retail', 'jewelry', 'technology', 'telecommunications', 'transportation', 'travel', 'electronics', 'not_for_profit'
    /// </summary>
    public string? BusinessProfileIndustry { get; init; }

    /// <summary>
    /// A unique SID identifier of the Business Profile.
    /// </summary>
    public string? BusinessProfileBundleSid { get; init; }

    /// <summary>
    /// A Business Profile Type of the calls. Is of type enum. One of 'primary', 'secondary'.
    /// </summary>
    public string? BusinessProfileType { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 1000.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}
