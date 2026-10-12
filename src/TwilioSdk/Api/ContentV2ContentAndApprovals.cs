using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TwilioSdk.Core;
using TwilioSdk.Core.ErrorResponse;
using TwilioSdk.Core.Exceptions;
using TwilioSdk.Core.Extensions;
using TwilioSdk.Core.Models;
using TwilioSdk.Core.Request;
using TwilioSdk.Core.Response;
using TwilioSdk.Models;
using TwilioSdk.Requests.ContentV2ContentAndApprovals;

namespace TwilioSdk.Api;

public sealed class ContentV2ContentAndApprovals
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ContentV2ContentAndApprovals(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Retrieve a list of Contents with approval statuses belonging to the account used to make the request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListContentAndApprovalsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ListContentAndApprovalsResponse> ListContentAndApprovals2(ListContentAndApprovals2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default2("/v2/ContentAndApprovals"),
            [],
            [
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
                new Param("SortByDate", request.SortByDate),
                new Param("SortByContentName", request.SortByContentName),
                new Param("DateCreatedAfter", request.DateCreatedAfter?.ToIso8601()),
                new Param("DateCreatedBefore", request.DateCreatedBefore?.ToIso8601()),
                new Param("ContentName", request.ContentName),
                new Param("Content", request.Content),
                new Param("Language", request.Language),
                new Param("ContentType", request.ContentType),
                new Param("ChannelEligibility", request.ChannelEligibility),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListContentAndApprovalsResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
