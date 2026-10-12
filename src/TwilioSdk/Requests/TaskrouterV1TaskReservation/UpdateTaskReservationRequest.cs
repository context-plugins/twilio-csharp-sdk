using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.TaskrouterV1TaskReservation;

/// <summary>
/// The inputs of the UpdateTaskReservation operation.
/// </summary>
public sealed record UpdateTaskReservationRequest
{
    /// <summary>
    /// The SID of the Workspace with the TaskReservation resources to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the reserved Task resource with the TaskReservation resources to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WT[0-9a-fA-F]{32}$")]
    public required string TaskSid { get; init; }

    /// <summary>
    /// The SID of the TaskReservation resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WR[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The If-Match HTTP request header
    /// </summary>
    public string? IfMatch { get; init; }

    /// <summary>
    /// The current status of the reservation. Can be: <c>pending</c>, <c>accepted</c>, <c>rejected</c>, or <c>timeout</c>.
    /// </summary>
    public TaskReservationEnumStatus? ReservationStatus { get; init; }

    /// <summary>
    /// The new worker activity SID if rejecting a reservation.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WA[0-9a-fA-F]{32}$")]
    public string? WorkerActivitySid { get; init; }

    /// <summary>
    /// The assignment instruction for reservation.
    /// </summary>
    public string? Instruction { get; init; }

    /// <summary>
    /// The SID of the Activity resource to start after executing a Dequeue instruction.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WA[0-9a-fA-F]{32}$")]
    public string? DequeuePostWorkActivitySid { get; init; }

    /// <summary>
    /// The Caller ID of the call to the worker when executing a Dequeue instruction.
    /// </summary>
    public string? DequeueFrom { get; init; }

    /// <summary>
    /// Whether to record both legs of a call when executing a Dequeue instruction or which leg to record.
    /// </summary>
    public string? DequeueRecord { get; init; }

    /// <summary>
    /// Timeout for call when executing a Dequeue instruction.
    /// </summary>
    public int? DequeueTimeout { get; init; }

    /// <summary>
    /// The Contact URI of the worker when executing a Dequeue instruction. Can be the URI of the Twilio Client, the SIP URI for Programmable SIP, or the <see href="https://www.twilio.com/docs/glossary/what-e164">E.164</see> formatted phone number, depending on the destination.
    /// </summary>
    public string? DequeueTo { get; init; }

    /// <summary>
    /// The Callback URL for completed call event when executing a Dequeue instruction.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? DequeueStatusCallbackUrl { get; init; }

    /// <summary>
    /// The Caller ID of the outbound call when executing a Call instruction.
    /// </summary>
    public string? CallFrom { get; init; }

    /// <summary>
    /// Whether to record both legs of a call when executing a Call instruction or which leg to record.
    /// </summary>
    public string? CallRecord { get; init; }

    /// <summary>
    /// Timeout for call when executing a Call instruction.
    /// </summary>
    public int? CallTimeout { get; init; }

    /// <summary>
    /// The Contact URI of the worker when executing a Call instruction.  Can be the URI of the Twilio Client, the SIP URI for Programmable SIP, or the <see href="https://www.twilio.com/docs/glossary/what-e164">E.164</see> formatted phone number, depending on the destination.
    /// </summary>
    public string? CallTo { get; init; }

    /// <summary>
    /// TwiML URI executed on answering the worker's leg as a result of the Call instruction.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? CallUrl { get; init; }

    /// <summary>
    /// The URL to call  for the completed call event when executing a Call instruction.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? CallStatusCallbackUrl { get; init; }

    /// <summary>
    /// Whether to accept a reservation when executing a Call instruction.
    /// </summary>
    public bool? CallAccept { get; init; }

    /// <summary>
    /// The Call SID of the call parked in the queue when executing a Redirect instruction.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public string? RedirectCallSid { get; init; }

    /// <summary>
    /// Whether the reservation should be accepted when executing a Redirect instruction.
    /// </summary>
    public bool? RedirectAccept { get; init; }

