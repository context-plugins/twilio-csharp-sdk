using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TwilioSdk.Core;
using TwilioSdk.Core.ErrorResponse;
using TwilioSdk.Core.Exceptions;
using TwilioSdk.Core.Models;
using TwilioSdk.Core.Request;
using TwilioSdk.Core.Response;
using TwilioSdk.Models;
using TwilioSdk.Requests.Api20100401Participant;

namespace TwilioSdk.Api;

public sealed class Api20100401Participant
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Api20100401Participant(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Conference participants
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountConferenceParticipant"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ApiV2010AccountConferenceParticipant> CreateParticipant(CreateParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Conferences/{ConferenceSid}/Participants.json"),
            [
                new TemplateParam("AccountSid", request.AccountSid),
                new TemplateParam("ConferenceSid", request.ConferenceSid),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("From", request.From),
                new Param("To", request.To),
                new Param("StatusCallback", request.StatusCallback),
                new Param("StatusCallbackMethod", request.StatusCallbackMethod),
                new Param("StatusCallbackEvent", request.StatusCallbackEvent),
                new Param("Label", request.Label),
                new Param("Timeout", request.Timeout),
                new Param("Record", request.Record),
                new Param("Muted", request.Muted),
                new Param("Beep", request.Beep),
                new Param("StartConferenceOnEnter", request.StartConferenceOnEnter),
                new Param("EndConferenceOnExit", request.EndConferenceOnExit),
                new Param("WaitUrl", request.WaitUrl),
                new Param("WaitMethod", request.WaitMethod),
                new Param("EarlyMedia", request.EarlyMedia),
                new Param("MaxParticipants", request.MaxParticipants),
                new Param("ConferenceRecord", request.ConferenceRecord),
                new Param("ConferenceTrim", request.ConferenceTrim),
                new Param("ConferenceStatusCallback", request.ConferenceStatusCallback),
                new Param("ConferenceStatusCallbackMethod", request.ConferenceStatusCallbackMethod),
                new Param("ConferenceStatusCallbackEvent", request.ConferenceStatusCallbackEvent),
                new Param("RecordingChannels", request.RecordingChannels),
                new Param("RecordingStatusCallback", request.RecordingStatusCallback),
                new Param("RecordingStatusCallbackMethod", request.RecordingStatusCallbackMethod),
                new Param("SipAuthUsername", request.SipAuthUsername),
                new Param("SipAuthPassword", request.SipAuthPassword),
                new Param("Region", request.Region),
                new Param("ConferenceRecordingStatusCallback", request.ConferenceRecordingStatusCallback),
                new Param("ConferenceRecordingStatusCallbackMethod", request.ConferenceRecordingStatusCallbackMethod),
                new Param("RecordingStatusCallbackEvent", request.RecordingStatusCallbackEvent),
                new Param("ConferenceRecordingStatusCallbackEvent", request.ConferenceRecordingStatusCallbackEvent),
                new Param("Coaching", request.Coaching),
                new Param("CallSidToCoach", request.CallSidToCoach),
                new Param("JitterBufferSize", request.JitterBufferSize),
                new Param("Byoc", request.Byoc),
                new Param("CallerId", request.CallerId),
                new Param("CallReason", request.CallReason),
                new Param("RecordingTrack", request.RecordingTrack),
                new Param("RecordingConfigurationId", request.RecordingConfigurationId),
                new Param("TimeLimit", request.TimeLimit),
                new Param("MachineDetection", request.MachineDetection),
                new Param("MachineDetectionTimeout", request.MachineDetectionTimeout),
                new Param("MachineDetectionSpeechThreshold", request.MachineDetectionSpeechThreshold),
                new Param("MachineDetectionSpeechEndThreshold", request.MachineDetectionSpeechEndThreshold),
                new Param("MachineDetectionSilenceTimeout", request.MachineDetectionSilenceTimeout),
                new Param("AmdStatusCallback", request.AmdStatusCallback),
                new Param("AmdStatusCallbackMethod", request.AmdStatusCallbackMethod),
                new Param("Trim", request.Trim),
                new Param("CallToken", request.CallToken),
                new Param("ClientNotificationUrl", request.ClientNotificationUrl),
                new Param("CallerDisplayName", request.CallerDisplayName)),
            JsonResponse.Create<ApiV2010AccountConferenceParticipant>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Kick a participant from a given conference
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Kick a participant from a given conference
    /// </remarks>
    public Task DeleteParticipant(DeleteParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/2010-04-01/Accounts/{AccountSid}/Conferences/{ConferenceSid}/Participants/{CallSid}.json"),
            [
                new TemplateParam("AccountSid", request.AccountSid),
                new TemplateParam("ConferenceSid", request.ConferenceSid),
                new TemplateParam("CallSid", request.CallSid),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fetch an instance of a participant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountConferenceParticipant"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch an instance of a participant
    /// </remarks>
    public Task<ApiV2010AccountConferenceParticipant> FetchParticipant(FetchParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/2010-04-01/Accounts/{AccountSid}/Conferences/{ConferenceSid}/Participants/{CallSid}.json"),
            [
                new TemplateParam("AccountSid", request.AccountSid),
                new TemplateParam("ConferenceSid", request.ConferenceSid),
                new TemplateParam("CallSid", request.CallSid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV2010AccountConferenceParticipant>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of participants belonging to the account used to make the request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListParticipantResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of participants belonging to the account used to make the request
    /// </remarks>
    public Task<ListParticipantResponse> ListParticipant(ListParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Conferences/{ConferenceSid}/Participants.json"),
            [
                new TemplateParam("AccountSid", request.AccountSid),
                new TemplateParam("ConferenceSid", request.ConferenceSid),
            ],
            [
                new Param("Muted", request.Muted),
                new Param("Hold", request.Hold),
                new Param("Coaching", request.Coaching),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListParticipantResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update the properties of the participant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountConferenceParticipant"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update the properties of the participant
    /// </remarks>
    public Task<ApiV2010AccountConferenceParticipant> UpdateParticipant(UpdateParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/2010-04-01/Accounts/{AccountSid}/Conferences/{ConferenceSid}/Participants/{CallSid}.json"),
            [
                new TemplateParam("AccountSid", request.AccountSid),
                new TemplateParam("ConferenceSid", request.ConferenceSid),
                new TemplateParam("CallSid", request.CallSid),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Muted", request.Muted),
                new Param("Hold", request.Hold),
                new Param("HoldUrl", request.HoldUrl),
                new Param("HoldMethod", request.HoldMethod),
                new Param("AnnounceUrl", request.AnnounceUrl),
                new Param("AnnounceMethod", request.AnnounceMethod),
                new Param("WaitUrl", request.WaitUrl),
                new Param("WaitMethod", request.WaitMethod),
                new Param("BeepOnExit", request.BeepOnExit),
                new Param("EndConferenceOnExit", request.EndConferenceOnExit),
                new Param("Coaching", request.Coaching),
                new Param("CallSidToCoach", request.CallSidToCoach)),
            JsonResponse.Create<ApiV2010AccountConferenceParticipant>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
