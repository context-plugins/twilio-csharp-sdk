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
using TwilioSdk.Requests.NumbersV2DependentHostedNumberOrder;

namespace TwilioSdk.Api;

public sealed class NumbersV2DependentHostedNumberOrder
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NumbersV2DependentHostedNumberOrder(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Retrieve a list of dependent HostedNumberOrders belonging to the AuthorizationDocument.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDependentHostedNumberOrderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of dependent HostedNumberOrders belonging to the AuthorizationDocument.
    /// </remarks>
    public Task<ListDependentHostedNumberOrderResponse> ListDependentHostedNumberOrder(ListDependentHostedNumberOrderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default5(
                "/v2/HostedNumber/AuthorizationDocuments/{SigningDocumentSid}/DependentHostedNumberOrders"),
            [new TemplateParam("SigningDocumentSid", request.SigningDocumentSid)],
            [
                new Param("Status", request.Status),
                new Param("PhoneNumber", request.PhoneNumber),
                new Param("IncomingPhoneNumberSid", request.IncomingPhoneNumberSid),
                new Param("FriendlyName", request.FriendlyName),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDependentHostedNumberOrderResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
