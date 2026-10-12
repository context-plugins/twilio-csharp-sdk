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
using TwilioSdk.Requests.LookupsV2PhoneNumber;

namespace TwilioSdk.Api;

public sealed class LookupsV2PhoneNumber
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LookupsV2PhoneNumber(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Full API documentation: https://www.twilio.com/docs/lookup/v2-api
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="LookupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The Lookup API allows you to query information on a phone number so that you can make a trusted interaction with your user
    /// </remarks>
    public Task<LookupResponse> FetchPhoneNumber3(FetchPhoneNumber3Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default4("/v2/PhoneNumbers/{PhoneNumber}"),
            [new TemplateParam("PhoneNumber", request.PhoneNumber)],
            [
                new Param("Fields", request.Fields),
                new Param("CountryCode", request.CountryCode),
                new Param("FirstName", request.FirstName),
                new Param("LastName", request.LastName),
                new Param("AddressLine1", request.AddressLine1),
                new Param("AddressLine2", request.AddressLine2),
                new Param("City", request.City),
                new Param("State", request.State),
                new Param("PostalCode", request.PostalCode),
                new Param("AddressCountryCode", request.AddressCountryCode),
                new Param("NationalId", request.NationalId),
                new Param("DateOfBirth", request.DateOfBirth),
                new Param("LastVerifiedDate", request.LastVerifiedDate),
                new Param("VerificationSid", request.VerificationSid),
                new Param("PartnerSubId", request.PartnerSubId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<LookupResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
