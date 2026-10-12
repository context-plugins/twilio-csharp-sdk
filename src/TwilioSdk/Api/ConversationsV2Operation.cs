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
using TwilioSdk.Requests.ConversationsV2Operation;

namespace TwilioSdk.Api;

/// <summary>
/// Poll the status of a long-running operation.
/// </summary>
public sealed class ConversationsV2Operation
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConversationsV2Operation(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Operation Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV2OperationStatus"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="FetchOperationStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve the current status of a long-running operation.
    /// Operations progress through: PENDING -&gt; RUNNING -&gt; COMPLETED or FAILED.
    /// </remarks>
    public Task<ConversationsV2OperationStatus> FetchOperationStatus(FetchOperationStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/ControlPlane/Operations/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV2OperationStatus>(),
            FetchOperationStatusError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
