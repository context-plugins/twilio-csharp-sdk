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
using TwilioSdk.Requests.FlexV2WebChannels;

namespace TwilioSdk.Api;

public sealed class FlexV2WebChannels
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal FlexV2WebChannels(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    public Task<FlexV2WebChannel> CreateWebChannel2(CreateWebChannel2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default13("/v2/WebChats"),
            [],
            [],
            [new HeaderParam("Ui-Version", request.UiVersion), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("AddressSid", request.AddressSid),
                new Param("ChatFriendlyName", request.ChatFriendlyName),
                new Param("CustomerFriendlyName", request.CustomerFriendlyName),
                new Param("PreEngagementData", request.PreEngagementData),
                new Param("Identity", request.Identity)),
            JsonResponse.Create<FlexV2WebChannel>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
