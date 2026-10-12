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
using TwilioSdk.Requests.Api20100401MachineToMachine;

namespace TwilioSdk.Api;

public sealed class Api20100401MachineToMachine
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Api20100401MachineToMachine(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Available machine-to-machine phone numbers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAvailablePhoneNumberMachineToMachineResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ListAvailablePhoneNumberMachineToMachineResponse> ListAvailablePhoneNumberMachineToMachine(ListAvailablePhoneNumberMachineToMachineRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/2010-04-01/Accounts/{AccountSid}/AvailablePhoneNumbers/{CountryCode}/MachineToMachine.json"),
            [
                new TemplateParam("AccountSid", request.AccountSid),
                new TemplateParam("CountryCode", request.CountryCode),
            ],
            [
                new Param("AreaCode", request.AreaCode),
                new Param("Contains", request.Contains),
                new Param("SmsEnabled", request.SmsEnabled),
                new Param("MmsEnabled", request.MmsEnabled),
                new Param("VoiceEnabled", request.VoiceEnabled),
                new Param("ExcludeAllAddressRequired", request.ExcludeAllAddressRequired),
                new Param("ExcludeLocalAddressRequired", request.ExcludeLocalAddressRequired),
                new Param("ExcludeForeignAddressRequired", request.ExcludeForeignAddressRequired),
                new Param("Beta", request.Beta),
                new Param("NearNumber", request.NearNumber),
                new Param("NearLatLong", request.NearLatLong),
                new Param("Distance", request.Distance),
                new Param("InPostalCode", request.InPostalCode),
                new Param("InRegion", request.InRegion),
                new Param("InRateCenter", request.InRateCenter),
                new Param("InLata", request.InLata),
                new Param("InLocality", request.InLocality),
                new Param("FaxEnabled", request.FaxEnabled),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAvailablePhoneNumberMachineToMachineResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
