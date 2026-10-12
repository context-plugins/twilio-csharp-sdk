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
using TwilioSdk.Requests.FlexV1PluginVersions;

namespace TwilioSdk.Api;

public sealed class FlexV1PluginVersions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal FlexV1PluginVersions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    public Task<FlexV1PluginPluginVersion> CreatePluginVersion(CreatePluginVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v1/PluginService/Plugins/{PluginSid}/Versions"),
            [new TemplateParam("PluginSid", request.PluginSid)],
            [],
            [
                new HeaderParam("Flex-Metadata", request.FlexMetadata),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Version", request.Version),
                new Param("PluginUrl", request.PluginUrl),
                new Param("Changelog", request.Changelog),
                new Param("Private", request.Private),
                new Param("CliVersion", request.CliVersion),
                new Param("ValidateStatus", request.ValidateStatus)),
            JsonResponse.Create<FlexV1PluginPluginVersion>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    public Task<FlexV1PluginPluginVersion> FetchPluginVersion(FetchPluginVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v1/PluginService/Plugins/{PluginSid}/Versions/{Sid}"),
            [new TemplateParam("PluginSid", request.PluginSid), new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Flex-Metadata", request.FlexMetadata)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FlexV1PluginPluginVersion>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    public Task<ListPluginVersionResponse> ListPluginVersion(ListPluginVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v1/PluginService/Plugins/{PluginSid}/Versions"),
            [new TemplateParam("PluginSid", request.PluginSid)],
            [
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [new HeaderParam("Flex-Metadata", request.FlexMetadata)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPluginVersionResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
