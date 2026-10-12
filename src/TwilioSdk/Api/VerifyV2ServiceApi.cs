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
using TwilioSdk.Requests.VerifyV2ServiceApi;

namespace TwilioSdk.Api;

public sealed class VerifyV2ServiceApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal VerifyV2ServiceApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new Verification Service.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="VerifyV2Service"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new Verification Service.
    /// </remarks>
    public Task<VerifyV2Service> CreateService2(CreateService2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default3("/v2/Services"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("FriendlyName", request.FriendlyName),
                new Param("CodeLength", request.CodeLength),
                new Param("LookupEnabled", request.LookupEnabled),
                new Param("SkipSmsToLandlines", request.SkipSmsToLandlines),
                new Param("DtmfInputRequired", request.DtmfInputRequired),
                new Param("TtsName", request.TtsName),
                new Param("Psd2Enabled", request.Psd2Enabled),
                new Param("DoNotShareWarningEnabled", request.DoNotShareWarningEnabled),
                new Param("CustomCodeEnabled", request.CustomCodeEnabled),
                new Param("Push.IncludeDate", request.PushIncludeDate),
                new Param("Push.ApnCredentialSid", request.PushApnCredentialSid),
                new Param("Push.FcmCredentialSid", request.PushFcmCredentialSid),
                new Param("Totp.Issuer", request.TotpIssuer),
                new Param("Totp.TimeStep", request.TotpTimeStep),
                new Param("Totp.CodeLength", request.TotpCodeLength),
                new Param("Totp.Skew", request.TotpSkew),
                new Param("DefaultTemplateSid", request.DefaultTemplateSid),
                new Param("Whatsapp.MsgServiceSid", request.WhatsappMsgServiceSid),
                new Param("Whatsapp.From", request.WhatsappFrom),
                new Param("Passkeys.RelyingParty.Id", request.PasskeysRelyingPartyId),
                new Param("Passkeys.RelyingParty.Name", request.PasskeysRelyingPartyName),
                new Param("Passkeys.RelyingParty.Origins", request.PasskeysRelyingPartyOrigins),
                new Param("Passkeys.AuthenticatorAttachment", request.PasskeysAuthenticatorAttachment),
                new Param("Passkeys.DiscoverableCredentials", request.PasskeysDiscoverableCredentials),
                new Param("Passkeys.UserVerification", request.PasskeysUserVerification),
                new Param("VerifyEventSubscriptionEnabled", request.VerifyEventSubscriptionEnabled)),
            JsonResponse.Create<VerifyV2Service>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a specific Verification Service Instance.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a specific Verification Service Instance.
    /// </remarks>
    public Task DeleteService2(DeleteService2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default3("/v2/Services/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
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
    /// Fetch specific Verification Service Instance.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="VerifyV2Service"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch specific Verification Service Instance.
    /// </remarks>
    public Task<VerifyV2Service> FetchService2(FetchService2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default3("/v2/Services/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<VerifyV2Service>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of all Verification Services for an account.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListServiceResponse1"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of all Verification Services for an account.
    /// </remarks>
    public Task<ListServiceResponse1> ListService2(ListService2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default3("/v2/Services"),
            [],
            [
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListServiceResponse1>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a specific Verification Service.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="VerifyV2Service"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a specific Verification Service.
    /// </remarks>
    public Task<VerifyV2Service> UpdateService2(UpdateService2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default3("/v2/Services/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("FriendlyName", request.FriendlyName),
                new Param("CodeLength", request.CodeLength),
                new Param("LookupEnabled", request.LookupEnabled),
                new Param("SkipSmsToLandlines", request.SkipSmsToLandlines),
                new Param("DtmfInputRequired", request.DtmfInputRequired),
                new Param("TtsName", request.TtsName),
                new Param("Psd2Enabled", request.Psd2Enabled),
                new Param("DoNotShareWarningEnabled", request.DoNotShareWarningEnabled),
                new Param("CustomCodeEnabled", request.CustomCodeEnabled),
                new Param("Push.IncludeDate", request.PushIncludeDate),
                new Param("Push.ApnCredentialSid", request.PushApnCredentialSid),
                new Param("Push.FcmCredentialSid", request.PushFcmCredentialSid),
                new Param("Totp.Issuer", request.TotpIssuer),
                new Param("Totp.TimeStep", request.TotpTimeStep),
                new Param("Totp.CodeLength", request.TotpCodeLength),
                new Param("Totp.Skew", request.TotpSkew),
                new Param("DefaultTemplateSid", request.DefaultTemplateSid),
                new Param("Whatsapp.MsgServiceSid", request.WhatsappMsgServiceSid),
                new Param("Whatsapp.From", request.WhatsappFrom),
                new Param("Passkeys.RelyingParty.Id", request.PasskeysRelyingPartyId),
                new Param("Passkeys.RelyingParty.Name", request.PasskeysRelyingPartyName),
                new Param("Passkeys.RelyingParty.Origins", request.PasskeysRelyingPartyOrigins),
                new Param("Passkeys.AuthenticatorAttachment", request.PasskeysAuthenticatorAttachment),
                new Param("Passkeys.DiscoverableCredentials", request.PasskeysDiscoverableCredentials),
                new Param("Passkeys.UserVerification", request.PasskeysUserVerification),
                new Param("VerifyEventSubscriptionEnabled", request.VerifyEventSubscriptionEnabled)),
            JsonResponse.Create<VerifyV2Service>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
