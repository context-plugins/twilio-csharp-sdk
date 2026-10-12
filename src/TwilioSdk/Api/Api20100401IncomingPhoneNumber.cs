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
using TwilioSdk.Requests.Api20100401IncomingPhoneNumber;

namespace TwilioSdk.Api;

public sealed class Api20100401IncomingPhoneNumber
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Api20100401IncomingPhoneNumber(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Purchase a phone-number for the account.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountIncomingPhoneNumber"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Purchase a phone-number for the account.
    /// </remarks>
    public Task<ApiV2010AccountIncomingPhoneNumber> CreateIncomingPhoneNumber(CreateIncomingPhoneNumberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/IncomingPhoneNumbers.json"),
            [new TemplateParam("AccountSid", request.AccountSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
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
                new Param("EmergencyStatus", request.EmergencyStatus),
                new Param("EmergencyAddressSid", request.EmergencyAddressSid),
                new Param("TrunkSid", request.TrunkSid),
                new Param("IdentitySid", request.IdentitySid),
                new Param("AddressSid", request.AddressSid),
                new Param("VoiceReceiveMode", request.VoiceReceiveMode),
                new Param("BundleSid", request.BundleSid),
                new Param("PhoneNumber", request.PhoneNumber),
                new Param("AreaCode", request.AreaCode)),
            JsonResponse.Create<ApiV2010AccountIncomingPhoneNumber>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a phone-numbers belonging to the account used to make the request.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a phone-numbers belonging to the account used to make the request.
    /// </remarks>
    public Task DeleteIncomingPhoneNumber(DeleteIncomingPhoneNumberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/IncomingPhoneNumbers/{Sid}.json"),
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
    /// Fetch an incoming-phone-number belonging to the account used to make the request.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountIncomingPhoneNumber"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch an incoming-phone-number belonging to the account used to make the request.
    /// </remarks>
    public Task<ApiV2010AccountIncomingPhoneNumber> FetchIncomingPhoneNumber(FetchIncomingPhoneNumberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/IncomingPhoneNumbers/{Sid}.json"),
            [new TemplateParam("AccountSid", request.AccountSid), new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV2010AccountIncomingPhoneNumber>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of incoming-phone-numbers belonging to the account used to make the request.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListIncomingPhoneNumberResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of incoming-phone-numbers belonging to the account used to make the request.
    /// </remarks>
    public Task<ListIncomingPhoneNumberResponse> ListIncomingPhoneNumber(ListIncomingPhoneNumberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/IncomingPhoneNumbers.json"),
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
            JsonResponse.Create<ListIncomingPhoneNumberResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an incoming-phone-number instance.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountIncomingPhoneNumber"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an incoming-phone-number instance.
    /// </remarks>
    public Task<ApiV2010AccountIncomingPhoneNumber> UpdateIncomingPhoneNumber(UpdateIncomingPhoneNumberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/IncomingPhoneNumbers/{Sid}.json"),
            [new TemplateParam("AccountSid", request.AccountSidTemplate), new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("AccountSid", request.AccountSid),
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
                new Param("EmergencyStatus", request.EmergencyStatus),
                new Param("EmergencyAddressSid", request.EmergencyAddressSid),
                new Param("TrunkSid", request.TrunkSid),
                new Param("VoiceReceiveMode", request.VoiceReceiveMode),
                new Param("IdentitySid", request.IdentitySid),
                new Param("AddressSid", request.AddressSid),
                new Param("BundleSid", request.BundleSid)),
            JsonResponse.Create<ApiV2010AccountIncomingPhoneNumber>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
