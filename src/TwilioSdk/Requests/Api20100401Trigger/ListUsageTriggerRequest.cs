using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Trigger;

/// <summary>
/// The inputs of the ListUsageTrigger operation.
/// </summary>
public sealed record ListUsageTriggerRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the UsageTrigger resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The frequency of recurring UsageTriggers to read. Can be: <c>daily</c>, <c>monthly</c>, or <c>yearly</c> to read recurring UsageTriggers. An empty value or a value of <c>alltime</c> reads non-recurring UsageTriggers.
    /// </summary>
    public UsageTriggerEnumRecurring? Recurring { get; init; }

    /// <summary>
    /// The trigger field of the UsageTriggers to read.  Can be: <c>count</c>, <c>usage</c>, or <c>price</c> as described in the <see href="https://www.twilio.com/docs/usage/api/usage-record#usage-count-price">UsageRecords documentation</see>.
    /// </summary>
    public UsageTriggerEnumTriggerField? TriggerBy { get; init; }

    /// <summary>
    /// The usage category of the UsageTriggers to read. Must be a supported <see href="https://www.twilio.com/docs/usage/api/usage-record#usage-categories">usage categories</see>.
    /// </summary>
    public string? UsageCategory { get; init; }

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
