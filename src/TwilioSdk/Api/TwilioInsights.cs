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
using TwilioSdk.Requests.TwilioInsights;

namespace TwilioSdk.Api;

/// <summary>
/// Twilio Insights API.
/// </summary>
public sealed class TwilioInsights
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TwilioInsights(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Execute a semantic query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InsightsQueryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateQueryResultsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Execute a semantic query against the Conversations domain.
    /// </remarks>
    public Task<InsightsQueryResponse> CreateQueryResults(CreateQueryResultsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default14("/v3/InsightsDomains/Conversations/Query"),
            [],
            [new Param("pageSize", request.PageSize)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InsightsQueryResponse>(),
            CreateQueryResultsError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fetch Metadata for the Conversations domain
    /// </summary>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InsightsMetadataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="FetchMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch Metadata for the Conversations domain.
    /// </remarks>
    public Task<InsightsMetadataResponse> FetchMetadata(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default14("/v3/InsightsDomains/Conversations/Metadata"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<InsightsMetadataResponse>(),
            FetchMetadataError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fetch semantic query results
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InsightsQueryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="FetchQueryResultsError"/> when the server returns an error response.</exception>
    public Task<InsightsQueryResponse> FetchQueryResults(FetchQueryResultsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default14("/v3/InsightsDomains/Conversations/Query"),
            [],
            [new Param("pageToken", request.PageToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<InsightsQueryResponse>(),
            FetchQueryResultsError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
