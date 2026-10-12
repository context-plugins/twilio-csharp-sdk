using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.MessagingV1UsAppToPerson;

/// <summary>
/// The inputs of the UpdateUsAppToPerson operation.
/// </summary>
public sealed record UpdateUsAppToPersonRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/messaging/services/api">Messaging Service</see> to update the resource from.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string MessagingServiceSid { get; init; }

    /// <summary>
    /// The SID of the US A2P Compliance resource to update <c>QE2c6890da8086d771620e9b13fadeba0b</c>.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^QE[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The version of the Messaging API to use for this request
    /// </summary>
    public string? XTwilioApiVersion { get; init; }

    /// <summary>
    /// Indicates that this SMS campaign will send messages that contain links.
    /// </summary>
    public required bool HasEmbeddedLinks { get; init; }

    /// <summary>
    /// Indicates that this SMS campaign will send messages that contain phone numbers.
    /// </summary>
    public required bool HasEmbeddedPhone { get; init; }

    /// <summary>
    /// An array of sample message strings, min two and max five. Min length for each sample: 20 chars. Max length for each sample: 1024 chars.
    /// </summary>
    public required IReadOnlyList<string> MessageSamples { get; init; }

    /// <summary>
    /// Required for all Campaigns. Details around how a consumer opts-in to their campaign, therefore giving consent to receive their messages. If multiple opt-in methods can be used for the same campaign, they must all be listed. 40 character minimum. 2048 character maximum.
    /// </summary>
    public required string MessageFlow { get; init; }

    /// <summary>
    /// A short description of what this SMS campaign does. Min length: 40 characters. Max length: 4096 characters.
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    /// A boolean that specifies whether campaign requires age gate for federally legal content.
    /// </summary>
    public required bool AgeGated { get; init; }

    /// <summary>
    /// A boolean that specifies whether campaign allows direct lending or not.
    /// </summary>
    public required bool DirectLending { get; init; }

    /// <summary>
    /// The URL of the privacy policy for the campaign.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? PrivacyPolicyUrl { get; init; }

    /// <summary>
    /// The URL of the terms and conditions for the campaign.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? TermsAndConditionsUrl { get; init; }
}
