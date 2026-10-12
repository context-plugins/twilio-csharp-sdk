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
using TwilioSdk.Requests.ConversationsV2ConfigurationApi;

namespace TwilioSdk.Api;

/// <summary>
/// A conversation configuration is the top-level object in Conversation Orchestrator. It contains the settings that define how Conversation Orchestrator captures traffic and connects to other services.
/// </summary>
public sealed class ConversationsV2ConfigurationApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConversationsV2ConfigurationApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV2OperationAccepted"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new Configuration
    /// </remarks>
    public Task<ConversationsV2OperationAccepted> CreateConfiguration(CreateConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/ControlPlane/Configurations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ConversationsV2OperationAccepted>(),
            CreateConfigurationError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV2OperationAccepted"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a Configuration
    /// </remarks>
    public Task<ConversationsV2OperationAccepted> DeleteConfiguration(DeleteConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/ControlPlane/Configurations/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV2OperationAccepted>(),
            DeleteConfigurationError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fetch Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV2Configuration"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="FetchConfiguration2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a Configuration.
    /// </remarks>
    public Task<ConversationsV2Configuration> FetchConfiguration2(FetchConfiguration2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/ControlPlane/Configurations/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV2Configuration>(),
            FetchConfiguration2Error.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V2ControlPlaneConfigurationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of Configurations.
    /// </remarks>
    public Task<V2ControlPlaneConfigurationsResponse> ListConfiguration(ListConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/ControlPlane/Configurations"),
            [],
            [
                new Param("pageSize", request.PageSize),
                new Param("pageToken", request.PageToken),
                new Param("memoryStoreId", request.MemoryStoreId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V2ControlPlaneConfigurationsResponse>(),
            ListConfigurationError.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV2OperationAccepted"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateConfiguration2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing Configuration
    /// </remarks>
    public Task<ConversationsV2OperationAccepted> UpdateConfiguration2(UpdateConfiguration2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v2/ControlPlane/Configurations/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ConversationsV2OperationAccepted>(),
            UpdateConfiguration2Error.Response,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
