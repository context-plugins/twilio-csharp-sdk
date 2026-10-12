using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.InsightsV1Setting;

/// <summary>
/// The inputs of the FetchAccountSettings operation.
/// </summary>
public sealed record FetchAccountSettingsRequest
{
    /// <summary>
    /// The unique SID identifier of the Subaccount.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public string? SubaccountSid { get; init; }
}
