using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.VideoV1CompositionSettingsApi;

/// <summary>
/// The inputs of the CreateCompositionSettings operation.
/// </summary>
public sealed record CreateCompositionSettingsRequest
{
    /// <summary>
    /// A descriptive string that you create to describe the resource and show to the user in the console
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// The SID of the stored Credential resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CR[0-9a-fA-F]{32}$")]
    public string? AwsCredentialsSid { get; init; }

    /// <summary>
    /// The SID of the Public Key resource to use for encryption.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CR[0-9a-fA-F]{32}$")]
    public string? EncryptionKeySid { get; init; }

    /// <summary>
    /// The URL of the AWS S3 bucket where the compositions should be stored. We only support DNS-compliant URLs like <c>https://documentation-example-twilio-bucket/compositions</c>, where <c>compositions</c> is the path in which you want the compositions to be stored. This URL accepts only URI-valid characters, as described in the <see href="https://tools.ietf.org/html/rfc3986#section-2">RFC 3986</see>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? AwsS3Url { get; init; }

    /// <summary>
    /// Whether all compositions should be written to the <c>aws_s3_url</c>. When <c>false</c>, all compositions are stored in our cloud.
    /// </summary>
    public bool? AwsStorageEnabled { get; init; }

    /// <summary>
    /// Whether all compositions should be stored in an encrypted form. The default is <c>false</c>.
    /// </summary>
    public bool? EncryptionEnabled { get; init; }
}
