using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.InsightsV1Setting;

/// <summary>
/// The inputs of the UpdateAccountSettings operation.
/// </summary>
public sealed record UpdateAccountSettingsRequest
{
    /// <summary>
    /// A boolean flag to enable Advanced Features for Voice Insights.
    /// </summary>
    public bool? AdvancedFeatures { get; init; }

    /// <summary>
    /// A boolean flag to enable Voice Trace.
    /// </summary>
    public bool? VoiceTrace { get; init; }

    /// <summary>
    /// The unique SID identifier of the Subaccount.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public string? SubaccountSid { get; init; }
}
