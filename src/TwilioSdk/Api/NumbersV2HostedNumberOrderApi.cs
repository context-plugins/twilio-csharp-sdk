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
using TwilioSdk.Requests.NumbersV2HostedNumberOrderApi;

namespace TwilioSdk.Api;

public sealed class NumbersV2HostedNumberOrderApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NumbersV2HostedNumberOrderApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Host a phone number's capability on Twilio's platform.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NumbersV2HostedNumberOrder"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Host a phone number's capability on Twilio's platform.
    /// </remarks>
    public Task<NumbersV2HostedNumberOrder> CreateHostedNumberOrder(CreateHostedNumberOrderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default5("/v2/HostedNumber/Orders"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("PhoneNumber", request.PhoneNumber),
                new Param("ContactPhoneNumber", request.ContactPhoneNumber),
                new Param("AddressSid", request.AddressSid),
                new Param("Email", request.Email),
                new Param("AccountSid", request.AccountSid),
                new Param("FriendlyName", request.FriendlyName),
                new Param("CcEmails", request.CcEmails),
                new Param("SmsUrl", request.SmsUrl),
                new Param("SmsMethod", request.SmsMethod),
                new Param("SmsFallbackUrl", request.SmsFallbackUrl),
                new Param("SmsCapability", request.SmsCapability),
                new Param("SmsFallbackMethod", request.SmsFallbackMethod),
                new Param("StatusCallbackUrl", request.StatusCallbackUrl),
                new Param("StatusCallbackMethod", request.StatusCallbackMethod),
                new Param("SmsApplicationSid", request.SmsApplicationSid),
                new Param("ContactTitle", request.ContactTitle)),
            JsonResponse.Create<NumbersV2HostedNumberOrder>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel the HostedNumberOrder (only available when the status is in <c>received</c>).
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancel the HostedNumberOrder (only available when the status is in <c>received</c>).
    /// </remarks>
    public Task DeleteHostedNumberOrder(DeleteHostedNumberOrderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default5("/v2/HostedNumber/Orders/{Sid}"),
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
    /// Fetch a specific HostedNumberOrder.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NumbersV2HostedNumberOrder"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch a specific HostedNumberOrder.
    /// </remarks>
    public Task<NumbersV2HostedNumberOrder> FetchHostedNumberOrder(FetchHostedNumberOrderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default5("/v2/HostedNumber/Orders/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<NumbersV2HostedNumberOrder>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of HostedNumberOrders belonging to the account initiating the request.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListHostedNumberOrderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of HostedNumberOrders belonging to the account initiating the request.
    /// </remarks>
    public Task<ListHostedNumberOrderResponse> ListHostedNumberOrder(ListHostedNumberOrderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default5("/v2/HostedNumber/Orders"),
            [],
            [
                new Param("Status", request.Status),
                new Param("SmsCapability", request.SmsCapability),
                new Param("PhoneNumber", request.PhoneNumber),
                new Param("IncomingPhoneNumberSid", request.IncomingPhoneNumberSid),
                new Param("FriendlyName", request.FriendlyName),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListHostedNumberOrderResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Updates a specific HostedNumberOrder.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NumbersV2HostedNumberOrder"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a specific HostedNumberOrder.
    /// </remarks>
    public Task<NumbersV2HostedNumberOrder> UpdateHostedNumberOrder(UpdateHostedNumberOrderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default5("/v2/HostedNumber/Orders/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Status", request.Status),
                new Param("VerificationCallDelay", request.VerificationCallDelay),
                new Param("VerificationCallExtension", request.VerificationCallExtension)),
            JsonResponse.Create<NumbersV2HostedNumberOrder>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
