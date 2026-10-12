using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TwilioSdk.Core;
using TwilioSdk.Core.Exceptions;
using TwilioSdk.Core.Models;
using TwilioSdk.Core.Request;
using TwilioSdk.Core.Response;
using TwilioSdk.Errors;
using TwilioSdk.Models;
using TwilioSdk.Requests.NumbersV1SenderIdRegistrationEmbeddedSession;

namespace TwilioSdk.Api;

public sealed class NumbersV1SenderIdRegistrationEmbeddedSession
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NumbersV1SenderIdRegistrationEmbeddedSession(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Embedded Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NumbersV1CreateEmbeddedSessionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSenderIdRegistrationEmbeddedSessionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new embedded Persona inquiry session for an existing registration in DRAFT or TWILIO_REJECTED status. Use this to resume an incomplete registration or resubmit a rejected one.
    /// </remarks>
    public Task<NumbersV1CreateEmbeddedSessionResponse> CreateSenderIdRegistrationEmbeddedSession(CreateSenderIdRegistrationEmbeddedSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default5("/v1/SenderIdRegistrations/{BundleSid}/EmbeddedSessions"),
            [new TemplateParam("BundleSid", request.BundleSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<NumbersV1CreateEmbeddedSessionResponse>(),
            CreateSenderIdRegistrationEmbeddedSessionError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
