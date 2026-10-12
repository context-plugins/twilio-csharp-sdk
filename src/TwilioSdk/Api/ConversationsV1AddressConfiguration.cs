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
using TwilioSdk.Requests.ConversationsV1AddressConfiguration;

namespace TwilioSdk.Api;

public sealed class ConversationsV1AddressConfiguration
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConversationsV1AddressConfiguration(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new address configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ConfigurationAddress"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new address configuration
    /// </remarks>
    public Task<ConversationsV1ConfigurationAddress> CreateConfigurationAddress(CreateConfigurationAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Configuration/Addresses"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Type", request.Type),
                new Param("Address", request.Address),
                new Param("FriendlyName", request.FriendlyName),
                new Param("AutoCreation.Enabled", request.AutoCreationEnabled),
                new Param("AutoCreation.Type", request.AutoCreationType),
                new Param("AutoCreation.ConversationServiceSid", request.AutoCreationConversationServiceSid),
                new Param("AutoCreation.WebhookUrl", request.AutoCreationWebhookUrl),
                new Param("AutoCreation.WebhookMethod", request.AutoCreationWebhookMethod),
                new Param("AutoCreation.WebhookFilters", request.AutoCreationWebhookFilters),
                new Param("AutoCreation.StudioFlowSid", request.AutoCreationStudioFlowSid),
                new Param("AutoCreation.StudioRetryCount", request.AutoCreationStudioRetryCount),
                new Param("AddressCountry", request.AddressCountry)),
            JsonResponse.Create<ConversationsV1ConfigurationAddress>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove an existing address configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove an existing address configuration
    /// </remarks>
    public Task DeleteConfigurationAddress(DeleteConfigurationAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Configuration/Addresses/{Sid}"),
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
    /// Fetch an address configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ConfigurationAddress"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch an address configuration
    /// </remarks>
    public Task<ConversationsV1ConfigurationAddress> FetchConfigurationAddress(FetchConfigurationAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Configuration/Addresses/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConversationsV1ConfigurationAddress>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a list of address configurations for an account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConfigurationAddressResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of address configurations for an account
    /// </remarks>
    public Task<ListConfigurationAddressResponse> ListConfigurationAddress(ListConfigurationAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Configuration/Addresses"),
            [],
            [
                new Param("Type", request.Type),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConfigurationAddressResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an existing address configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationsV1ConfigurationAddress"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing address configuration
    /// </remarks>
    public Task<ConversationsV1ConfigurationAddress> UpdateConfigurationAddress(UpdateConfigurationAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default7("/v1/Configuration/Addresses/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("FriendlyName", request.FriendlyName),
                new Param("AutoCreation.Enabled", request.AutoCreationEnabled),
                new Param("AutoCreation.Type", request.AutoCreationType),
                new Param("AutoCreation.ConversationServiceSid", request.AutoCreationConversationServiceSid),
                new Param("AutoCreation.WebhookUrl", request.AutoCreationWebhookUrl),
                new Param("AutoCreation.WebhookMethod", request.AutoCreationWebhookMethod),
                new Param("AutoCreation.WebhookFilters", request.AutoCreationWebhookFilters),
                new Param("AutoCreation.StudioFlowSid", request.AutoCreationStudioFlowSid),
                new Param("AutoCreation.StudioRetryCount", request.AutoCreationStudioRetryCount)),
            JsonResponse.Create<ConversationsV1ConfigurationAddress>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
