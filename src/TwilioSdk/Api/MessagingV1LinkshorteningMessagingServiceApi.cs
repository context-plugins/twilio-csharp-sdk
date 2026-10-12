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
using TwilioSdk.Requests.MessagingV1LinkshorteningMessagingServiceApi;

namespace TwilioSdk.Api;

public sealed class MessagingV1LinkshorteningMessagingServiceApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MessagingV1LinkshorteningMessagingServiceApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    public Task<MessagingV1LinkshorteningMessagingService> CreateLinkshorteningMessagingService(CreateLinkshorteningMessagingServiceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1("/v1/LinkShortening/Domains/{DomainSid}/MessagingServices/{MessagingServiceSid}"),
            [
                new TemplateParam("DomainSid", request.DomainSid),
                new TemplateParam("MessagingServiceSid", request.MessagingServiceSid),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<MessagingV1LinkshorteningMessagingService>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    public Task DeleteLinkshorteningMessagingService(DeleteLinkshorteningMessagingServiceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1("/v1/LinkShortening/Domains/{DomainSid}/MessagingServices/{MessagingServiceSid}"),
            [
                new TemplateParam("DomainSid", request.DomainSid),
                new TemplateParam("MessagingServiceSid", request.MessagingServiceSid),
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
}