    /// <summary>
    /// TwiML URI to redirect the call to when executing the Redirect instruction.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? RedirectUrl { get; init; }

    /// <summary>
    /// The Contact URI of the worker when executing a Conference instruction. Can be the URI of the Twilio Client, the SIP URI for Programmable SIP, or the <see href="https://www.twilio.com/docs/glossary/what-e164">E.164</see> formatted phone number, depending on the destination.
    /// </summary>
    public string? To { get; init; }

    /// <summary>
    /// The Caller ID of the call to the worker when executing a Conference instruction.
    /// </summary>
    public string? From { get; init; }

    /// <summary>
    /// The URL we should call using the <c>status_callback_method</c> to send status information to your application.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>status_callback</c>. Can be: <c>POST</c> or <c>GET</c> and the default is <c>POST</c>.
    /// </summary>
    public AmdStatusCallbackMethod? StatusCallbackMethod { get; init; }

    /// <summary>
    /// The call progress events that we will send to <c>status_callback</c>. Can be: <c>initiated</c>, <c>ringing</c>, <c>answered</c>, or <c>completed</c>.
    /// </summary>
    public IReadOnlyList<CallEnumEvent>? StatusCallbackEvent { get; init; }

    /// <summary>
    /// Timeout for call when executing a Conference instruction.
    /// </summary>
    public int? Timeout { get; init; }

    /// <summary>
    /// Whether to record the participant and their conferences, including the time between conferences. The default is <c>false</c>.
    /// </summary>
    public bool? Record { get; init; }

    /// <summary>
    /// Whether the agent is muted in the conference. The default is <c>false</c>.
    /// </summary>
    public bool? Muted { get; init; }

    /// <summary>
    /// Whether to play a notification beep when the participant joins or when to play a beep. Can be: <c>true</c>, <c>false</c>, <c>onEnter</c>, or <c>onExit</c>. The default value is <c>true</c>.
    /// </summary>
    public string? Beep { get; init; }

    /// <summary>
    /// Whether to start the conference when the participant joins, if it has not already started. The default is <c>true</c>. If <c>false</c> and the conference has not started, the participant is muted and hears background music until another participant starts the conference.
    /// </summary>
    public bool? StartConferenceOnEnter { get; init; }

    /// <summary>
    /// Whether to end the conference when the agent leaves.
    /// </summary>
    public bool? EndConferenceOnExit { get; init; }

    /// <summary>
    /// The URL we should call using the <c>wait_method</c> for the music to play while participants are waiting for the conference to start. The default value is the URL of our standard hold music. <see href="https://www.twilio.com/labs/twimlets/holdmusic">Learn more about hold music</see>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? WaitUrl { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>wait_url</c>. Can be <c>GET</c> or <c>POST</c> and the default is <c>POST</c>. When using a static audio file, this should be <c>GET</c> so that we can cache the file.
    /// </summary>
    public AmdStatusCallbackMethod? WaitMethod { get; init; }

    /// <summary>
    /// Whether to allow an agent to hear the state of the outbound call, including ringing or disconnect messages. The default is <c>true</c>.
    /// </summary>
    public bool? EarlyMedia { get; init; }

    /// <summary>
    /// The maximum number of participants in the conference. Can be a positive integer from <c>2</c> to <c>250</c>. The default value is <c>250</c>.
    /// </summary>
    public int? MaxParticipants { get; init; }

    /// <summary>
    /// The URL we should call using the <c>conference_status_callback_method</c> when the conference events in <c>conference_status_callback_event</c> occur. Only the value set by the first participant to join the conference is used. Subsequent <c>conference_status_callback</c> values are ignored.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? ConferenceStatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>conference_status_callback</c>. Can be: <c>GET</c> or <c>POST</c> and defaults to <c>POST</c>.
    /// </summary>
    public AmdStatusCallbackMethod? ConferenceStatusCallbackMethod { get; init; }

