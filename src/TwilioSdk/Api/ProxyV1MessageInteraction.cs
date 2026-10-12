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
using TwilioSdk.Requests.ProxyV1MessageInteraction;

namespace TwilioSdk.Api;

public sealed class ProxyV1MessageInteraction
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ProxyV1MessageInteraction(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new message Interaction to send directly from your system to one <see href="https://www.twilio.com/docs/proxy/api/participant">Participant</see>.  The <c>inbound</c> properties for the Interaction will always be empty.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProxyV1ServiceSessionParticipantMessageInteraction"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new message Interaction to send directly from your system to one <see href="https://www.twilio.com/docs/proxy/api/participant">Participant</see>.  The <c>inbound</c> properties for the Interaction will always be empty.
    /// </remarks>
    public Task<ProxyV1ServiceSessionParticipantMessageInteraction> CreateMessageInteraction(CreateMessageInteractionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default10(
                "/v1/Services/{ServiceSid}/Sessions/{SessionSid}/Participants/{ParticipantSid}/MessageInteractions"),
            [
                new TemplateParam("ServiceSid", request.ServiceSid),
                new TemplateParam("SessionSid", request.SessionSid),
                new TemplateParam("ParticipantSid", request.ParticipantSid),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("Body", request.Body), new Param("MediaUrl", request.MediaUrl)),
            JsonResponse.Create<ProxyV1ServiceSessionParticipantMessageInteraction>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    public Task<ProxyV1ServiceSessionParticipantMessageInteraction> FetchMessageInteraction(FetchMessageInteractionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default10(
                "/v1/Services/{ServiceSid}/Sessions/{SessionSid}/Participants/{ParticipantSid}/MessageInteractions/{Sid}"),
            [
                new TemplateParam("ServiceSid", request.ServiceSid),
                new TemplateParam("SessionSid", request.SessionSid),
                new TemplateParam("ParticipantSid", request.ParticipantSid),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ProxyV1ServiceSessionParticipantMessageInteraction>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    public Task<ListMessageInteractionResponse> ListMessageInteraction(ListMessageInteractionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default10(
                "/v1/Services/{ServiceSid}/Sessions/{SessionSid}/Participants/{ParticipantSid}/MessageInteractions"),
            [
                new TemplateParam("ServiceSid", request.ServiceSid),
                new TemplateParam("SessionSid", request.SessionSid),
                new TemplateParam("ParticipantSid", request.ParticipantSid),
            ],
            [
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMessageInteractionResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
