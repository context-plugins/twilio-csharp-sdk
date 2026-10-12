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
using TwilioSdk.Requests.FlexV1PluginConfigurationApi;

namespace TwilioSdk.Api;

public sealed class FlexV1PluginConfigurationApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal FlexV1PluginConfigurationApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    public Task<FlexV1PluginConfiguration> CreatePluginConfiguration(CreatePluginConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v1/PluginService/Configurations"),
            [],
            [],
            [
                new HeaderParam("Flex-Metadata", request.FlexMetadata),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Name", request.Name),
                new Param("Plugins", request.Plugins),
                new Param("Description", request.Description)),
            JsonResponse.Create<FlexV1PluginConfiguration>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    public Task<FlexV1PluginConfiguration> FetchPluginConfiguration(FetchPluginConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v1/PluginService/Configurations/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Flex-Metadata", request.FlexMetadata)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FlexV1PluginConfiguration>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    public Task<ListPluginConfigurationResponse> ListPluginConfiguration(ListPluginConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v1/PluginService/Configurations"),
            [],
            [
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [new HeaderParam("Flex-Metadata", request.FlexMetadata)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPluginConfigurationResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
