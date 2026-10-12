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
using TwilioSdk.Requests.FlexV1FlexFlowApi;

namespace TwilioSdk.Api;

public sealed class FlexV1FlexFlowApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal FlexV1FlexFlowApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Flex Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FlexV1FlexFlow"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<FlexV1FlexFlow> CreateFlexFlow(CreateFlexFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v1/FlexFlows"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("FriendlyName", request.FriendlyName),
                new Param("ChatServiceSid", request.ChatServiceSid),
                new Param("ChannelType", request.ChannelType),
                new Param("ContactIdentity", request.ContactIdentity),
                new Param("Enabled", request.Enabled),
                new Param("IntegrationType", request.IntegrationType),
                new Param("Integration.FlowSid", request.IntegrationFlowSid),
                new Param("Integration.Url", request.IntegrationUrl),
                new Param("Integration.WorkspaceSid", request.IntegrationWorkspaceSid),
                new Param("Integration.WorkflowSid", request.IntegrationWorkflowSid),
                new Param("Integration.Channel", request.IntegrationChannel),
                new Param("Integration.Timeout", request.IntegrationTimeout),
                new Param("Integration.Priority", request.IntegrationPriority),
                new Param("Integration.CreationOnMessage", request.IntegrationCreationOnMessage),
                new Param("LongLived", request.LongLived),
                new Param("JanitorEnabled", request.JanitorEnabled),
                new Param("Integration.RetryCount", request.IntegrationRetryCount)),
            JsonResponse.Create<FlexV1FlexFlow>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Flex Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task DeleteFlexFlow(DeleteFlexFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v1/FlexFlows/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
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
    /// Flex Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FlexV1FlexFlow"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<FlexV1FlexFlow> FetchFlexFlow(FetchFlexFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v1/FlexFlows/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FlexV1FlexFlow>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Flex Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFlexFlowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ListFlexFlowResponse> ListFlexFlow(ListFlexFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v1/FlexFlows"),
            [],
            [
                new Param("FriendlyName", request.FriendlyName),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFlexFlowResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Flex Flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FlexV1FlexFlow"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<FlexV1FlexFlow> UpdateFlexFlow(UpdateFlexFlowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v1/FlexFlows/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("FriendlyName", request.FriendlyName),
                new Param("ChatServiceSid", request.ChatServiceSid),
                new Param("ChannelType", request.ChannelType),
                new Param("ContactIdentity", request.ContactIdentity),
                new Param("Enabled", request.Enabled),
                new Param("IntegrationType", request.IntegrationType),
                new Param("Integration.FlowSid", request.IntegrationFlowSid),
                new Param("Integration.Url", request.IntegrationUrl),
                new Param("Integration.WorkspaceSid", request.IntegrationWorkspaceSid),
                new Param("Integration.WorkflowSid", request.IntegrationWorkflowSid),
                new Param("Integration.Channel", request.IntegrationChannel),
                new Param("Integration.Timeout", request.IntegrationTimeout),
                new Param("Integration.Priority", request.IntegrationPriority),
                new Param("Integration.CreationOnMessage", request.IntegrationCreationOnMessage),
                new Param("LongLived", request.LongLived),
                new Param("JanitorEnabled", request.JanitorEnabled),
                new Param("Integration.RetryCount", request.IntegrationRetryCount)),
            JsonResponse.Create<FlexV1FlexFlow>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
