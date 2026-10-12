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
using TwilioSdk.Requests.VerifyV2Factor;

namespace TwilioSdk.Api;

public sealed class VerifyV2Factor
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal VerifyV2Factor(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete a specific Factor.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a specific Factor.
    /// </remarks>
    public Task DeleteFactor(DeleteFactorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default3("/v2/Services/{ServiceSid}/Entities/{Identity}/Factors/{Sid}"),
            [
                new TemplateParam("ServiceSid", request.ServiceSid),
                new TemplateParam("Identity", request.Identity),
                new TemplateParam("Sid", request.Sid),
            ],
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
    /// Fetch a specific Factor.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="VerifyV2ServiceEntityFactor"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch a specific Factor.
    /// </remarks>
    public Task<VerifyV2ServiceEntityFactor> FetchFactor(FetchFactorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default3("/v2/Services/{ServiceSid}/Entities/{Identity}/Factors/{Sid}"),
            [
                new TemplateParam("ServiceSid", request.ServiceSid),
                new TemplateParam("Identity", request.Identity),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<VerifyV2ServiceEntityFactor>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of all Factors for an Entity.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFactorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of all Factors for an Entity.
    /// </remarks>
    public Task<ListFactorResponse> ListFactor(ListFactorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default3("/v2/Services/{ServiceSid}/Entities/{Identity}/Factors"),
            [new TemplateParam("ServiceSid", request.ServiceSid), new TemplateParam("Identity", request.Identity)],
            [
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFactorResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a specific Factor. This endpoint can be used to Verify a Factor if passed an <c>AuthPayload</c> param.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="VerifyV2ServiceEntityFactor"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a specific Factor. This endpoint can be used to Verify a Factor if passed an <c>AuthPayload</c> param.
    /// </remarks>
    public Task<VerifyV2ServiceEntityFactor> UpdateFactor(UpdateFactorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default3("/v2/Services/{ServiceSid}/Entities/{Identity}/Factors/{Sid}"),
            [
                new TemplateParam("ServiceSid", request.ServiceSid),
                new TemplateParam("Identity", request.Identity),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("AuthPayload", request.AuthPayload),
                new Param("FriendlyName", request.FriendlyName),
                new Param("Config.NotificationToken", request.ConfigNotificationToken),
                new Param("Config.SdkVersion", request.ConfigSdkVersion),
                new Param("Config.TimeStep", request.ConfigTimeStep),
                new Param("Config.Skew", request.ConfigSkew),
                new Param("Config.CodeLength", request.ConfigCodeLength),
                new Param("Config.Alg", request.ConfigAlg),
                new Param("Config.NotificationPlatform", request.ConfigNotificationPlatform)),
            JsonResponse.Create<VerifyV2ServiceEntityFactor>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
