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
using TwilioSdk.Requests.Api20100401Payment;

namespace TwilioSdk.Api;

public sealed class Api20100401Payment
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Api20100401Payment(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// create an instance of payments. This will start a new payments session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountCallPayments"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// create an instance of payments. This will start a new payments session
    /// </remarks>
    public Task<ApiV2010AccountCallPayments> CreatePayments(CreatePaymentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Calls/{CallSid}/Payments.json"),
            [new TemplateParam("AccountSid", request.AccountSid), new TemplateParam("CallSid", request.CallSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("IdempotencyKey", request.IdempotencyKey),
                new Param("StatusCallback", request.StatusCallback),
                new Param("BankAccountType", request.BankAccountType),
                new Param("ChargeAmount", request.ChargeAmount),
                new Param("Currency", request.Currency),
                new Param("Description", request.Description),
                new Param("Input", request.Input),
                new Param("MinPostalCodeLength", request.MinPostalCodeLength),
                new Param("Parameter", request.Parameter),
                new Param("PaymentConnector", request.PaymentConnector),
                new Param("PaymentMethod", request.PaymentMethod),
                new Param("PostalCode", request.PostalCode),
                new Param("SecurityCode", request.SecurityCode),
                new Param("Timeout", request.Timeout),
                new Param("TokenType", request.TokenType),
                new Param("ValidCardTypes", request.ValidCardTypes),
                new Param("RequireMatchingInputs", request.RequireMatchingInputs),
                new Param("Confirmation", request.Confirmation)),
            JsonResponse.Create<ApiV2010AccountCallPayments>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// update an instance of payments with different phases of payment flows.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountCallPayments"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// update an instance of payments with different phases of payment flows.
    /// </remarks>
    public Task<ApiV2010AccountCallPayments> UpdatePayments(UpdatePaymentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Calls/{CallSid}/Payments/{Sid}.json"),
            [
                new TemplateParam("AccountSid", request.AccountSid),
                new TemplateParam("CallSid", request.CallSid),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("IdempotencyKey", request.IdempotencyKey),
                new Param("StatusCallback", request.StatusCallback),
                new Param("Capture", request.Capture),
                new Param("Status", request.Status)),
            JsonResponse.Create<ApiV2010AccountCallPayments>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
