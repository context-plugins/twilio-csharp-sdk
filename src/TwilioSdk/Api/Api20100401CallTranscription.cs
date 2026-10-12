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
using TwilioSdk.Requests.Api20100401CallTranscription;

namespace TwilioSdk.Api;

public sealed class Api20100401CallTranscription
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Api20100401CallTranscription(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a Transcription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountCallRealtimeTranscription"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a Transcription
    /// </remarks>
    public Task<ApiV2010AccountCallRealtimeTranscription> CreateRealtimeTranscription(CreateRealtimeTranscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Calls/{CallSid}/Transcriptions.json"),
            [new TemplateParam("AccountSid", request.AccountSid), new TemplateParam("CallSid", request.CallSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Name", request.Name),
                new Param("Track", request.Track),
                new Param("StatusCallbackUrl", request.StatusCallbackUrl),
                new Param("StatusCallbackMethod", request.StatusCallbackMethod),
                new Param("InboundTrackLabel", request.InboundTrackLabel),
                new Param("OutboundTrackLabel", request.OutboundTrackLabel),
                new Param("PartialResults", request.PartialResults),
                new Param("LanguageCode", request.LanguageCode),
                new Param("TranscriptionEngine", request.TranscriptionEngine),
                new Param("ProfanityFilter", request.ProfanityFilter),
                new Param("SpeechModel", request.SpeechModel),
                new Param("Hints", request.Hints),
                new Param("EnableAutomaticPunctuation", request.EnableAutomaticPunctuation),
                new Param("IntelligenceService", request.IntelligenceService),
                new Param("ConversationConfiguration", request.ConversationConfiguration),
                new Param("ConversationId", request.ConversationId),
                new Param("TranscriptionConfigurationId", request.TranscriptionConfigurationId),
                new Param("EnableProviderData", request.EnableProviderData)),
            JsonResponse.Create<ApiV2010AccountCallRealtimeTranscription>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop a Transcription using either the SID of the Transcription resource or the <c>name</c> used when creating the resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountCallRealtimeTranscription"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stop a Transcription using either the SID of the Transcription resource or the <c>name</c> used when creating the resource
    /// </remarks>
    public Task<ApiV2010AccountCallRealtimeTranscription> UpdateRealtimeTranscription(UpdateRealtimeTranscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Calls/{CallSid}/Transcriptions/{Sid}.json"),
            [
                new TemplateParam("AccountSid", request.AccountSid),
                new TemplateParam("CallSid", request.CallSid),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("Status", request.Status)),
            JsonResponse.Create<ApiV2010AccountCallRealtimeTranscription>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
