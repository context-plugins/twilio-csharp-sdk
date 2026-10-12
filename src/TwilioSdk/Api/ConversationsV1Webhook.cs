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
using TwilioSdk.Requests.ConversationsV1Webhook;

namespace TwilioSdk.Api;

public sealed class ConversationsV1Webhook
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConversationsV1Webhook(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new webhook scoped to the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ConversationConversationScopedWebhook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new webhook scoped to the conversation
    /// </remarks>
    public Task<ConversationsV1ConversationConversationScopedWebhook> CreateConversationScopedWebhook(CreateConversationScopedWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{ConversationSid}/Webhooks"),
            [new TemplateParam("ConversationSid", request.ConversationSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Target", request.Target),
                new Param("Configuration.Url", request.ConfigurationUrl),
                new Param("Configuration.Method", request.ConfigurationMethod),
                new Param("Configuration.Filters", request.ConfigurationFilters),
                new Param("Configuration.Triggers", request.ConfigurationTriggers),
                new Param("Configuration.FlowSid", request.ConfigurationFlowSid),
                new Param("Configuration.ReplayAfter", request.ConfigurationReplayAfter)),
            JsonResponse.Create<ConversationsV1ConversationConversationScopedWebhook>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new webhook scoped to the conversation in a specific service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new webhook scoped to the conversation in a specific service
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook> CreateServiceConversationScopedWebhook(CreateServiceConversationScopedWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{ConversationSid}/Webhooks"),
            [
                new TemplateParam("ChatServiceSid", request.ChatServiceSid),
                new TemplateParam("ConversationSid", request.ConversationSid),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Target", request.Target),
                new Param("Configuration.Url", request.ConfigurationUrl),
                new Param("Configuration.Method", request.ConfigurationMethod),
                new Param("Configuration.Filters", request.ConfigurationFilters),
                new Param("Configuration.Triggers", request.ConfigurationTriggers),
                new Param("Configuration.FlowSid", request.ConfigurationFlowSid),
                new Param("Configuration.ReplayAfter", request.ConfigurationReplayAfter)),
            JsonResponse.Create<ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove an existing webhook scoped to the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove an existing webhook scoped to the conversation
    /// </remarks>
    public Task DeleteConversationScopedWebhook(DeleteConversationScopedWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{ConversationSid}/Webhooks/{Sid}"),
            [new TemplateParam("ConversationSid", request.ConversationSid), new TemplateParam("Sid", request.Sid)],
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
    /// Remove an existing webhook scoped to the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove an existing webhook scoped to the conversation
    /// </remarks>
    public Task DeleteServiceConversationScopedWebhook(DeleteServiceConversationScopedWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{ConversationSid}/Webhooks/{Sid}"),
            [
                new TemplateParam("ChatServiceSid", request.ChatServiceSid),
                new TemplateParam("ConversationSid", request.ConversationSid),
                new TemplateParam("Sid", request.Sid),
            ],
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
    /// A Webhook resource manages a service-level set of callback URLs and their configuration for receiving all conversation events.
    /// </summary>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ConfigurationConfigurationWebhook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ConversationsV1ConfigurationConfigurationWebhook> FetchConfigurationWebhook(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Configuration/Webhooks"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV1ConfigurationConfigurationWebhook>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fetch the configuration of a conversation-scoped webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ConversationConversationScopedWebhook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch the configuration of a conversation-scoped webhook
    /// </remarks>
    public Task<ConversationsV1ConversationConversationScopedWebhook> FetchConversationScopedWebhook(FetchConversationScopedWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{ConversationSid}/Webhooks/{Sid}"),
            [new TemplateParam("ConversationSid", request.ConversationSid), new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV1ConversationConversationScopedWebhook>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fetch the configuration of a conversation-scoped webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch the configuration of a conversation-scoped webhook
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook> FetchServiceConversationScopedWebhook(FetchServiceConversationScopedWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{ConversationSid}/Webhooks/{Sid}"),
            [
                new TemplateParam("ChatServiceSid", request.ChatServiceSid),
                new TemplateParam("ConversationSid", request.ConversationSid),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fetch a specific service webhook configuration.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConfigurationServiceWebhookConfiguration"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch a specific service webhook configuration.
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConfigurationServiceWebhookConfiguration> FetchServiceWebhookConfiguration(FetchServiceWebhookConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Configuration/Webhooks"),
            [new TemplateParam("ChatServiceSid", request.ChatServiceSid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV1ServiceServiceConfigurationServiceWebhookConfiguration>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of all webhooks scoped to the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConversationScopedWebhookResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of all webhooks scoped to the conversation
    /// </remarks>
    public Task<ListConversationScopedWebhookResponse> ListConversationScopedWebhook(ListConversationScopedWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{ConversationSid}/Webhooks"),
            [new TemplateParam("ConversationSid", request.ConversationSid)],
            [
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConversationScopedWebhookResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of all webhooks scoped to the conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListServiceConversationScopedWebhookResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of all webhooks scoped to the conversation
    /// </remarks>
    public Task<ListServiceConversationScopedWebhookResponse> ListServiceConversationScopedWebhook(ListServiceConversationScopedWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{ConversationSid}/Webhooks"),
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
            JsonResponse.Create<ListServiceConversationScopedWebhookResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// A Webhook resource manages a service-level set of callback URLs and their configuration for receiving all conversation events.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ConfigurationConfigurationWebhook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ConversationsV1ConfigurationConfigurationWebhook> UpdateConfigurationWebhook(UpdateConfigurationWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Configuration/Webhooks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Method", request.Method),
                new Param("Filters", request.Filters),
                new Param("PreWebhookUrl", request.PreWebhookUrl),
                new Param("PostWebhookUrl", request.PostWebhookUrl),
                new Param("Target", request.Target)),
            JsonResponse.Create<ConversationsV1ConfigurationConfigurationWebhook>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an existing conversation-scoped webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ConversationConversationScopedWebhook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing conversation-scoped webhook
    /// </remarks>
    public Task<ConversationsV1ConversationConversationScopedWebhook> UpdateConversationScopedWebhook(UpdateConversationScopedWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Conversations/{ConversationSid}/Webhooks/{Sid}"),
            [new TemplateParam("ConversationSid", request.ConversationSid), new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Configuration.Url", request.ConfigurationUrl),
                new Param("Configuration.Method", request.ConfigurationMethod),
                new Param("Configuration.Filters", request.ConfigurationFilters),
                new Param("Configuration.Triggers", request.ConfigurationTriggers),
                new Param("Configuration.FlowSid", request.ConfigurationFlowSid)),
            JsonResponse.Create<ConversationsV1ConversationConversationScopedWebhook>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an existing conversation-scoped webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing conversation-scoped webhook
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook> UpdateServiceConversationScopedWebhook(UpdateServiceConversationScopedWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Conversations/{ConversationSid}/Webhooks/{Sid}"),
            [
                new TemplateParam("ChatServiceSid", request.ChatServiceSid),
                new TemplateParam("ConversationSid", request.ConversationSid),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Configuration.Url", request.ConfigurationUrl),
                new Param("Configuration.Method", request.ConfigurationMethod),
                new Param("Configuration.Filters", request.ConfigurationFilters),
                new Param("Configuration.Triggers", request.ConfigurationTriggers),
                new Param("Configuration.FlowSid", request.ConfigurationFlowSid)),
            JsonResponse.Create<ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a specific Webhook.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConfigurationServiceWebhookConfiguration"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a specific Webhook.
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConfigurationServiceWebhookConfiguration> UpdateServiceWebhookConfiguration(UpdateServiceWebhookConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Configuration/Webhooks"),
            [new TemplateParam("ChatServiceSid", request.ChatServiceSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("PreWebhookUrl", request.PreWebhookUrl),
                new Param("PostWebhookUrl", request.PostWebhookUrl),
                new Param("Filters", request.Filters),
                new Param("Method", request.Method)),
            JsonResponse.Create<ConversationsV1ServiceServiceConfigurationServiceWebhookConfiguration>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
