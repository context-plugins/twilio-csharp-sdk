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
using TwilioSdk.Requests.ConversationsV1ConversationWithParticipantsApi;

namespace TwilioSdk.Api;

public sealed class ConversationsV1ConversationWithParticipantsApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConversationsV1ConversationWithParticipantsApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new conversation with the list of participants in your account's default service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ConversationWithParticipants"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new conversation with the list of participants in your account's default service
    /// </remarks>
    public Task<ConversationsV1ConversationWithParticipants> CreateConversationWithParticipants(CreateConversationWithParticipantsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/ConversationWithParticipants"),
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
                new Param("Bindings.Email.Name", request.BindingsEmailName),
                new Param("Participant", request.Participant)),
            JsonResponse.Create<ConversationsV1ConversationWithParticipants>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new conversation with the list of participants in your account's default service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ServiceServiceConversationWithParticipants"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new conversation with the list of participants in your account's default service
    /// </remarks>
    public Task<ConversationsV1ServiceServiceConversationWithParticipants> CreateServiceConversationWithParticipants(CreateServiceConversationWithParticipantsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Services/{ChatServiceSid}/ConversationWithParticipants"),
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
                new Param("DateCreated", request.DateCreated),
                new Param("DateUpdated", request.DateUpdated),
                new Param("MessagingServiceSid", request.MessagingServiceSid),
                new Param("Attributes", request.Attributes),
                new Param("State", request.State),
                new Param("Timers.Inactive", request.TimersInactive),
                new Param("Timers.Closed", request.TimersClosed),
                new Param("Bindings.Email.Address", request.BindingsEmailAddress),
                new Param("Bindings.Email.Name", request.BindingsEmailName),
                new Param("Participant", request.Participant)),
            JsonResponse.Create<ConversationsV1ServiceServiceConversationWithParticipants>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
