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
using TwilioSdk.Requests.ProxyV1Participant;

namespace TwilioSdk.Api;

public sealed class ProxyV1Participant
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ProxyV1Participant(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add a new Participant to the Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProxyV1ServiceSessionParticipant"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add a new Participant to the Session
    /// </remarks>
    public Task<ProxyV1ServiceSessionParticipant> CreateParticipant2(CreateParticipant2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default10("/v1/Services/{ServiceSid}/Sessions/{SessionSid}/Participants"),
            [new TemplateParam("ServiceSid", request.ServiceSid), new TemplateParam("SessionSid", request.SessionSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Identifier", request.Identifier),
                new Param("FriendlyName", request.FriendlyName),
                new Param("ProxyIdentifier", request.ProxyIdentifier),
                new Param("ProxyIdentifierSid", request.ProxyIdentifierSid)),
            JsonResponse.Create<ProxyV1ServiceSessionParticipant>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a specific Participant. This is a soft-delete. The participant remains associated with the session and cannot be re-added. Participants are only permanently deleted when the <see href="https://www.twilio.com/docs/proxy/api/session">Session</see> is deleted.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a specific Participant. This is a soft-delete. The participant remains associated with the session and cannot be re-added. Participants are only permanently deleted when the <see href="https://www.twilio.com/docs/proxy/api/session">Session</see> is deleted.
    /// </remarks>
    public Task DeleteParticipant2(DeleteParticipant2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default10("/v1/Services/{ServiceSid}/Sessions/{SessionSid}/Participants/{Sid}"),
            [
                new TemplateParam("ServiceSid", request.ServiceSid),
                new TemplateParam("SessionSid", request.SessionSid),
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
    /// Fetch a specific Participant.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProxyV1ServiceSessionParticipant"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch a specific Participant.
    /// </remarks>
    public Task<ProxyV1ServiceSessionParticipant> FetchParticipant3(FetchParticipant3Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default10("/v1/Services/{ServiceSid}/Sessions/{SessionSid}/Participants/{Sid}"),
            [
                new TemplateParam("ServiceSid", request.ServiceSid),
                new TemplateParam("SessionSid", request.SessionSid),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ProxyV1ServiceSessionParticipant>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of all Participants in a Session.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListParticipantResponse1"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of all Participants in a Session.
    /// </remarks>
    public Task<ListParticipantResponse1> ListParticipant2(ListParticipant2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default10("/v1/Services/{ServiceSid}/Sessions/{SessionSid}/Participants"),
            [new TemplateParam("ServiceSid", request.ServiceSid), new TemplateParam("SessionSid", request.SessionSid)],
            [
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListParticipantResponse1>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
