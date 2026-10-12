using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Trigger;

/// <summary>
/// The inputs of the CreateUsageTrigger operation.
/// </summary>
public sealed record CreateUsageTriggerRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that will create the resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The URL we should call using <c>callback_method</c> when the trigger fires.
    /// </summary>
    [Format(FormatKind.Uri)]
    public required string CallbackUrl { get; init; }

    /// <summary>
    /// The usage value at which the trigger should fire.  For convenience, you can use an offset value such as <c>+30</c> to specify a trigger_value that is 30 units more than the current usage value. Be sure to urlencode a <c>+</c> as <c>%2B</c>.
    /// </summary>
    public required string TriggerValue { get; init; }

    /// <summary>
    /// The usage category that the trigger should watch.  Use one of the supported <see href="https://www.twilio.com/docs/usage/api/usage-record#usage-categories">usage categories</see> for this value.
    /// </summary>
    public required string UsageCategory { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>callback_url</c>. Can be: <c>GET</c> or <c>POST</c> and the default is <c>POST</c>.
    /// </summary>
    public CallbackMethod1? CallbackMethod { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the resource. It can be up to 64 characters long.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The frequency of a recurring UsageTrigger.  Can be: <c>daily</c>, <c>monthly</c>, or <c>yearly</c> for recurring triggers or empty for non-recurring triggers. A trigger will only fire once during each period. Recurring times are in GMT.
    /// </summary>
    public UsageTriggerEnumRecurring? Recurring { get; init; }

    /// <summary>
    /// The field in the <see href="https://www.twilio.com/docs/usage/api/usage-record">UsageRecord</see> resource that fires the trigger.  Can be: <c>count</c>, <c>usage</c>, or <c>price</c>, as described in the <see href="https://www.twilio.com/docs/usage/api/usage-record#usage-count-price">UsageRecords documentation</see>.
    /// </summary>
    public UsageTriggerEnumTriggerField? TriggerBy { get; init; }
}
