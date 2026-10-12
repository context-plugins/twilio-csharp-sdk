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
using TwilioSdk.Requests.FlexV1ConfiguredPlugin;

namespace TwilioSdk.Api;

public sealed class FlexV1ConfiguredPlugin
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal FlexV1ConfiguredPlugin(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    public Task<FlexV1PluginConfigurationConfiguredPlugin> FetchConfiguredPlugin(FetchConfiguredPluginRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v1/PluginService/Configurations/{ConfigurationSid}/Plugins/{PluginSid}"),
            [
                new TemplateParam("ConfigurationSid", request.ConfigurationSid),
                new TemplateParam("PluginSid", request.PluginSid),
            ],
            [],
            [new HeaderParam("Flex-Metadata", request.FlexMetadata)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FlexV1PluginConfigurationConfiguredPlugin>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    public Task<ListConfiguredPluginResponse> ListConfiguredPlugin(ListConfiguredPluginRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v1/PluginService/Configurations/{ConfigurationSid}/Plugins"),
            [new TemplateParam("ConfigurationSid", request.ConfigurationSid)],
            [
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [new HeaderParam("Flex-Metadata", request.FlexMetadata)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConfiguredPluginResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
