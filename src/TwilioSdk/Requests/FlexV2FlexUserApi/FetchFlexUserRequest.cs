using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV2FlexUserApi;

/// <summary>
/// The inputs of the FetchFlexUser operation.
/// </summary>
public sealed record FetchFlexUserRequest
{
    /// <summary>
    /// The unique ID created by Twilio to identify a Flex instance.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^GO[0-9a-fA-F]{32}$")]
    public required string InstanceSid { get; init; }

    /// <summary>
    /// The unique id for the flex user to be retrieved.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FU[0-9a-fA-F]{32}$")]
    public required string FlexUserSid { get; init; }
}