    /// <summary>
    /// The conference status events that we will send to <c>conference_status_callback</c>. Can be: <c>start</c>, <c>end</c>, <c>join</c>, <c>leave</c>, <c>mute</c>, <c>hold</c>, <c>speaker</c>.
    /// </summary>
    public IReadOnlyList<TaskReservationEnumConferenceEvent>? ConferenceStatusCallbackEvent { get; init; }

    /// <summary>
    /// Whether to record the conference the participant is joining or when to record the conference. Can be: <c>true</c>, <c>false</c>, <c>record-from-start</c>, and <c>do-not-record</c>. The default value is <c>false</c>.
    /// </summary>
    public string? ConferenceRecord { get; init; }

    /// <summary>
    /// How to trim the leading and trailing silence from your recorded conference audio files. Can be: <c>trim-silence</c> or <c>do-not-trim</c> and defaults to <c>trim-silence</c>.
    /// </summary>
    public string? ConferenceTrim { get; init; }

    /// <summary>
    /// The recording channels for the final recording. Can be: <c>mono</c> or <c>dual</c> and the default is <c>mono</c>.
    /// </summary>
    public string? RecordingChannels { get; init; }

    /// <summary>
    /// The URL that we should call using the <c>recording_status_callback_method</c> when the recording status changes.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? RecordingStatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use when we call <c>recording_status_callback</c>. Can be: <c>GET</c> or <c>POST</c> and defaults to <c>POST</c>.
    /// </summary>
    public AmdStatusCallbackMethod? RecordingStatusCallbackMethod { get; init; }

    /// <summary>
    /// The URL we should call using the <c>conference_recording_status_callback_method</c> when the conference recording is available.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? ConferenceRecordingStatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>conference_recording_status_callback</c>. Can be: <c>GET</c> or <c>POST</c> and defaults to <c>POST</c>.
    /// </summary>
    public AmdStatusCallbackMethod? ConferenceRecordingStatusCallbackMethod { get; init; }

    /// <summary>
    /// The <see href="https://support.twilio.com/hc/en-us/articles/223132167-How-global-low-latency-routing-and-region-selection-work-for-conferences-and-Client-calls">region</see> where we should mix the recorded audio. Can be:<c>us1</c>, <c>us2</c>, <c>ie1</c>, <c>de1</c>, <c>sg1</c>, <c>br1</c>, <c>au1</c>, or <c>jp1</c>.
    /// </summary>
    public string? Region { get; init; }

    /// <summary>
    /// The SIP username used for authentication.
    /// </summary>
    public string? SipAuthUsername { get; init; }

    /// <summary>
    /// The SIP password for authentication.
    /// </summary>
    public string? SipAuthPassword { get; init; }

    /// <summary>
    /// The Call progress events sent via webhooks as a result of a Dequeue instruction.
    /// </summary>
    public IReadOnlyList<string>? DequeueStatusCallbackEvent { get; init; }

    /// <summary>
    /// The new worker activity SID after executing a Conference instruction.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WA[0-9a-fA-F]{32}$")]
    public string? PostWorkActivitySid { get; init; }

    public TaskReservationEnumSupervisorMode? SupervisorMode { get; init; }

    /// <summary>
    /// The Supervisor SID/URI when executing the Supervise instruction.
    /// </summary>
    public string? Supervisor { get; init; }

    /// <summary>
    /// Whether to end the conference when the customer leaves.
    /// </summary>
    public bool? EndConferenceOnCustomerExit { get; init; }

    /// <summary>
    /// Whether to play a notification beep when the customer joins.
    /// </summary>
    public bool? BeepOnCustomerEntrance { get; init; }

    /// <summary>
    /// The jitter buffer size for conference. Can be: <c>small</c>, <c>medium</c>, <c>large</c>, <c>off</c>.
    /// </summary>
    public string? JitterBufferSize { get; init; }
}
