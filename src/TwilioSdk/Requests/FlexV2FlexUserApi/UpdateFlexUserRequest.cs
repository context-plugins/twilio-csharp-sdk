using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV2FlexUserApi;

/// <summary>
/// The inputs of the UpdateFlexUser operation.
/// </summary>
public sealed record UpdateFlexUserRequest
{
    /// <summary>
    /// The unique ID created by Twilio to identify a Flex instance.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^GO[0-9a-fA-F]{32}$")]
    public required string InstanceSid { get; init; }

    /// <summary>
    /// The unique id for the flex user.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FU[0-9a-fA-F]{32}$")]
    public required string FlexUserSid { get; init; }

    /// <summary>
    /// Email of the User.
    /// </summary>
    public string? Email { get; init; }

    /// <summary>
    /// The unique SID identifier of the Twilio Unified User.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^US[0-9a-fA-F]{32}$")]
    public string? UserSid { get; init; }

    /// <summary>
    /// The locale preference of the user.
    /// </summary>
    public string? Locale { get; init; }
}
