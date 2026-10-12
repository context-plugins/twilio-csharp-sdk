using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1ConfigurationApi;

/// <summary>
/// The inputs of the FetchServiceConfiguration operation.
/// </summary>
public sealed record FetchServiceConfigurationRequest
{
    /// <summary>
    /// The SID of the Service configuration resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }
}
