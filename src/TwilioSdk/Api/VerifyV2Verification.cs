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
using TwilioSdk.Errors;
using TwilioSdk.Models;
using TwilioSdk.Requests.VerifyV2Verification;

namespace TwilioSdk.Api;

public sealed class VerifyV2Verification
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal VerifyV2Verification(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new Verification using a Service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="VerifyV2ServiceVerification"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateVerificationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new Verification using a Service
    /// </remarks>
    public Task<VerifyV2ServiceVerification> CreateVerification(CreateVerificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default3("/v2/Services/{ServiceSid}/Verifications"),
            [new TemplateParam("ServiceSid", request.ServiceSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("To", request.To),
                new Param("Channel", request.Channel),
                new Param("CustomFriendlyName", request.CustomFriendlyName),
                new Param("CustomMessage", request.CustomMessage),
                new Param("SendDigits", request.SendDigits),
                new Param("Locale", request.Locale),
                new Param("CustomCode", request.CustomCode),
                new Param("Amount", request.Amount),
                new Param("Payee", request.Payee),
                new Param("RateLimits", request.RateLimits),
                new Param("ChannelConfiguration", request.ChannelConfiguration),
                new Param("AppHash", request.AppHash),
                new Param("TemplateSid", request.TemplateSid),
                new Param("TemplateCustomSubstitutions", request.TemplateCustomSubstitutions),
                new Param("DeviceIp", request.DeviceIp),
                new Param("EnableSnaClientToken", request.EnableSnaClientToken),
                new Param("RiskCheck", request.RiskCheck),
                new Param("Tags", request.Tags)),
            JsonResponse.Create<VerifyV2ServiceVerification>(),
            CreateVerificationError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fetch a specific Verification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="VerifyV2ServiceVerification"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch a specific Verification
    /// </remarks>
    public Task<VerifyV2ServiceVerification> FetchVerification(FetchVerificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default3("/v2/Services/{ServiceSid}/Verifications/{Sid}"),
            [new TemplateParam("ServiceSid", request.ServiceSid), new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<VerifyV2ServiceVerification>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a Verification status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="VerifyV2ServiceVerification"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a Verification status
    /// </remarks>
    public Task<VerifyV2ServiceVerification> UpdateVerification(UpdateVerificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default3("/v2/Services/{ServiceSid}/Verifications/{Sid}"),
            [new TemplateParam("ServiceSid", request.ServiceSid), new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("Status", request.Status)),
            JsonResponse.Create<VerifyV2ServiceVerification>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
