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
using TwilioSdk.Requests.Api20100401IncomingPhoneNumberMobile;

namespace TwilioSdk.Api;

public sealed class Api20100401IncomingPhoneNumberMobile
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Api20100401IncomingPhoneNumberMobile(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Incoming mobile phone numbers on a Twilio account/project
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberMobile"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberMobile> CreateIncomingPhoneNumberMobile(CreateIncomingPhoneNumberMobileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/IncomingPhoneNumbers/Mobile.json"),
            [new TemplateParam("AccountSid", request.AccountSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("PhoneNumber", request.PhoneNumber),
                new Param("ApiVersion", request.ApiVersion),
                new Param("FriendlyName", request.FriendlyName),
                new Param("SmsApplicationSid", request.SmsApplicationSid),
                new Param("SmsFallbackMethod", request.SmsFallbackMethod),
                new Param("SmsFallbackUrl", request.SmsFallbackUrl),
                new Param("SmsMethod", request.SmsMethod),
                new Param("SmsUrl", request.SmsUrl),
                new Param("StatusCallback", request.StatusCallback),
                new Param("StatusCallbackMethod", request.StatusCallbackMethod),
                new Param("VoiceApplicationSid", request.VoiceApplicationSid),
                new Param("VoiceCallerIdLookup", request.VoiceCallerIdLookup),
                new Param("VoiceFallbackMethod", request.VoiceFallbackMethod),
                new Param("VoiceFallbackUrl", request.VoiceFallbackUrl),
                new Param("VoiceMethod", request.VoiceMethod),
                new Param("VoiceUrl", request.VoiceUrl),
                new Param("IdentitySid", request.IdentitySid),
                new Param("AddressSid", request.AddressSid),
                new Param("EmergencyStatus", request.EmergencyStatus),
                new Param("EmergencyAddressSid", request.EmergencyAddressSid),
                new Param("TrunkSid", request.TrunkSid),
                new Param("VoiceReceiveMode", request.VoiceReceiveMode),
                new Param("BundleSid", request.BundleSid)),
            JsonResponse.Create<ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberMobile>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Incoming mobile phone numbers on a Twilio account/project
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListIncomingPhoneNumberMobileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ListIncomingPhoneNumberMobileResponse> ListIncomingPhoneNumberMobile(ListIncomingPhoneNumberMobileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/IncomingPhoneNumbers/Mobile.json"),
            [new TemplateParam("AccountSid", request.AccountSid)],
            [
                new Param("Beta", request.Beta),
                new Param("FriendlyName", request.FriendlyName),
                new Param("PhoneNumber", request.PhoneNumber),
                new Param("Origin", request.Origin),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIncomingPhoneNumberMobileResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
