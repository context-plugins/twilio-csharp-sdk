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
using TwilioSdk.Models.AnyOf;
using TwilioSdk.Requests.MessagingV1UsAppToPerson;

namespace TwilioSdk.Api;

public sealed class MessagingV1UsAppToPerson
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MessagingV1UsAppToPerson(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// A service for (fetch/create/delete) A2P Campaign for a Messaging Service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MessagingV1ServiceUsAppToPersonResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<MessagingV1ServiceUsAppToPersonResponse> CreateUsAppToPerson(CreateUsAppToPersonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1("/v1/Services/{MessagingServiceSid}/Compliance/Usa2p"),
            [new TemplateParam("MessagingServiceSid", request.MessagingServiceSid)],
            [],
            [
                new HeaderParam("X-Twilio-Api-Version", request.XTwilioApiVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("BrandRegistrationSid", request.BrandRegistrationSid),
                new Param("Description", request.Description),
                new Param("MessageFlow", request.MessageFlow),
                new Param("MessageSamples", request.MessageSamples),
                new Param("UsAppToPersonUsecase", request.UsAppToPersonUsecase),
                new Param("HasEmbeddedLinks", request.HasEmbeddedLinks),
                new Param("HasEmbeddedPhone", request.HasEmbeddedPhone),
                new Param("OptInMessage", request.OptInMessage),
                new Param("OptOutMessage", request.OptOutMessage),
                new Param("HelpMessage", request.HelpMessage),
                new Param("OptInKeywords", request.OptInKeywords),
                new Param("OptOutKeywords", request.OptOutKeywords),
                new Param("HelpKeywords", request.HelpKeywords),
                new Param("SubscriberOptIn", request.SubscriberOptIn),
                new Param("AgeGated", request.AgeGated),
                new Param("DirectLending", request.DirectLending),
                new Param("PrivacyPolicyUrl", request.PrivacyPolicyUrl),
                new Param("TermsAndConditionsUrl", request.TermsAndConditionsUrl)),
            JsonResponse.Create<MessagingV1ServiceUsAppToPersonResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// A service for (fetch/create/delete) A2P Campaign for a Messaging Service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task DeleteUsAppToPerson(DeleteUsAppToPersonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1("/v1/Services/{MessagingServiceSid}/Compliance/Usa2p/{Sid}"),
            [
                new TemplateParam("MessagingServiceSid", request.MessagingServiceSid),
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
    /// A service for (fetch/create/delete) A2P Campaign for a Messaging Service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MessagingV1ServiceUsAppToPersonResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<MessagingV1ServiceUsAppToPersonResponse> FetchUsAppToPerson(FetchUsAppToPersonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1("/v1/Services/{MessagingServiceSid}/Compliance/Usa2p/{Sid}"),
            [
                new TemplateParam("MessagingServiceSid", request.MessagingServiceSid),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [new HeaderParam("X-Twilio-Api-Version", request.XTwilioApiVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MessagingV1ServiceUsAppToPersonResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// A service for (fetch/create/delete) A2P Campaign for a Messaging Service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListUsAppToPersonResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ListUsAppToPersonResponse> ListUsAppToPerson(ListUsAppToPersonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1("/v1/Services/{MessagingServiceSid}/Compliance/Usa2p"),
            [new TemplateParam("MessagingServiceSid", request.MessagingServiceSid)],
            [
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [new HeaderParam("X-Twilio-Api-Version", request.XTwilioApiVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListUsAppToPersonResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// A service for (fetch/create/delete) A2P Campaign for a Messaging Service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MessagingV1ServiceUsAppToPersonResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<MessagingV1ServiceUsAppToPersonResponse> UpdateUsAppToPerson(UpdateUsAppToPersonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1("/v1/Services/{MessagingServiceSid}/Compliance/Usa2p/{Sid}"),
            [
                new TemplateParam("MessagingServiceSid", request.MessagingServiceSid),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [
                new HeaderParam("X-Twilio-Api-Version", request.XTwilioApiVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("HasEmbeddedLinks", request.HasEmbeddedLinks),
                new Param("HasEmbeddedPhone", request.HasEmbeddedPhone),
                new Param("MessageSamples", request.MessageSamples),
                new Param("MessageFlow", request.MessageFlow),
                new Param("Description", request.Description),
                new Param("AgeGated", request.AgeGated),
                new Param("DirectLending", request.DirectLending),
                new Param("PrivacyPolicyUrl", request.PrivacyPolicyUrl),
                new Param("TermsAndConditionsUrl", request.TermsAndConditionsUrl)),
            JsonResponse.Create<MessagingV1ServiceUsAppToPersonResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
