using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TwilioSdk.Core;
using TwilioSdk.Core.ErrorResponse;
using TwilioSdk.Core.Exceptions;
using TwilioSdk.Core.Extensions;
using TwilioSdk.Core.Models;
using TwilioSdk.Core.Request;
using TwilioSdk.Core.Response;
using TwilioSdk.Models;
using TwilioSdk.Requests.Api20100401Call;

namespace TwilioSdk.Api;

public sealed class Api20100401Call
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Api20100401Call(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new outgoing call to phones, SIP-enabled endpoints or Twilio Client connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountCall"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new outgoing call to phones, SIP-enabled endpoints or Twilio Client connections
    /// </remarks>
    public Task<ApiV2010AccountCall> CreateCall(CreateCallRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Calls.json"),
            [new TemplateParam("AccountSid", request.AccountSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("To", request.To),
                new Param("From", request.From),
                new Param("Method", request.Method),
                new Param("FallbackUrl", request.FallbackUrl),
                new Param("FallbackMethod", request.FallbackMethod),
                new Param("StatusCallback", request.StatusCallback),
                new Param("StatusCallbackEvent", request.StatusCallbackEvent),
                new Param("StatusCallbackMethod", request.StatusCallbackMethod),
                new Param("SendDigits", request.SendDigits),
                new Param("Timeout", request.Timeout),
                new Param("Record", request.Record),
                new Param("RecordingChannels", request.RecordingChannels),
                new Param("RecordingStatusCallback", request.RecordingStatusCallback),
                new Param("RecordingStatusCallbackMethod", request.RecordingStatusCallbackMethod),
                new Param("RecordingConfigurationId", request.RecordingConfigurationId),
                new Param("SipAuthUsername", request.SipAuthUsername),
                new Param("SipAuthPassword", request.SipAuthPassword),
                new Param("MachineDetection", request.MachineDetection),
                new Param("MachineDetectionTimeout", request.MachineDetectionTimeout),
                new Param("RecordingStatusCallbackEvent", request.RecordingStatusCallbackEvent),
                new Param("Trim", request.Trim),
                new Param("CallerId", request.CallerId),
                new Param("MachineDetectionSpeechThreshold", request.MachineDetectionSpeechThreshold),
                new Param("MachineDetectionSpeechEndThreshold", request.MachineDetectionSpeechEndThreshold),
                new Param("MachineDetectionSilenceTimeout", request.MachineDetectionSilenceTimeout),
                new Param("AsyncAmd", request.AsyncAmd),
                new Param("AsyncAmdStatusCallback", request.AsyncAmdStatusCallback),
                new Param("AsyncAmdStatusCallbackMethod", request.AsyncAmdStatusCallbackMethod),
                new Param("Byoc", request.Byoc),
                new Param("CallReason", request.CallReason),
                new Param("CallToken", request.CallToken),
                new Param("RecordingTrack", request.RecordingTrack),
                new Param("TimeLimit", request.TimeLimit),
                new Param("ClientNotificationUrl", request.ClientNotificationUrl),
                new Param("Url", request.Url),
                new Param("Twiml", request.Twiml),
                new Param("ApplicationSid", request.ApplicationSid)),
            JsonResponse.Create<ApiV2010AccountCall>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a Call record from your account. Once the record is deleted, it will no longer appear in the API and Account Portal logs.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a Call record from your account. Once the record is deleted, it will no longer appear in the API and Account Portal logs.
    /// </remarks>
    public Task DeleteCall(DeleteCallRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Calls/{Sid}.json"),
            [new TemplateParam("AccountSid", request.AccountSid), new TemplateParam("Sid", request.Sid)],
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
    /// Fetch the call specified by the provided Call SID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountCall"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch the call specified by the provided Call SID
    /// </remarks>
    public Task<ApiV2010AccountCall> FetchCall(FetchCallRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Calls/{Sid}.json"),
            [new TemplateParam("AccountSid", request.AccountSid), new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV2010AccountCall>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieves a collection of calls made to and from your account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCallResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a collection of calls made to and from your account
    /// </remarks>
    public Task<ListCallResponse> ListCall(ListCallRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Calls.json"),
            [new TemplateParam("AccountSid", request.AccountSid)],
            [
                new Param("To", request.To),
                new Param("From", request.From),
                new Param("ParentCallSid", request.ParentCallSid),
                new Param("Status", request.Status),
                new Param("StartTime", request.StartTime?.ToIso8601()),
                new Param("StartTime<", request.StartTimeQuery?.ToIso8601()),
                new Param("StartTime>", request.StartTimeQueryQuery?.ToIso8601()),
                new Param("EndTime", request.EndTime?.ToIso8601()),
                new Param("EndTime<", request.EndTimeQuery?.ToIso8601()),
                new Param("EndTime>", request.EndTimeQueryQuery?.ToIso8601()),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCallResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Initiates a call redirect or terminates a call
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountCall"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Initiates a call redirect or terminates a call
    /// </remarks>
    public Task<ApiV2010AccountCall> UpdateCall(UpdateCallRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Calls/{Sid}.json"),
            [new TemplateParam("AccountSid", request.AccountSid), new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Url", request.Url),
                new Param("Method", request.Method),
                new Param("Status", request.Status),
                new Param("FallbackUrl", request.FallbackUrl),
                new Param("FallbackMethod", request.FallbackMethod),
                new Param("StatusCallback", request.StatusCallback),
                new Param("StatusCallbackMethod", request.StatusCallbackMethod),
                new Param("Twiml", request.Twiml),
                new Param("TimeLimit", request.TimeLimit)),
            JsonResponse.Create<ApiV2010AccountCall>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
