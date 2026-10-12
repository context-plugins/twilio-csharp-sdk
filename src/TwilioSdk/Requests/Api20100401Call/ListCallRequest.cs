using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Call;

/// <summary>
/// The inputs of the ListCall operation.
/// </summary>
public sealed record ListCallRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Call resource(s) to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// Only show calls made to this phone number, SIP address, Client identifier or SIM SID.
    /// </summary>
    public string? To { get; init; }

    /// <summary>
    /// Only include calls from this phone number, SIP address, Client identifier or SIM SID.
    /// </summary>
    public string? From { get; init; }

    /// <summary>
    /// Only include calls spawned by calls with this SID.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public string? ParentCallSid { get; init; }

    /// <summary>
    /// The status of the calls to include. Can be: <c>queued</c>, <c>ringing</c>, <c>in-progress</c>, <c>canceled</c>, <c>completed</c>, <c>failed</c>, <c>busy</c>, or <c>no-answer</c>.
    /// </summary>
    public CallEnumStatus? Status { get; init; }

    /// <summary>
    /// Only include calls that started on this date. Specify a date as <c>YYYY-MM-DD</c> in UTC, for example: <c>2009-07-06</c>, to read only calls that started on this date.
    /// </summary>
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// Only include calls that started before this date. Specify a date as <c>YYYY-MM-DD</c> in UTC, for example: <c>2009-07-06</c>, to read only calls that started before this date.
    /// </summary>
    public DateTimeOffset? StartTimeQuery { get; init; }

    /// <summary>
    /// Only include calls that started on or after this date. Specify a date as <c>YYYY-MM-DD</c> in UTC, for example: <c>2009-07-06</c>, to read only calls that started on or after this date.
    /// </summary>
    public DateTimeOffset? StartTimeQueryQuery { get; init; }

    /// <summary>
    /// Only include calls that ended on this date. Specify a date as <c>YYYY-MM-DD</c> in UTC, for example: <c>2009-07-06</c>, to read only calls that ended on this date.
    /// </summary>
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// Only include calls that ended before this date. Specify a date as <c>YYYY-MM-DD</c> in UTC, for example: <c>2009-07-06</c>, to read only calls that ended before this date.
    /// </summary>
    public DateTimeOffset? EndTimeQuery { get; init; }

    /// <summary>
    /// Only include calls that ended on or after this date. Specify a date as <c>YYYY-MM-DD</c> in UTC, for example: <c>2009-07-06</c>, to read only calls that ended on or after this date.
    /// </summary>
    public DateTimeOffset? EndTimeQueryQuery { get; init; }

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
