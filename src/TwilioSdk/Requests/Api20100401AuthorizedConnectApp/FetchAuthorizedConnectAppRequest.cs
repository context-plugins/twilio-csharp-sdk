using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401AuthorizedConnectApp;

/// <summary>
/// The inputs of the FetchAuthorizedConnectApp operation.
/// </summary>
public sealed record FetchAuthorizedConnectAppRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the AuthorizedConnectApp resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the Connect App to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CN[0-9a-fA-F]{32}$")]
    public required string ConnectAppSid { get; init; }
}
