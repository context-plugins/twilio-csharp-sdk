using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.Api20100401IncomingPhoneNumber;

/// <summary>
/// The inputs of the ListIncomingPhoneNumber operation.
/// </summary>
public sealed record ListIncomingPhoneNumberRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the IncomingPhoneNumber resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// Whether to include phone numbers new to the Twilio platform. Can be: <c>true</c> or <c>false</c> and the default is <c>true</c>.
    /// </summary>
    public bool? Beta { get; init; }

    /// <summary>
    /// A string that identifies the IncomingPhoneNumber resources to read.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The phone numbers of the IncomingPhoneNumber resources to read. You can specify partial numbers and use '*' as a wildcard for any digit.
    /// </summary>
    public string? PhoneNumber { get; init; }

    /// <summary>
    /// Whether to include phone numbers based on their origin. Can be: <c>twilio</c> or <c>hosted</c>. By default, phone numbers of all origin are included.
    /// </summary>
    public string? Origin { get; init; }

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
