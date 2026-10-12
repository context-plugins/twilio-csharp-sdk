using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.Api20100401LastMonth;

/// <summary>
/// The inputs of the ListUsageRecordLastMonth operation.
/// </summary>
public sealed record ListUsageRecordLastMonthRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the UsageRecord resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The <see href="https://www.twilio.com/docs/usage/api/usage-record#usage-categories">usage category</see> of the UsageRecord resources to read. Only UsageRecord resources in the specified category are retrieved.
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// Only include usage that has occurred on or after this date. Specify the date in GMT and format as <c>YYYY-MM-DD</c>. You can also specify offsets from the current date, such as: <c>-30days</c>, which will set the start date to be 30 days before the current date.
    /// </summary>
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// Only include usage that occurred on or before this date. Specify the date in GMT and format as <c>YYYY-MM-DD</c>.  You can also specify offsets from the current date, such as: <c>+30days</c>, which will set the end date to 30 days from the current date.
    /// </summary>
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// Whether to include usage from the master account and all its subaccounts. Can be: <c>true</c> (the default) to include usage from the master account and all subaccounts or <c>false</c> to retrieve usage from only the specified account.
    /// </summary>
    public bool? IncludeSubaccounts { get; init; }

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
