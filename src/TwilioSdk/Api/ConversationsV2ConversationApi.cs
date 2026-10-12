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
using TwilioSdk.Requests.ConversationsV2ConversationApi;

namespace TwilioSdk.Api;

/// <summary>
/// A conversation is a record of interactions between participants. It's the container for all communications that occur during an interaction, including voice calls, SMS messages, and other supported channels.
/// </summary>
public sealed class ConversationsV2ConversationApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConversationsV2ConversationApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new Conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV2Conversation"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConversationWithConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new conversation
    /// </remarks>
    public Task<ConversationsV2Conversation> CreateConversationWithConfig(CreateConversationWithConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/Conversations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ConversationsV2Conversation>(),
            CreateConversationWithConfigError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a Conversation (async)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV2OperationAccepted"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConversationAsyncError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Asynchronously delete a conversation and all associated data.
    /// Returns 202 Accepted with an Operation-Id for status tracking via GET /v2/ControlPlane/Operations/{operationId}.
    /// </remarks>
    public Task<ConversationsV2OperationAccepted> DeleteConversationAsync(DeleteConversationAsyncRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/Conversations/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV2OperationAccepted>(),
            DeleteConversationAsyncError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fetch Conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV2Conversation"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="FetchConversation2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a Conversation.
    /// </remarks>
    public Task<ConversationsV2Conversation> FetchConversation2(FetchConversation2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/Conversations/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV2Conversation>(),
            FetchConversation2Error.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Conversations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V2ConversationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConversationByAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of Conversations.
    /// </remarks>
    public Task<V2ConversationsResponse> ListConversationByAccount(ListConversationByAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/Conversations"),
            [],
            [
                new Param("status", request.Status),
                new Param("channelId", request.ChannelId),
                new Param("pageSize", request.PageSize),
                new Param("pageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V2ConversationsResponse>(),
            ListConversationByAccountError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Partially Update a Conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV2Conversation"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchConversationByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Partially update the details of an existing Conversation.
    /// </remarks>
    public Task<ConversationsV2Conversation> PatchConversationById(PatchConversationByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/Conversations/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ConversationsV2Conversation>(),
            PatchConversationByIdError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a Conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV2Conversation"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateConversationByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing conversation
    /// </remarks>
    public Task<ConversationsV2Conversation> UpdateConversationById(UpdateConversationByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/Conversations/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ConversationsV2Conversation>(),
            UpdateConversationByIdError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
