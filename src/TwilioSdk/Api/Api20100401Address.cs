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
using TwilioSdk.Requests.Api20100401Address;

namespace TwilioSdk.Api;

public sealed class Api20100401Address
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Api20100401Address(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// An Address instance resource represents your or your customer's physical location within a country. Around the world, some local authorities require the name and address of the user to be on file with Twilio to purchase and own a phone number.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountAddress"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ApiV2010AccountAddress> CreateAddress(CreateAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Addresses.json"),
            [new TemplateParam("AccountSid", request.AccountSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("CustomerName", request.CustomerName),
                new Param("Street", request.Street),
                new Param("City", request.City),
                new Param("Region", request.Region),
                new Param("PostalCode", request.PostalCode),
                new Param("IsoCountry", request.IsoCountry),
                new Param("FriendlyName", request.FriendlyName),
                new Param("EmergencyEnabled", request.EmergencyEnabled),
                new Param("AutoCorrectAddress", request.AutoCorrectAddress),
                new Param("StreetSecondary", request.StreetSecondary)),
            JsonResponse.Create<ApiV2010AccountAddress>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// An Address instance resource represents your or your customer's physical location within a country. Around the world, some local authorities require the name and address of the user to be on file with Twilio to purchase and own a phone number.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task DeleteAddress(DeleteAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Addresses/{Sid}.json"),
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
    /// An Address instance resource represents your or your customer's physical location within a country. Around the world, some local authorities require the name and address of the user to be on file with Twilio to purchase and own a phone number.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountAddress"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ApiV2010AccountAddress> FetchAddress(FetchAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Addresses/{Sid}.json"),
            [new TemplateParam("AccountSid", request.AccountSid), new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV2010AccountAddress>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// An Address instance resource represents your or your customer's physical location within a country. Around the world, some local authorities require the name and address of the user to be on file with Twilio to purchase and own a phone number.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAddressResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ListAddressResponse> ListAddress(ListAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Addresses.json"),
            [new TemplateParam("AccountSid", request.AccountSid)],
            [
                new Param("CustomerName", request.CustomerName),
                new Param("FriendlyName", request.FriendlyName),
                new Param("EmergencyEnabled", request.EmergencyEnabled),
                new Param("IsoCountry", request.IsoCountry),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAddressResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// An Address instance resource represents your or your customer's physical location within a country. Around the world, some local authorities require the name and address of the user to be on file with Twilio to purchase and own a phone number.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountAddress"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ApiV2010AccountAddress> UpdateAddress(UpdateAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Addresses/{Sid}.json"),
            [new TemplateParam("AccountSid", request.AccountSid), new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("FriendlyName", request.FriendlyName),
                new Param("CustomerName", request.CustomerName),
                new Param("Street", request.Street),
                new Param("City", request.City),
                new Param("Region", request.Region),
                new Param("PostalCode", request.PostalCode),
                new Param("EmergencyEnabled", request.EmergencyEnabled),
                new Param("AutoCorrectAddress", request.AutoCorrectAddress),
                new Param("StreetSecondary", request.StreetSecondary)),
            JsonResponse.Create<ApiV2010AccountAddress>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
