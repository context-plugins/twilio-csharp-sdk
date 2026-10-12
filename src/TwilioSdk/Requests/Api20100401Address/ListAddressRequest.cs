using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.Api20100401Address;

/// <summary>
/// The inputs of the ListAddress operation.
/// </summary>
public sealed record ListAddressRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that is responsible for the Address resource to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The <c>customer_name</c> of the Address resources to read.
    /// </summary>
    public string? CustomerName { get; init; }

    /// <summary>
    /// The string that identifies the Address resources to read.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// Whether the address can be associated to a number for emergency calling.
    /// </summary>
    public bool? EmergencyEnabled { get; init; }

    /// <summary>
    /// The ISO country code of the Address resources to read.
    /// </summary>
    public string? IsoCountry { get; init; }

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
