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
using TwilioSdk.Requests.ConversationsV1ConversationApi;

namespace TwilioSdk.Api;

public sealed class ConversationsV1ConversationApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConversationsV1ConversationApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new conversation in your account's default service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1Conversation"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new conversation in your account's default service
    /// </remarks>
    public Task<ConversationsV1Conversation> CreateConversation(CreateConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations"),
            [],
            [],
            [
                new HeaderParam("X-Twilio-Webhook-Enabled", request.XTwilioWebhookEnabled),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("FriendlyName", request.FriendlyName),
                new Param("UniqueName", request.UniqueName),
                new Param("DateCreated", request.DateCreated),
                new Param("DateUpdated", request.DateUpdated),
                new Param("MessagingServiceSid", request.MessagingServiceSid),
                new Param("Attributes", request.Attributes),
                new Param("State", request.State),
                new Param("Timers.Inactive", request.TimersInactive),
                new Param("Timers.Closed", request.TimersClosed),
                new Param("Bindings.Email.Address", request.BindingsEmailAddress),
                new Param("Bindings.Email.Name", request.BindingsEmailName)),
            JsonResponse.Create<ConversationsV1Conversation>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new conversation in your service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConversation"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new conversation in your service
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConversation> CreateServiceConversation(CreateServiceConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations"),
            [new TemplateParam("ChatServiceSid", request.ChatServiceSid)],
            [],
            [
                new HeaderParam("X-Twilio-Webhook-Enabled", request.XTwilioWebhookEnabled),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("FriendlyName", request.FriendlyName),
                new Param("UniqueName", request.UniqueName),
                new Param("Attributes", request.Attributes),
                new Param("MessagingServiceSid", request.MessagingServiceSid),
                new Param("DateCreated", request.DateCreated),
                new Param("DateUpdated", request.DateUpdated),
                new Param("State", request.State),
                new Param("Timers.Inactive", request.TimersInactive),
                new Param("Timers.Closed", request.TimersClosed),
                new Param("Bindings.Email.Address", request.BindingsEmailAddress),
                new Param("Bindings.Email.Name", request.BindingsEmailName)),
            JsonResponse.Create<ConversationsV1ServiceServiceConversation>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove a conversation from your account's default service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove a conversation from your account's default service
    /// </remarks>
    public Task DeleteConversation(DeleteConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [
                new HeaderParam("X-Twilio-Webhook-Enabled", request.XTwilioWebhookEnabled),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove a conversation from your service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove a conversation from your service
    /// </remarks>
    public Task DeleteServiceConversation(DeleteServiceConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{Sid}"),
            [new TemplateParam("ChatServiceSid", request.ChatServiceSid), new TemplateParam("Sid", request.Sid)],
            [],
            [
                new HeaderParam("X-Twilio-Webhook-Enabled", request.XTwilioWebhookEnabled),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fetch a conversation from your account's default service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1Conversation"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch a conversation from your account's default service
    /// </remarks>
    public Task<ConversationsV1Conversation> FetchConversation(FetchConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV1Conversation>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fetch a conversation from your service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConversation"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch a conversation from your service
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConversation> FetchServiceConversation(FetchServiceConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{Sid}"),
            [new TemplateParam("ChatServiceSid", request.ChatServiceSid), new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV1ServiceServiceConversation>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of conversations in your account's default service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConversationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of conversations in your account's default service
    /// </remarks>
    public Task<ListConversationResponse> ListConversation(ListConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations"),
            [],
            [
                new Param("StartDate", request.StartDate),
                new Param("EndDate", request.EndDate),
                new Param("State", request.State),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConversationResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of conversations in your service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListServiceConversationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of conversations in your service
    /// </remarks>
    public Task<ListServiceConversationResponse> ListServiceConversation(ListServiceConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations"),
            [new TemplateParam("ChatServiceSid", request.ChatServiceSid)],
            [
                new Param("StartDate", request.StartDate),
                new Param("EndDate", request.EndDate),
                new Param("State", request.State),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListServiceConversationResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an existing conversation in your account's default service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1Conversation"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing conversation in your account's default service
    /// </remarks>
    public Task<ConversationsV1Conversation> UpdateConversation(UpdateConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [
                new HeaderParam("X-Twilio-Webhook-Enabled", request.XTwilioWebhookEnabled),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("FriendlyName", request.FriendlyName),
                new Param("DateCreated", request.DateCreated),
                new Param("DateUpdated", request.DateUpdated),
                new Param("Attributes", request.Attributes),
                new Param("MessagingServiceSid", request.MessagingServiceSid),
                new Param("State", request.State),
                new Param("Timers.Inactive", request.TimersInactive),
                new Param("Timers.Closed", request.TimersClosed),
                new Param("UniqueName", request.UniqueName),
                new Param("Bindings.Email.Address", request.BindingsEmailAddress),
                new Param("Bindings.Email.Name", request.BindingsEmailName)),
            JsonResponse.Create<ConversationsV1Conversation>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an existing conversation in your service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConversation"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing conversation in your service
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConversation> UpdateServiceConversation(UpdateServiceConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{Sid}"),
            [new TemplateParam("ChatServiceSid", request.ChatServiceSid), new TemplateParam("Sid", request.Sid)],
            [],
            [
                new HeaderParam("X-Twilio-Webhook-Enabled", request.XTwilioWebhookEnabled),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("FriendlyName", request.FriendlyName),
                new Param("DateCreated", request.DateCreated),
                new Param("DateUpdated", request.DateUpdated),
                new Param("Attributes", request.Attributes),
                new Param("MessagingServiceSid", request.MessagingServiceSid),
                new Param("State", request.State),
                new Param("Timers.Inactive", request.TimersInactive),
                new Param("Timers.Closed", request.TimersClosed),
                new Param("UniqueName", request.UniqueName),
                new Param("Bindings.Email.Address", request.BindingsEmailAddress),
                new Param("Bindings.Email.Name", request.BindingsEmailName)),
            JsonResponse.Create<ConversationsV1ServiceServiceConversation>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
