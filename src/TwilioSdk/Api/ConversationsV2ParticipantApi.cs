using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TwilioSdk.Core;
using TwilioSdk.Core.Exceptions;
using TwilioSdk.Core.Models;
using TwilioSdk.Core.Request;
using TwilioSdk.Core.Response;
using TwilioSdk.Errors;
using TwilioSdk.Models;
using TwilioSdk.Requests.ConversationsV2ParticipantApi;

namespace TwilioSdk.Api;

/// <summary>
/// A participant represents an actor involved in a conversation. Conversation Orchestrator assigns each participant a type that identifies their role, such as customer, human agent, or AI agent.
/// </summary>
public sealed class ConversationsV2ParticipantApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConversationsV2ParticipantApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Participant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV2Participant"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateParticipantInConversationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a Participant.
    /// </remarks>
    public Task<ConversationsV2Participant> CreateParticipantInConversation(CreateParticipantInConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/Conversations/{ConversationSid}/Participants"),
            [new TemplateParam("ConversationSid", request.ConversationSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ConversationsV2Participant>(),
            CreateParticipantInConversationError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fetch Participant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV2Participant"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="FetchParticipant2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a Participant.
    /// </remarks>
    public Task<ConversationsV2Participant> FetchParticipant2(FetchParticipant2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/Conversations/{ConversationSid}/Participants/{Sid}"),
            [new TemplateParam("ConversationSid", request.ConversationSid), new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV2Participant>(),
            FetchParticipant2Error.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Participants
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V2ConversationsParticipantsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListParticipantByConversationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of Participants in a Conversation.
    /// </remarks>
    public Task<V2ConversationsParticipantsResponse> ListParticipantByConversation(ListParticipantByConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/Conversations/{ConversationSid}/Participants"),
            [new TemplateParam("ConversationSid", request.ConversationSid)],
            [new Param("pageSize", request.PageSize), new Param("pageToken", request.PageToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V2ConversationsParticipantsResponse>(),
            ListParticipantByConversationError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a Participant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV2Participant"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateParticipantInConversationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing Participant
    /// </remarks>
    public Task<ConversationsV2Participant> UpdateParticipantInConversation(UpdateParticipantInConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/Conversations/{ConversationSid}/Participants/{Sid}"),
            [new TemplateParam("ConversationSid", request.ConversationSid), new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ConversationsV2Participant>(),
            UpdateParticipantInConversationError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
