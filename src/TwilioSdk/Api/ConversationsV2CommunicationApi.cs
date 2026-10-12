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
using TwilioSdk.Requests.ConversationsV2CommunicationApi;

namespace TwilioSdk.Api;

/// <summary>
/// A communication is the smallest unit of interaction within a conversation. Each communication represents a single event—such as an SMS message or a voice utterance.
/// </summary>
public sealed class ConversationsV2CommunicationApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConversationsV2CommunicationApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Communication
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV2Communication"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCommunicationInConversationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a Communication.
    /// </remarks>
    public Task<ConversationsV2Communication> CreateCommunicationInConversation(CreateCommunicationInConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/Conversations/{ConversationSid}/Communications"),
            [new TemplateParam("ConversationSid", request.ConversationSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ConversationsV2Communication>(),
            CreateCommunicationInConversationError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fetch Communication
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV2Communication"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="FetchCommunicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a Communication.
    /// </remarks>
    public Task<ConversationsV2Communication> FetchCommunication(FetchCommunicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/Conversations/{ConversationSid}/Communications/{Sid}"),
            [new TemplateParam("ConversationSid", request.ConversationSid), new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV2Communication>(),
            FetchCommunicationError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Communications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V2ConversationsCommunicationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCommunicationByConversationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of Communications in a Conversation.
    /// </remarks>
    public Task<V2ConversationsCommunicationsResponse> ListCommunicationByConversation(ListCommunicationByConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/Conversations/{ConversationSid}/Communications"),
            [new TemplateParam("ConversationSid", request.ConversationSid)],
            [
                new Param("channelId", request.ChannelId),
                new Param("pageSize", request.PageSize),
                new Param("pageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V2ConversationsCommunicationsResponse>(),
            ListCommunicationByConversationError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
