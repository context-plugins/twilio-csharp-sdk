using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1DestinationAlphaSender;

/// <summary>
/// The inputs of the CreateDestinationAlphaSender operation.
/// </summary>
public sealed record CreateDestinationAlphaSenderRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/chat/rest/service-resource">Service</see> to create the resource under.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The Alphanumeric Sender ID string. Can be up to 11 characters long. Valid characters are A-Z, a-z, 0-9, space, hyphen <c>-</c>, plus <c>+</c>, underscore <c>_</c> and ampersand <c>&amp;</c>. This value cannot contain only numbers.
    /// </summary>
    public required string AlphaSender { get; init; }

    /// <summary>
    /// The Optional Two Character ISO Country Code the Alphanumeric Sender ID will be used for. If the IsoCountryCode is not provided, a default Alpha Sender will be created that can be used across all countries.
    /// </summary>
    public string? IsoCountryCode { get; init; }
}
