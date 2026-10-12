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
using TwilioSdk.Requests.FlexV1InteractionChannelParticipant;

namespace TwilioSdk.Api;

public sealed class FlexV1InteractionChannelParticipant
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal FlexV1InteractionChannelParticipant(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add a Participant to a Channel.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FlexV1InteractionInteractionChannelInteractionChannelParticipant"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add a Participant to a Channel.
    /// </remarks>
    public Task<FlexV1InteractionInteractionChannelInteractionChannelParticipant> CreateInteractionChannelParticipant(CreateInteractionChannelParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v1/Interactions/{InteractionSid}/Channels/{ChannelSid}/Participants"),
            [
                new TemplateParam("InteractionSid", request.InteractionSid),
                new TemplateParam("ChannelSid", request.ChannelSid),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Type", request.Type),
                new Param("MediaProperties", request.MediaProperties),
                new Param("RoutingProperties", request.RoutingProperties)),
            JsonResponse.Create<FlexV1InteractionInteractionChannelInteractionChannelParticipant>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List all Participants for a Channel.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListInteractionChannelParticipantResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all Participants for a Channel.
    /// </remarks>
    public Task<ListInteractionChannelParticipantResponse> ListInteractionChannelParticipant(ListInteractionChannelParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v1/Interactions/{InteractionSid}/Channels/{ChannelSid}/Participants"),
            [
                new TemplateParam("InteractionSid", request.InteractionSid),
                new TemplateParam("ChannelSid", request.ChannelSid),
            ],
            [
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListInteractionChannelParticipantResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an existing Channel Participant.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FlexV1InteractionInteractionChannelInteractionChannelParticipant"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing Channel Participant.
    /// </remarks>
    public Task<FlexV1InteractionInteractionChannelInteractionChannelParticipant> UpdateInteractionChannelParticipant(UpdateInteractionChannelParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v1/Interactions/{InteractionSid}/Channels/{ChannelSid}/Participants/{Sid}"),
            [
                new TemplateParam("InteractionSid", request.InteractionSid),
                new TemplateParam("ChannelSid", request.ChannelSid),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("Status", request.Status)),
            JsonResponse.Create<FlexV1InteractionInteractionChannelInteractionChannelParticipant>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
