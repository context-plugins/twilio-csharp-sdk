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
using TwilioSdk.Requests.ConversationsV1Notification;

namespace TwilioSdk.Api;

public sealed class ConversationsV1Notification
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConversationsV1Notification(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Fetch push notification service settings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConfigurationServiceNotification"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch push notification service settings
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConfigurationServiceNotification> FetchServiceNotification(FetchServiceNotificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Configuration/Notifications"),
            [new TemplateParam("ChatServiceSid", request.ChatServiceSid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV1ServiceServiceConfigurationServiceNotification>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update push notification service settings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConfigurationServiceNotification"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update push notification service settings
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConfigurationServiceNotification> UpdateServiceNotification(UpdateServiceNotificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/Configuration/Notifications"),
            [new TemplateParam("ChatServiceSid", request.ChatServiceSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("LogEnabled", request.LogEnabled),
                new Param("NewMessage.Enabled", request.NewMessageEnabled),
                new Param("NewMessage.Template", request.NewMessageTemplate),
                new Param("NewMessage.Sound", request.NewMessageSound),
                new Param("NewMessage.BadgeCountEnabled", request.NewMessageBadgeCountEnabled),
                new Param("AddedToConversation.Enabled", request.AddedToConversationEnabled),
                new Param("AddedToConversation.Template", request.AddedToConversationTemplate),
                new Param("AddedToConversation.Sound", request.AddedToConversationSound),
                new Param("RemovedFromConversation.Enabled", request.RemovedFromConversationEnabled),
                new Param("RemovedFromConversation.Template", request.RemovedFromConversationTemplate),
                new Param("RemovedFromConversation.Sound", request.RemovedFromConversationSound),
                new Param("NewMessage.WithMedia.Enabled", request.NewMessageWithMediaEnabled),
                new Param("NewMessage.WithMedia.Template", request.NewMessageWithMediaTemplate)),
            JsonResponse.Create<ConversationsV1ServiceServiceConfigurationServiceNotification>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
