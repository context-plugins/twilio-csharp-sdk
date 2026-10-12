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
using TwilioSdk.Requests.TrusthubV1CustomerProfilesChannelEndpointAssignment;

namespace TwilioSdk.Api;

public sealed class TrusthubV1CustomerProfilesChannelEndpointAssignment
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TrusthubV1CustomerProfilesChannelEndpointAssignment(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new Assigned Item.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrusthubV1CustomerProfileCustomerProfileChannelEndpointAssignment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new Assigned Item.
    /// </remarks>
    public Task<TrusthubV1CustomerProfileCustomerProfileChannelEndpointAssignment> CreateCustomerProfileChannelEndpointAssignment(CreateCustomerProfileChannelEndpointAssignmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default9("/v1/CustomerProfiles/{CustomerProfileSid}/ChannelEndpointAssignments"),
            [new TemplateParam("CustomerProfileSid", request.CustomerProfileSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("ChannelEndpointType", request.ChannelEndpointType),
                new Param("ChannelEndpointSid", request.ChannelEndpointSid)),
            JsonResponse.Create<TrusthubV1CustomerProfileCustomerProfileChannelEndpointAssignment>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove an Assignment Item Instance.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove an Assignment Item Instance.
    /// </remarks>
    public Task DeleteCustomerProfileChannelEndpointAssignment(DeleteCustomerProfileChannelEndpointAssignmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default9("/v1/CustomerProfiles/{CustomerProfileSid}/ChannelEndpointAssignments/{Sid}"),
            [
                new TemplateParam("CustomerProfileSid", request.CustomerProfileSid),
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
    /// Fetch specific Assigned Item Instance.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrusthubV1CustomerProfileCustomerProfileChannelEndpointAssignment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch specific Assigned Item Instance.
    /// </remarks>
    public Task<TrusthubV1CustomerProfileCustomerProfileChannelEndpointAssignment> FetchCustomerProfileChannelEndpointAssignment(FetchCustomerProfileChannelEndpointAssignmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default9("/v1/CustomerProfiles/{CustomerProfileSid}/ChannelEndpointAssignments/{Sid}"),
            [
                new TemplateParam("CustomerProfileSid", request.CustomerProfileSid),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TrusthubV1CustomerProfileCustomerProfileChannelEndpointAssignment>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of all Assigned Items for an account.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCustomerProfileChannelEndpointAssignmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of all Assigned Items for an account.
    /// </remarks>
    public Task<ListCustomerProfileChannelEndpointAssignmentResponse> ListCustomerProfileChannelEndpointAssignment(ListCustomerProfileChannelEndpointAssignmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default9("/v1/CustomerProfiles/{CustomerProfileSid}/ChannelEndpointAssignments"),
            [new TemplateParam("CustomerProfileSid", request.CustomerProfileSid)],
            [
                new Param("ChannelEndpointSid", request.ChannelEndpointSid),
                new Param("ChannelEndpointSids", request.ChannelEndpointSids),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCustomerProfileChannelEndpointAssignmentResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
