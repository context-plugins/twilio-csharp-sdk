using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV2BundleCloneApi;

/// <summary>
/// The inputs of the CreateBundleClone operation.
/// </summary>
public sealed record CreateBundleCloneRequest
{
    /// <summary>
    /// The unique string that identifies the Bundle to be cloned.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string BundleSid { get; init; }

    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> where the bundle needs to be cloned.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string TargetAccountSid { get; init; }

    /// <summary>
    /// If set to true, the cloned bundle will be in the DRAFT state, else it will be twilio-approved
    /// </summary>
    public bool? MoveToDraft { get; init; }

    /// <summary>
    /// The string that you assigned to describe the cloned bundle.
    /// </summary>
    public string? FriendlyName { get; init; }
}
