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
using TwilioSdk.Requests.ConversationsV1Participant;

namespace TwilioSdk.Api;

public sealed class ConversationsV1Participant
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConversationsV1Participant(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add a new participant to the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ConversationConversationParticipant"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add a new participant to the conversation
    /// </remarks>
    public Task<ConversationsV1ConversationConversationParticipant> CreateConversationParticipant(CreateConversationParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{ConversationSid}/Participants"),
            [new TemplateParam("ConversationSid", request.ConversationSid)],
            [],
            [
                new HeaderParam("X-Twilio-Webhook-Enabled", request.XTwilioWebhookEnabled),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Identity", request.Identity),
                new Param("MessagingBinding.Address", request.MessagingBindingAddress),
                new Param("MessagingBinding.ProxyAddress", request.MessagingBindingProxyAddress),
                new Param("DateCreated", request.DateCreated),
                new Param("DateUpdated", request.DateUpdated),
                new Param("Attributes", request.Attributes),
                new Param("MessagingBinding.ProjectedAddress", request.MessagingBindingProjectedAddress),
                new Param("RoleSid", request.RoleSid)),
            JsonResponse.Create<ConversationsV1ConversationConversationParticipant>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add a new participant to the conversation in a specific service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConversationServiceConversationParticipant"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add a new participant to the conversation in a specific service
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConversationServiceConversationParticipant> CreateServiceConversationParticipant(CreateServiceConversationParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{ConversationSid}/Participants"),
            [
                new TemplateParam("ChatServiceSid", request.ChatServiceSid),
                new TemplateParam("ConversationSid", request.ConversationSid),
            ],
            [],
            [
                new HeaderParam("X-Twilio-Webhook-Enabled", request.XTwilioWebhookEnabled),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Identity", request.Identity),
                new Param("MessagingBinding.Address", request.MessagingBindingAddress),
                new Param("MessagingBinding.ProxyAddress", request.MessagingBindingProxyAddress),
                new Param("DateCreated", request.DateCreated),
                new Param("DateUpdated", request.DateUpdated),
                new Param("Attributes", request.Attributes),
                new Param("MessagingBinding.ProjectedAddress", request.MessagingBindingProjectedAddress),
                new Param("RoleSid", request.RoleSid)),
            JsonResponse.Create<ConversationsV1ServiceServiceConversationServiceConversationParticipant>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove a participant from the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove a participant from the conversation
    /// </remarks>
    public Task DeleteConversationParticipant(DeleteConversationParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{ConversationSid}/Participants/{Sid}"),
            [new TemplateParam("ConversationSid", request.ConversationSid), new TemplateParam("Sid", request.Sid)],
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
    /// Remove a participant from the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove a participant from the conversation
    /// </remarks>
    public Task DeleteServiceConversationParticipant(DeleteServiceConversationParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{ConversationSid}/Participants/{Sid}"),
            [
                new TemplateParam("ChatServiceSid", request.ChatServiceSid),
                new TemplateParam("ConversationSid", request.ConversationSid),
                new TemplateParam("Sid", request.Sid),
            ],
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
    /// Fetch a participant of the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ConversationConversationParticipant"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch a participant of the conversation
    /// </remarks>
    public Task<ConversationsV1ConversationConversationParticipant> FetchConversationParticipant(FetchConversationParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{ConversationSid}/Participants/{Sid}"),
            [new TemplateParam("ConversationSid", request.ConversationSid), new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV1ConversationConversationParticipant>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fetch a participant of the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConversationServiceConversationParticipant"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch a participant of the conversation
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConversationServiceConversationParticipant> FetchServiceConversationParticipant(FetchServiceConversationParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{ConversationSid}/Participants/{Sid}"),
            [
                new TemplateParam("ChatServiceSid", request.ChatServiceSid),
                new TemplateParam("ConversationSid", request.ConversationSid),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV1ServiceServiceConversationServiceConversationParticipant>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of all participants of the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConversationParticipantResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of all participants of the conversation
    /// </remarks>
    public Task<ListConversationParticipantResponse> ListConversationParticipant(ListConversationParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{ConversationSid}/Participants"),
            [new TemplateParam("ConversationSid", request.ConversationSid)],
            [
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConversationParticipantResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of all participants of the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListServiceConversationParticipantResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of all participants of the conversation
    /// </remarks>
    public Task<ListServiceConversationParticipantResponse> ListServiceConversationParticipant(ListServiceConversationParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{ConversationSid}/Participants"),
            [
                new TemplateParam("ChatServiceSid", request.ChatServiceSid),
                new TemplateParam("ConversationSid", request.ConversationSid),
            ],
            [
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListServiceConversationParticipantResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an existing participant in the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ConversationConversationParticipant"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing participant in the conversation
    /// </remarks>
    public Task<ConversationsV1ConversationConversationParticipant> UpdateConversationParticipant(UpdateConversationParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{ConversationSid}/Participants/{Sid}"),
            [new TemplateParam("ConversationSid", request.ConversationSid), new TemplateParam("Sid", request.Sid)],
            [],
            [
                new HeaderParam("X-Twilio-Webhook-Enabled", request.XTwilioWebhookEnabled),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("DateCreated", request.DateCreated),
                new Param("DateUpdated", request.DateUpdated),
                new Param("Attributes", request.Attributes),
                new Param("RoleSid", request.RoleSid),
                new Param("MessagingBinding.ProxyAddress", request.MessagingBindingProxyAddress),
                new Param("MessagingBinding.ProjectedAddress", request.MessagingBindingProjectedAddress),
                new Param("Identity", request.Identity),
                new Param("LastReadMessageIndex", request.LastReadMessageIndex),
                new Param("LastReadTimestamp", request.LastReadTimestamp)),
            JsonResponse.Create<ConversationsV1ConversationConversationParticipant>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an existing participant in the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConversationServiceConversationParticipant"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing participant in the conversation
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConversationServiceConversationParticipant> UpdateServiceConversationParticipant(UpdateServiceConversationParticipantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{ConversationSid}/Participants/{Sid}"),
            [
                new TemplateParam("ChatServiceSid", request.ChatServiceSid),
                new TemplateParam("ConversationSid", request.ConversationSid),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [
                new HeaderParam("X-Twilio-Webhook-Enabled", request.XTwilioWebhookEnabled),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("DateCreated", request.DateCreated),
                new Param("DateUpdated", request.DateUpdated),
                new Param("Identity", request.Identity),
                new Param("Attributes", request.Attributes),
                new Param("RoleSid", request.RoleSid),
                new Param("MessagingBinding.ProxyAddress", request.MessagingBindingProxyAddress),
                new Param("MessagingBinding.ProjectedAddress", request.MessagingBindingProjectedAddress),
                new Param("LastReadMessageIndex", request.LastReadMessageIndex),
                new Param("LastReadTimestamp", request.LastReadTimestamp)),
            JsonResponse.Create<ConversationsV1ServiceServiceConversationServiceConversationParticipant>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
