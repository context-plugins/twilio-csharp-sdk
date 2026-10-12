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
using TwilioSdk.Requests.VerifyV2NewFactor;

namespace TwilioSdk.Api;

public sealed class VerifyV2NewFactor
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal VerifyV2NewFactor(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new Factor for the Entity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="VerifyV2ServiceEntityNewFactor"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new Factor for the Entity
    /// </remarks>
    public Task<VerifyV2ServiceEntityNewFactor> CreateNewFactor(CreateNewFactorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default3("/v2/Services/{ServiceSid}/Entities/{Identity}/Factors"),
            [new TemplateParam("ServiceSid", request.ServiceSid), new TemplateParam("Identity", request.Identity)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("FriendlyName", request.FriendlyName),
                new Param("FactorType", request.FactorType),
                new Param("Binding.Alg", request.BindingAlg),
                new Param("Binding.PublicKey", request.BindingPublicKey),
                new Param("Config.AppId", request.ConfigAppId),
                new Param("Config.NotificationPlatform", request.ConfigNotificationPlatform),
                new Param("Config.NotificationToken", request.ConfigNotificationToken),
                new Param("Config.SdkVersion", request.ConfigSdkVersion),
                new Param("Binding.Secret", request.BindingSecret),
                new Param("Config.TimeStep", request.ConfigTimeStep),
                new Param("Config.Skew", request.ConfigSkew),
                new Param("Config.CodeLength", request.ConfigCodeLength),
                new Param("Config.Alg", request.ConfigAlg),
                new Param("Metadata", request.Metadata)),
            JsonResponse.Create<VerifyV2ServiceEntityNewFactor>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new Passkeys Factor for the Entity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V2ServicesPasskeysFactorsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new Passkeys Factor for the Entity
    /// </remarks>
    public Task<V2ServicesPasskeysFactorsResponse> CreateNewFactorPasskey(CreateNewFactorPasskeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default3("/v2/Services/{ServiceSid}/Passkeys/Factors"),
            [new TemplateParam("ServiceSid", request.ServiceSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<V2ServicesPasskeysFactorsResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
