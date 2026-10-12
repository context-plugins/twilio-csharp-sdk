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
using TwilioSdk.Requests.ConversationsV1Message;

namespace TwilioSdk.Api;

public sealed class ConversationsV1Message
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConversationsV1Message(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add a new message to the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ConversationConversationMessage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add a new message to the conversation
    /// </remarks>
    public Task<ConversationsV1ConversationConversationMessage> CreateConversationMessage(CreateConversationMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{ConversationSid}/Messages"),
            [new TemplateParam("ConversationSid", request.ConversationSid)],
            [],
            [
                new HeaderParam("X-Twilio-Webhook-Enabled", request.XTwilioWebhookEnabled),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Author", request.Author),
                new Param("Body", request.Body),
                new Param("DateCreated", request.DateCreated),
                new Param("DateUpdated", request.DateUpdated),
                new Param("Attributes", request.Attributes),
                new Param("MediaSid", request.MediaSid),
                new Param("ContentSid", request.ContentSid),
                new Param("ContentVariables", request.ContentVariables),
                new Param("Subject", request.Subject)),
            JsonResponse.Create<ConversationsV1ConversationConversationMessage>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add a new message to the conversation in a specific service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConversationServiceConversationMessage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add a new message to the conversation in a specific service
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConversationServiceConversationMessage> CreateServiceConversationMessage(CreateServiceConversationMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{ConversationSid}/Messages"),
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
                new Param("Author", request.Author),
                new Param("Body", request.Body),
                new Param("DateCreated", request.DateCreated),
                new Param("DateUpdated", request.DateUpdated),
                new Param("Attributes", request.Attributes),
                new Param("MediaSid", request.MediaSid),
                new Param("ContentSid", request.ContentSid),
                new Param("ContentVariables", request.ContentVariables),
                new Param("Subject", request.Subject)),
            JsonResponse.Create<ConversationsV1ServiceServiceConversationServiceConversationMessage>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove a message from the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove a message from the conversation
    /// </remarks>
    public Task DeleteConversationMessage(DeleteConversationMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{ConversationSid}/Messages/{Sid}"),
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
    /// Remove a message from the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove a message from the conversation
    /// </remarks>
    public Task DeleteServiceConversationMessage(DeleteServiceConversationMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{ConversationSid}/Messages/{Sid}"),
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
    /// Fetch a message from the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ConversationConversationMessage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch a message from the conversation
    /// </remarks>
    public Task<ConversationsV1ConversationConversationMessage> FetchConversationMessage(FetchConversationMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{ConversationSid}/Messages/{Sid}"),
            [new TemplateParam("ConversationSid", request.ConversationSid), new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV1ConversationConversationMessage>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fetch a message from the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConversationServiceConversationMessage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch a message from the conversation
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConversationServiceConversationMessage> FetchServiceConversationMessage(FetchServiceConversationMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{ConversationSid}/Messages/{Sid}"),
            [
                new TemplateParam("ChatServiceSid", request.ChatServiceSid),
                new TemplateParam("ConversationSid", request.ConversationSid),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV1ServiceServiceConversationServiceConversationMessage>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of all messages in the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConversationMessageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of all messages in the conversation
    /// </remarks>
    public Task<ListConversationMessageResponse> ListConversationMessage(ListConversationMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{ConversationSid}/Messages"),
            [new TemplateParam("ConversationSid", request.ConversationSid)],
            [
                new Param("Order", request.Order),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConversationMessageResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of all messages in the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListServiceConversationMessageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of all messages in the conversation
    /// </remarks>
    public Task<ListServiceConversationMessageResponse> ListServiceConversationMessage(ListServiceConversationMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{ConversationSid}/Messages"),
            [
                new TemplateParam("ChatServiceSid", request.ChatServiceSid),
                new TemplateParam("ConversationSid", request.ConversationSid),
            ],
            [
                new Param("Order", request.Order),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListServiceConversationMessageResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an existing message in the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ConversationConversationMessage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing message in the conversation
    /// </remarks>
    public Task<ConversationsV1ConversationConversationMessage> UpdateConversationMessage(UpdateConversationMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{ConversationSid}/Messages/{Sid}"),
            [new TemplateParam("ConversationSid", request.ConversationSid), new TemplateParam("Sid", request.Sid)],
            [],
            [
                new HeaderParam("X-Twilio-Webhook-Enabled", request.XTwilioWebhookEnabled),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Author", request.Author),
                new Param("Body", request.Body),
                new Param("DateCreated", request.DateCreated),
                new Param("DateUpdated", request.DateUpdated),
                new Param("Attributes", request.Attributes),
                new Param("Subject", request.Subject)),
            JsonResponse.Create<ConversationsV1ConversationConversationMessage>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an existing message in the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConversationServiceConversationMessage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing message in the conversation
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConversationServiceConversationMessage> UpdateServiceConversationMessage(UpdateServiceConversationMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{ConversationSid}/Messages/{Sid}"),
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
                new Param("Author", request.Author),
                new Param("Body", request.Body),
                new Param("DateCreated", request.DateCreated),
                new Param("DateUpdated", request.DateUpdated),
                new Param("Attributes", request.Attributes),
                new Param("Subject", request.Subject)),
            JsonResponse.Create<ConversationsV1ServiceServiceConversationServiceConversationMessage>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
