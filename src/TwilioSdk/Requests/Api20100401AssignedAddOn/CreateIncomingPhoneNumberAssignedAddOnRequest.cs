using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401AssignedAddOn;

/// <summary>
/// The inputs of the CreateIncomingPhoneNumberAssignedAddOn operation.
/// </summary>
public sealed record CreateIncomingPhoneNumberAssignedAddOnRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that will create the resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the Phone Number to assign the Add-on.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^PN[0-9a-fA-F]{32}$")]
    public required string ResourceSid { get; init; }

    /// <summary>
    /// The SID that identifies the Add-on installation.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^XE[0-9a-fA-F]{32}$")]
    public required string InstalledAddOnSid { get; init; }
}
