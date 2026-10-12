using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Conference;

/// <summary>
/// The inputs of the ListConference operation.
/// </summary>
public sealed record ListConferenceRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Conference resource(s) to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// Only include conferences that were created on this date. Specify a date as <c>YYYY-MM-DD</c> in UTC, for example: <c>2009-07-06</c>, to read only conferences that were created on this date. You can also specify an inequality, such as <c>DateCreated&lt;=YYYY-MM-DD</c>, to read conferences that were created on or before midnight of this date, and <c>DateCreated&gt;=YYYY-MM-DD</c> to read conferences that were created on or after midnight of this date.
    /// </summary>
    public DateTimeOffset? DateCreated { get; init; }

    /// <summary>
    /// Only include conferences that were created on this date. Specify a date as <c>YYYY-MM-DD</c> in UTC, for example: <c>2009-07-06</c>, to read only conferences that were created on this date. You can also specify an inequality, such as <c>DateCreated&lt;=YYYY-MM-DD</c>, to read conferences that were created on or before midnight of this date, and <c>DateCreated&gt;=YYYY-MM-DD</c> to read conferences that were created on or after midnight of this date.
    /// </summary>
    public DateTimeOffset? DateCreatedQuery { get; init; }

    /// <summary>
    /// Only include conferences that were created on this date. Specify a date as <c>YYYY-MM-DD</c> in UTC, for example: <c>2009-07-06</c>, to read only conferences that were created on this date. You can also specify an inequality, such as <c>DateCreated&lt;=YYYY-MM-DD</c>, to read conferences that were created on or before midnight of this date, and <c>DateCreated&gt;=YYYY-MM-DD</c> to read conferences that were created on or after midnight of this date.
    /// </summary>
    public DateTimeOffset? DateCreatedQueryQuery { get; init; }

    /// <summary>
    /// Only include conferences that were last updated on this date. Specify a date as <c>YYYY-MM-DD</c> in UTC, for example: <c>2009-07-06</c>, to read only conferences that were last updated on this date. You can also specify an inequality, such as <c>DateUpdated&lt;=YYYY-MM-DD</c>, to read conferences that were last updated on or before midnight of this date, and <c>DateUpdated&gt;=YYYY-MM-DD</c> to read conferences that were last updated on or after midnight of this date.
    /// </summary>
    public DateTimeOffset? DateUpdated { get; init; }

    /// <summary>
    /// Only include conferences that were last updated on this date. Specify a date as <c>YYYY-MM-DD</c> in UTC, for example: <c>2009-07-06</c>, to read only conferences that were last updated on this date. You can also specify an inequality, such as <c>DateUpdated&lt;=YYYY-MM-DD</c>, to read conferences that were last updated on or before midnight of this date, and <c>DateUpdated&gt;=YYYY-MM-DD</c> to read conferences that were last updated on or after midnight of this date.
    /// </summary>
    public DateTimeOffset? DateUpdatedQuery { get; init; }

    /// <summary>
    /// Only include conferences that were last updated on this date. Specify a date as <c>YYYY-MM-DD</c> in UTC, for example: <c>2009-07-06</c>, to read only conferences that were last updated on this date. You can also specify an inequality, such as <c>DateUpdated&lt;=YYYY-MM-DD</c>, to read conferences that were last updated on or before midnight of this date, and <c>DateUpdated&gt;=YYYY-MM-DD</c> to read conferences that were last updated on or after midnight of this date.
    /// </summary>
    public DateTimeOffset? DateUpdatedQueryQuery { get; init; }

    /// <summary>
    /// The string that identifies the Conference resources to read.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The status of the resources to read. Can be: <c>init</c>, <c>in-progress</c>, or <c>completed</c>.
    /// </summary>
    public ConferenceEnumStatus? Status { get; init; }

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
