using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.Api20100401Message;

/// <summary>
/// The inputs of the ListMessage operation.
/// </summary>
public sealed record ListMessageRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> associated with the Message resources.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// Filter by recipient. For example: Set this parameter to <c>+15558881111</c> to retrieve a list of Message resources sent to <c>+15558881111</c>.
    /// </summary>
    public string? To { get; init; }

    /// <summary>
    /// Filter by sender. For example: Set this parameter to <c>+15552229999</c> to retrieve a list of Message resources sent by <c>+15552229999</c>.
    /// </summary>
    public string? From { get; init; }

    /// <summary>
    /// Filter by Message <c>sent_date</c>. Accepts GMT dates in the following formats: <c>YYYY-MM-DD</c> (to find Messages with a specific <c>sent_date</c>), <c>&lt;=YYYY-MM-DD</c> (to find Messages with <c>sent_date</c>s on and before a specific date), and <c>&gt;=YYYY-MM-DD</c> (to find Messages with <c>sent_dates</c> on and after a specific date).
    /// </summary>
    public DateTimeOffset? DateSent { get; init; }

    /// <summary>
    /// Filter by Message <c>sent_date</c>. Accepts GMT dates in the following formats: <c>YYYY-MM-DD</c> (to find Messages with a specific <c>sent_date</c>), <c>&lt;=YYYY-MM-DD</c> (to find Messages with <c>sent_date</c>s on and before a specific date), and <c>&gt;=YYYY-MM-DD</c> (to find Messages with <c>sent_dates</c> on and after a specific date).
    /// </summary>
    public DateTimeOffset? DateSentQuery { get; init; }

    /// <summary>
    /// Filter by Message <c>sent_date</c>. Accepts GMT dates in the following formats: <c>YYYY-MM-DD</c> (to find Messages with a specific <c>sent_date</c>), <c>&lt;=YYYY-MM-DD</c> (to find Messages with <c>sent_date</c>s on and before a specific date), and <c>&gt;=YYYY-MM-DD</c> (to find Messages with <c>sent_dates</c> on and after a specific date).
    /// </summary>
    public DateTimeOffset? DateSentQueryQuery { get; init; }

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
