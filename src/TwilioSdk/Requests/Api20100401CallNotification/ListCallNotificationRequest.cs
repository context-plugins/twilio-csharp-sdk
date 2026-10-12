using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.Api20100401CallNotification;

/// <summary>
/// The inputs of the ListCallNotification operation.
/// </summary>
public sealed record ListCallNotificationRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Call Notification resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The <see href="https://www.twilio.com/docs/voice/api/call-resource">Call</see> SID of the Call Notification resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }

    /// <summary>
    /// Only read notifications of the specified log level. Can be:  <c>0</c> to read only ERROR notifications or <c>1</c> to read only WARNING notifications. By default, all notifications are read.
    /// </summary>
    public int? Log { get; init; }

    /// <summary>
    /// Only show notifications for the specified date, formatted as <c>YYYY-MM-DD</c>. You can also specify an inequality, such as <c>&lt;=YYYY-MM-DD</c> for messages logged at or before midnight on a date, or <c>&gt;=YYYY-MM-DD</c> for messages logged at or after midnight on a date.
    /// </summary>
    public DateTimeOffset? MessageDate { get; init; }

    /// <summary>
    /// Only show notifications for the specified date, formatted as <c>YYYY-MM-DD</c>. You can also specify an inequality, such as <c>&lt;=YYYY-MM-DD</c> for messages logged at or before midnight on a date, or <c>&gt;=YYYY-MM-DD</c> for messages logged at or after midnight on a date.
    /// </summary>
    public DateTimeOffset? MessageDateQuery { get; init; }

    /// <summary>
    /// Only show notifications for the specified date, formatted as <c>YYYY-MM-DD</c>. You can also specify an inequality, such as <c>&lt;=YYYY-MM-DD</c> for messages logged at or before midnight on a date, or <c>&gt;=YYYY-MM-DD</c> for messages logged at or after midnight on a date.
    /// </summary>
    public DateTimeOffset? MessageDateQueryQuery { get; init; }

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
