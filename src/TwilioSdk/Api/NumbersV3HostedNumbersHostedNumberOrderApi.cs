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
using TwilioSdk.Requests.NumbersV3HostedNumbersHostedNumberOrderApi;

namespace TwilioSdk.Api;

public sealed class NumbersV3HostedNumbersHostedNumberOrderApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NumbersV3HostedNumbersHostedNumberOrderApi(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NumbersV3HostedNumbersHostedNumberOrder"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<NumbersV3HostedNumbersHostedNumberOrder> CreateHostedNumbersHostedNumberOrder(CreateHostedNumbersHostedNumberOrderOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default5("/v3/HostedNumbers/HostedNumberOrders"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("phoneNumber", request.PhoneNumber),
                new Param("smsCapability", request.SmsCapability),
                new Param("accountSid", request.AccountSid),
                new Param("friendlyName", request.FriendlyName),
                new Param("uniqueName", request.UniqueName),
                new Param("ccEmails", request.CcEmails),
                new Param("smsUrl", request.SmsUrl),
                new Param("smsMethod", request.SmsMethod),
                new Param("smsFallbackUrl", request.SmsFallbackUrl),
                new Param("smsFallbackMethod", request.SmsFallbackMethod),
                new Param("statusCallbackUrl", request.StatusCallbackUrl),
                new Param("statusCallbackMethod", request.StatusCallbackMethod),
                new Param("smsApplicationSid", request.SmsApplicationSid),
                new Param("addressSid", request.AddressSid),
                new Param("email", request.Email),
                new Param("verificationType", request.VerificationType),
                new Param("verificationDocumentSid", request.VerificationDocumentSid)),
            JsonResponse.Create<NumbersV3HostedNumbersHostedNumberOrder>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
