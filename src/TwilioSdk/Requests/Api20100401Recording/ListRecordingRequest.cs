using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.Api20100401Recording;

/// <summary>
/// The inputs of the ListRecording operation.
/// </summary>
public sealed record ListRecordingRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Recording resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// Only include recordings that were created on this date. Specify a date as <c>YYYY-MM-DD</c> in GMT, for example: <c>2009-07-06</c>, to read recordings that were created on this date. You can also specify an inequality, such as <c>DateCreated&lt;=YYYY-MM-DD</c>, to read recordings that were created on or before midnight of this date, and <c>DateCreated&gt;=YYYY-MM-DD</c> to read recordings that were created on or after midnight of this date.
    /// </summary>
    public DateTimeOffset? DateCreated { get; init; }

    /// <summary>
    /// Only include recordings that were created on this date. Specify a date as <c>YYYY-MM-DD</c> in GMT, for example: <c>2009-07-06</c>, to read recordings that were created on this date. You can also specify an inequality, such as <c>DateCreated&lt;=YYYY-MM-DD</c>, to read recordings that were created on or before midnight of this date, and <c>DateCreated&gt;=YYYY-MM-DD</c> to read recordings that were created on or after midnight of this date.
    /// </summary>
    public DateTimeOffset? DateCreatedQuery { get; init; }

    /// <summary>
    /// Only include recordings that were created on this date. Specify a date as <c>YYYY-MM-DD</c> in GMT, for example: <c>2009-07-06</c>, to read recordings that were created on this date. You can also specify an inequality, such as <c>DateCreated&lt;=YYYY-MM-DD</c>, to read recordings that were created on or before midnight of this date, and <c>DateCreated&gt;=YYYY-MM-DD</c> to read recordings that were created on or after midnight of this date.
    /// </summary>
    public DateTimeOffset? DateCreatedQueryQuery { get; init; }

    /// <summary>
    /// The <see href="https://www.twilio.com/docs/voice/api/call-resource">Call</see> SID of the resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public string? CallSid { get; init; }

    /// <summary>
    /// The Conference SID that identifies the conference associated with the recording to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CF[0-9a-fA-F]{32}$")]
    public string? ConferenceSid { get; init; }

    /// <summary>
    /// A boolean parameter indicating whether to retrieve soft deleted recordings or not. Recordings metadata are kept after deletion for a retention period of 40 days.
    /// </summary>
    public bool? IncludeSoftDeleted { get; init; }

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
