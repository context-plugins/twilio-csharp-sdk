using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.Api20100401ConferenceRecording;

/// <summary>
/// The inputs of the ListConferenceRecording operation.
/// </summary>
public sealed record ListConferenceRecordingRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Conference Recording resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Conference SID that identifies the conference associated with the recording to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CF[0-9a-fA-F]{32}$")]
    public required string ConferenceSid { get; init; }

    /// <summary>
    /// The <c>date_created</c> value, specified as <c>YYYY-MM-DD</c>, of the resources to read. You can also specify inequality: <c>DateCreated&lt;=YYYY-MM-DD</c> will return recordings generated at or before midnight on a given date, and <c>DateCreated&gt;=YYYY-MM-DD</c> returns recordings generated at or after midnight on a date.
    /// </summary>
    public DateTimeOffset? DateCreated { get; init; }

    /// <summary>
    /// The <c>date_created</c> value, specified as <c>YYYY-MM-DD</c>, of the resources to read. You can also specify inequality: <c>DateCreated&lt;=YYYY-MM-DD</c> will return recordings generated at or before midnight on a given date, and <c>DateCreated&gt;=YYYY-MM-DD</c> returns recordings generated at or after midnight on a date.
    /// </summary>
    public DateTimeOffset? DateCreatedQuery { get; init; }

    /// <summary>
    /// The <c>date_created</c> value, specified as <c>YYYY-MM-DD</c>, of the resources to read. You can also specify inequality: <c>DateCreated&lt;=YYYY-MM-DD</c> will return recordings generated at or before midnight on a given date, and <c>DateCreated&gt;=YYYY-MM-DD</c> returns recordings generated at or after midnight on a date.
    /// </summary>
    public DateTimeOffset? DateCreatedQueryQuery { get; init; }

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
