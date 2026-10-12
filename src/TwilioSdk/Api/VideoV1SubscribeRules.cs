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
using TwilioSdk.Requests.VideoV1SubscribeRules;

namespace TwilioSdk.Api;

public sealed class VideoV1SubscribeRules
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal VideoV1SubscribeRules(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Returns a list of Subscribe Rules for the Participant.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="VideoV1RoomRoomParticipantRoomParticipantSubscribeRule"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of Subscribe Rules for the Participant.
    /// </remarks>
    public Task<VideoV1RoomRoomParticipantRoomParticipantSubscribeRule> FetchRoomParticipantSubscribeRule(FetchRoomParticipantSubscribeRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default6("/v1/Rooms/{RoomSid}/Participants/{ParticipantSid}/SubscribeRules"),
            [
                new TemplateParam("RoomSid", request.RoomSid),
                new TemplateParam("ParticipantSid", request.ParticipantSid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<VideoV1RoomRoomParticipantRoomParticipantSubscribeRule>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update the Subscribe Rules for the Participant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="VideoV1RoomRoomParticipantRoomParticipantSubscribeRule"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update the Subscribe Rules for the Participant
    /// </remarks>
    public Task<VideoV1RoomRoomParticipantRoomParticipantSubscribeRule> UpdateRoomParticipantSubscribeRule(UpdateRoomParticipantSubscribeRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default6("/v1/Rooms/{RoomSid}/Participants/{ParticipantSid}/SubscribeRules"),
            [
                new TemplateParam("RoomSid", request.RoomSid),
                new TemplateParam("ParticipantSid", request.ParticipantSid),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("Rules", request.Rules)),
            JsonResponse.Create<VideoV1RoomRoomParticipantRoomParticipantSubscribeRule>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
