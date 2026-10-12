using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.VideoV1RecordingSettingsApi;

/// <summary>
/// The inputs of the CreateRecordingSettings operation.
/// </summary>
public sealed record CreateRecordingSettingsRequest
{
    /// <summary>
    /// A descriptive string that you create to describe the resource and be shown to users in the console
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
    /// The URL of the AWS S3 bucket where the recordings should be stored. We only support DNS-compliant URLs like <c>https://documentation-example-twilio-bucket/recordings</c>, where <c>recordings</c> is the path in which you want the recordings to be stored. This URL accepts only URI-valid characters, as described in the <see href="https://tools.ietf.org/html/rfc3986#section-2">RFC 3986</see>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? AwsS3Url { get; init; }

    /// <summary>
    /// Whether all recordings should be written to the <c>aws_s3_url</c>. When <c>false</c>, all recordings are stored in our cloud.
    /// </summary>
    public bool? AwsStorageEnabled { get; init; }

    /// <summary>
    /// Whether all recordings should be stored in an encrypted form. The default is <c>false</c>.
    /// </summary>
    public bool? EncryptionEnabled { get; init; }
}
