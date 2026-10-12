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
using TwilioSdk.Requests.Api20100401Domain;

namespace TwilioSdk.Api;

public sealed class Api20100401Domain
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Api20100401Domain(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountSipSipDomain"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new Domain
    /// </remarks>
    public Task<ApiV2010AccountSipSipDomain> CreateSipDomain(CreateSipDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/SIP/Domains.json"),
            [new TemplateParam("AccountSid", request.AccountSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("DomainName", request.DomainName),
                new Param("FriendlyName", request.FriendlyName),
                new Param("VoiceUrl", request.VoiceUrl),
                new Param("VoiceMethod", request.VoiceMethod),
                new Param("VoiceFallbackUrl", request.VoiceFallbackUrl),
                new Param("VoiceFallbackMethod", request.VoiceFallbackMethod),
                new Param("VoiceStatusCallbackUrl", request.VoiceStatusCallbackUrl),
                new Param("VoiceStatusCallbackMethod", request.VoiceStatusCallbackMethod),
                new Param("SipRegistration", request.SipRegistration),
                new Param("EmergencyCallingEnabled", request.EmergencyCallingEnabled),
                new Param("Secure", request.Secure),
                new Param("ByocTrunkSid", request.ByocTrunkSid),
                new Param("EmergencyCallerSid", request.EmergencyCallerSid)),
            JsonResponse.Create<ApiV2010AccountSipSipDomain>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an instance of a Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an instance of a Domain
    /// </remarks>
    public Task DeleteSipDomain(DeleteSipDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/SIP/Domains/{Sid}.json"),
            [new TemplateParam("AccountSid", request.AccountSid), new TemplateParam("Sid", request.Sid)],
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
    /// Fetch an instance of a Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountSipSipDomain"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch an instance of a Domain
    /// </remarks>
    public Task<ApiV2010AccountSipSipDomain> FetchSipDomain(FetchSipDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/SIP/Domains/{Sid}.json"),
            [new TemplateParam("AccountSid", request.AccountSid), new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV2010AccountSipSipDomain>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of domains belonging to the account used to make the request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSipDomainResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of domains belonging to the account used to make the request
    /// </remarks>
    public Task<ListSipDomainResponse> ListSipDomain(ListSipDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/SIP/Domains.json"),
            [new TemplateParam("AccountSid", request.AccountSid)],
            [
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSipDomainResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update the attributes of a domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountSipSipDomain"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update the attributes of a domain
    /// </remarks>
    public Task<ApiV2010AccountSipSipDomain> UpdateSipDomain(UpdateSipDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/SIP/Domains/{Sid}.json"),
            [new TemplateParam("AccountSid", request.AccountSid), new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("FriendlyName", request.FriendlyName),
                new Param("VoiceFallbackMethod", request.VoiceFallbackMethod),
                new Param("VoiceFallbackUrl", request.VoiceFallbackUrl),
                new Param("VoiceMethod", request.VoiceMethod),
                new Param("VoiceStatusCallbackMethod", request.VoiceStatusCallbackMethod),
                new Param("VoiceStatusCallbackUrl", request.VoiceStatusCallbackUrl),
                new Param("VoiceUrl", request.VoiceUrl),
                new Param("SipRegistration", request.SipRegistration),
                new Param("DomainName", request.DomainName),
                new Param("EmergencyCallingEnabled", request.EmergencyCallingEnabled),
                new Param("Secure", request.Secure),
                new Param("ByocTrunkSid", request.ByocTrunkSid),
                new Param("EmergencyCallerSid", request.EmergencyCallerSid)),
            JsonResponse.Create<ApiV2010AccountSipSipDomain>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
