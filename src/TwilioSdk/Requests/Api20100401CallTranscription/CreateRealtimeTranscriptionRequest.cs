using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401CallTranscription;

/// <summary>
/// The inputs of the CreateRealtimeTranscription operation.
/// </summary>
public sealed record CreateRealtimeTranscriptionRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created this Transcription resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/voice/api/call-resource">Call</see> the Transcription resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }

    /// <summary>
    /// The user-specified name of this Transcription, if one was given when the Transcription was created. This may be used to stop the Transcription.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// One of <c>inbound_track</c>, <c>outbound_track</c>, <c>both_tracks</c>.
    /// </summary>
    public RealtimeTranscriptionEnumTrack? Track { get; init; }

    /// <summary>
    /// Absolute URL of the status callback.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallbackUrl { get; init; }

    /// <summary>
    /// The http method for the status_callback (one of GET, POST).
    /// </summary>
    public StatusCallbackMethod17? StatusCallbackMethod { get; init; }

    /// <summary>
    /// Friendly name given to the Inbound Track
    /// </summary>
    public string? InboundTrackLabel { get; init; }

    /// <summary>
    /// Friendly name given to the Outbound Track
    /// </summary>
    public string? OutboundTrackLabel { get; init; }

    /// <summary>
    /// Indicates if partial results are going to be sent to the customer
    /// </summary>
    public bool? PartialResults { get; init; }

    /// <summary>
    /// Language code used by the transcription engine, specified in <see href="https://www.rfc-editor.org/rfc/bcp/bcp47.txt">BCP-47</see> format
    /// </summary>
    public string? LanguageCode { get; init; }

    /// <summary>
    /// Definition of the transcription engine to be used, among those supported by Twilio
    /// </summary>
    public string? TranscriptionEngine { get; init; }

    /// <summary>
    /// indicates if the server will attempt to filter out profanities, replacing all but the initial character in each filtered word with asterisks
    /// </summary>
    public bool? ProfanityFilter { get; init; }

    /// <summary>
    /// Recognition model used by the transcription engine, among those supported by the provider
    /// </summary>
    public string? SpeechModel { get; init; }

    /// <summary>
    /// A Phrase contains words and phrase "hints" so that the speech recognition engine is more likely to recognize them.
    /// </summary>
    public string? Hints { get; init; }

    /// <summary>
    /// The provider will add punctuation to recognition result
    /// </summary>
    public bool? EnableAutomaticPunctuation { get; init; }

    /// <summary>
    /// The SID or unique name of the <see href="https://www.twilio.com/docs/conversational-intelligence/api/service-resource">Intelligence Service</see> for persisting transcripts and running post-call Language Operators
    /// </summary>
    public string? IntelligenceService { get; init; }

    /// <summary>
    /// The ID of the Conversations Configuration for customizing conversation behavior in Intelligence Service
    /// </summary>
    public string? ConversationConfiguration { get; init; }

    /// <summary>
    /// The ID of the Conversation for associating this Transcription with an existing Conversation in Intelligence Service
    /// </summary>
    public string? ConversationId { get; init; }

    /// <summary>
    /// The ID of the RealTimeTranscription Configuration for configuring all the non-default behaviors in one go.
    /// </summary>
    public string? TranscriptionConfigurationId { get; init; }

    /// <summary>
    /// Whether the callback includes raw provider data.
    /// </summary>
    public bool? EnableProviderData { get; init; }
}
