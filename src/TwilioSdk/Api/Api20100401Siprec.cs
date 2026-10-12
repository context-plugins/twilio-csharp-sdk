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
using TwilioSdk.Requests.Api20100401Siprec;

namespace TwilioSdk.Api;

public sealed class Api20100401Siprec
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Api20100401Siprec(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a Siprec
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountCallSiprec"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a Siprec
    /// </remarks>
    public Task<ApiV2010AccountCallSiprec> CreateSiprec(CreateSiprecRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Calls/{CallSid}/Siprec.json"),
            [new TemplateParam("AccountSid", request.AccountSid), new TemplateParam("CallSid", request.CallSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Name", request.Name),
                new Param("ConnectorName", request.ConnectorName),
                new Param("Track", request.Track),
                new Param("StatusCallback", request.StatusCallback),
                new Param("StatusCallbackMethod", request.StatusCallbackMethod),
                new Param("Parameter1.Name", request.Parameter1Name),
                new Param("Parameter1.Value", request.Parameter1Value),
                new Param("Parameter2.Name", request.Parameter2Name),
                new Param("Parameter2.Value", request.Parameter2Value),
                new Param("Parameter3.Name", request.Parameter3Name),
                new Param("Parameter3.Value", request.Parameter3Value),
                new Param("Parameter4.Name", request.Parameter4Name),
                new Param("Parameter4.Value", request.Parameter4Value),
                new Param("Parameter5.Name", request.Parameter5Name),
                new Param("Parameter5.Value", request.Parameter5Value),
                new Param("Parameter6.Name", request.Parameter6Name),
                new Param("Parameter6.Value", request.Parameter6Value),
                new Param("Parameter7.Name", request.Parameter7Name),
                new Param("Parameter7.Value", request.Parameter7Value),
                new Param("Parameter8.Name", request.Parameter8Name),
                new Param("Parameter8.Value", request.Parameter8Value),
                new Param("Parameter9.Name", request.Parameter9Name),
                new Param("Parameter9.Value", request.Parameter9Value),
                new Param("Parameter10.Name", request.Parameter10Name),
                new Param("Parameter10.Value", request.Parameter10Value),
                new Param("Parameter11.Name", request.Parameter11Name),
                new Param("Parameter11.Value", request.Parameter11Value),
                new Param("Parameter12.Name", request.Parameter12Name),
                new Param("Parameter12.Value", request.Parameter12Value),
                new Param("Parameter13.Name", request.Parameter13Name),
                new Param("Parameter13.Value", request.Parameter13Value),
                new Param("Parameter14.Name", request.Parameter14Name),
                new Param("Parameter14.Value", request.Parameter14Value),
                new Param("Parameter15.Name", request.Parameter15Name),
                new Param("Parameter15.Value", request.Parameter15Value),
                new Param("Parameter16.Name", request.Parameter16Name),
                new Param("Parameter16.Value", request.Parameter16Value),
                new Param("Parameter17.Name", request.Parameter17Name),
                new Param("Parameter17.Value", request.Parameter17Value),
                new Param("Parameter18.Name", request.Parameter18Name),
                new Param("Parameter18.Value", request.Parameter18Value),
                new Param("Parameter19.Name", request.Parameter19Name),
                new Param("Parameter19.Value", request.Parameter19Value),
                new Param("Parameter20.Name", request.Parameter20Name),
                new Param("Parameter20.Value", request.Parameter20Value),
                new Param("Parameter21.Name", request.Parameter21Name),
                new Param("Parameter21.Value", request.Parameter21Value),
                new Param("Parameter22.Name", request.Parameter22Name),
                new Param("Parameter22.Value", request.Parameter22Value),
                new Param("Parameter23.Name", request.Parameter23Name),
                new Param("Parameter23.Value", request.Parameter23Value),
                new Param("Parameter24.Name", request.Parameter24Name),
                new Param("Parameter24.Value", request.Parameter24Value),
                new Param("Parameter25.Name", request.Parameter25Name),
                new Param("Parameter25.Value", request.Parameter25Value),
                new Param("Parameter26.Name", request.Parameter26Name),
                new Param("Parameter26.Value", request.Parameter26Value),
                new Param("Parameter27.Name", request.Parameter27Name),
                new Param("Parameter27.Value", request.Parameter27Value),
                new Param("Parameter28.Name", request.Parameter28Name),
                new Param("Parameter28.Value", request.Parameter28Value),
                new Param("Parameter29.Name", request.Parameter29Name),
                new Param("Parameter29.Value", request.Parameter29Value),
                new Param("Parameter30.Name", request.Parameter30Name),
                new Param("Parameter30.Value", request.Parameter30Value),
                new Param("Parameter31.Name", request.Parameter31Name),
                new Param("Parameter31.Value", request.Parameter31Value),
                new Param("Parameter32.Name", request.Parameter32Name),
                new Param("Parameter32.Value", request.Parameter32Value),
                new Param("Parameter33.Name", request.Parameter33Name),
                new Param("Parameter33.Value", request.Parameter33Value),
                new Param("Parameter34.Name", request.Parameter34Name),
                new Param("Parameter34.Value", request.Parameter34Value),
                new Param("Parameter35.Name", request.Parameter35Name),
                new Param("Parameter35.Value", request.Parameter35Value),
                new Param("Parameter36.Name", request.Parameter36Name),
                new Param("Parameter36.Value", request.Parameter36Value),
                new Param("Parameter37.Name", request.Parameter37Name),
                new Param("Parameter37.Value", request.Parameter37Value),
                new Param("Parameter38.Name", request.Parameter38Name),
                new Param("Parameter38.Value", request.Parameter38Value),
                new Param("Parameter39.Name", request.Parameter39Name),
                new Param("Parameter39.Value", request.Parameter39Value),
                new Param("Parameter40.Name", request.Parameter40Name),
                new Param("Parameter40.Value", request.Parameter40Value),
                new Param("Parameter41.Name", request.Parameter41Name),
                new Param("Parameter41.Value", request.Parameter41Value),
                new Param("Parameter42.Name", request.Parameter42Name),
                new Param("Parameter42.Value", request.Parameter42Value),
                new Param("Parameter43.Name", request.Parameter43Name),
                new Param("Parameter43.Value", request.Parameter43Value),
                new Param("Parameter44.Name", request.Parameter44Name),
                new Param("Parameter44.Value", request.Parameter44Value),
                new Param("Parameter45.Name", request.Parameter45Name),
                new Param("Parameter45.Value", request.Parameter45Value),
                new Param("Parameter46.Name", request.Parameter46Name),
                new Param("Parameter46.Value", request.Parameter46Value),
                new Param("Parameter47.Name", request.Parameter47Name),
                new Param("Parameter47.Value", request.Parameter47Value),
                new Param("Parameter48.Name", request.Parameter48Name),
                new Param("Parameter48.Value", request.Parameter48Value),
                new Param("Parameter49.Name", request.Parameter49Name),
                new Param("Parameter49.Value", request.Parameter49Value),
                new Param("Parameter50.Name", request.Parameter50Name),
                new Param("Parameter50.Value", request.Parameter50Value),
                new Param("Parameter51.Name", request.Parameter51Name),
                new Param("Parameter51.Value", request.Parameter51Value),
                new Param("Parameter52.Name", request.Parameter52Name),
                new Param("Parameter52.Value", request.Parameter52Value),
                new Param("Parameter53.Name", request.Parameter53Name),
                new Param("Parameter53.Value", request.Parameter53Value),
                new Param("Parameter54.Name", request.Parameter54Name),
                new Param("Parameter54.Value", request.Parameter54Value),
                new Param("Parameter55.Name", request.Parameter55Name),
                new Param("Parameter55.Value", request.Parameter55Value),
                new Param("Parameter56.Name", request.Parameter56Name),
                new Param("Parameter56.Value", request.Parameter56Value),
                new Param("Parameter57.Name", request.Parameter57Name),
                new Param("Parameter57.Value", request.Parameter57Value),
                new Param("Parameter58.Name", request.Parameter58Name),
                new Param("Parameter58.Value", request.Parameter58Value),
                new Param("Parameter59.Name", request.Parameter59Name),
                new Param("Parameter59.Value", request.Parameter59Value),
                new Param("Parameter60.Name", request.Parameter60Name),
                new Param("Parameter60.Value", request.Parameter60Value),
                new Param("Parameter61.Name", request.Parameter61Name),
                new Param("Parameter61.Value", request.Parameter61Value),
                new Param("Parameter62.Name", request.Parameter62Name),
                new Param("Parameter62.Value", request.Parameter62Value),
                new Param("Parameter63.Name", request.Parameter63Name),
                new Param("Parameter63.Value", request.Parameter63Value),
                new Param("Parameter64.Name", request.Parameter64Name),
                new Param("Parameter64.Value", request.Parameter64Value),
                new Param("Parameter65.Name", request.Parameter65Name),
                new Param("Parameter65.Value", request.Parameter65Value),
                new Param("Parameter66.Name", request.Parameter66Name),
                new Param("Parameter66.Value", request.Parameter66Value),
                new Param("Parameter67.Name", request.Parameter67Name),
                new Param("Parameter67.Value", request.Parameter67Value),
                new Param("Parameter68.Name", request.Parameter68Name),
                new Param("Parameter68.Value", request.Parameter68Value),
                new Param("Parameter69.Name", request.Parameter69Name),
                new Param("Parameter69.Value", request.Parameter69Value),
                new Param("Parameter70.Name", request.Parameter70Name),
                new Param("Parameter70.Value", request.Parameter70Value),
                new Param("Parameter71.Name", request.Parameter71Name),
                new Param("Parameter71.Value", request.Parameter71Value),
                new Param("Parameter72.Name", request.Parameter72Name),
                new Param("Parameter72.Value", request.Parameter72Value),
                new Param("Parameter73.Name", request.Parameter73Name),
                new Param("Parameter73.Value", request.Parameter73Value),
                new Param("Parameter74.Name", request.Parameter74Name),
                new Param("Parameter74.Value", request.Parameter74Value),
                new Param("Parameter75.Name", request.Parameter75Name),
                new Param("Parameter75.Value", request.Parameter75Value),
                new Param("Parameter76.Name", request.Parameter76Name),
                new Param("Parameter76.Value", request.Parameter76Value),
                new Param("Parameter77.Name", request.Parameter77Name),
                new Param("Parameter77.Value", request.Parameter77Value),
                new Param("Parameter78.Name", request.Parameter78Name),
                new Param("Parameter78.Value", request.Parameter78Value),
                new Param("Parameter79.Name", request.Parameter79Name),
                new Param("Parameter79.Value", request.Parameter79Value),
                new Param("Parameter80.Name", request.Parameter80Name),
                new Param("Parameter80.Value", request.Parameter80Value),
                new Param("Parameter81.Name", request.Parameter81Name),
                new Param("Parameter81.Value", request.Parameter81Value),
                new Param("Parameter82.Name", request.Parameter82Name),
                new Param("Parameter82.Value", request.Parameter82Value),
                new Param("Parameter83.Name", request.Parameter83Name),
                new Param("Parameter83.Value", request.Parameter83Value),
                new Param("Parameter84.Name", request.Parameter84Name),
                new Param("Parameter84.Value", request.Parameter84Value),
                new Param("Parameter85.Name", request.Parameter85Name),
                new Param("Parameter85.Value", request.Parameter85Value),
                new Param("Parameter86.Name", request.Parameter86Name),
                new Param("Parameter86.Value", request.Parameter86Value),
                new Param("Parameter87.Name", request.Parameter87Name),
                new Param("Parameter87.Value", request.Parameter87Value),
                new Param("Parameter88.Name", request.Parameter88Name),
                new Param("Parameter88.Value", request.Parameter88Value),
                new Param("Parameter89.Name", request.Parameter89Name),
                new Param("Parameter89.Value", request.Parameter89Value),
                new Param("Parameter90.Name", request.Parameter90Name),
                new Param("Parameter90.Value", request.Parameter90Value),
                new Param("Parameter91.Name", request.Parameter91Name),
                new Param("Parameter91.Value", request.Parameter91Value),
                new Param("Parameter92.Name", request.Parameter92Name),
                new Param("Parameter92.Value", request.Parameter92Value),
                new Param("Parameter93.Name", request.Parameter93Name),
                new Param("Parameter93.Value", request.Parameter93Value),
                new Param("Parameter94.Name", request.Parameter94Name),
                new Param("Parameter94.Value", request.Parameter94Value),
                new Param("Parameter95.Name", request.Parameter95Name),
                new Param("Parameter95.Value", request.Parameter95Value),
                new Param("Parameter96.Name", request.Parameter96Name),
                new Param("Parameter96.Value", request.Parameter96Value),
                new Param("Parameter97.Name", request.Parameter97Name),
                new Param("Parameter97.Value", request.Parameter97Value),
                new Param("Parameter98.Name", request.Parameter98Name),
                new Param("Parameter98.Value", request.Parameter98Value),
                new Param("Parameter99.Name", request.Parameter99Name),
                new Param("Parameter99.Value", request.Parameter99Value)),
            JsonResponse.Create<ApiV2010AccountCallSiprec>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop a Siprec using either the SID of the Siprec resource or the <c>name</c> used when creating the resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2010AccountCallSiprec"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stop a Siprec using either the SID of the Siprec resource or the <c>name</c> used when creating the resource
    /// </remarks>
    public Task<ApiV2010AccountCallSiprec> UpdateSiprec(UpdateSiprecRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2010-04-01/Accounts/{AccountSid}/Calls/{CallSid}/Siprec/{Sid}.json"),
            [
                new TemplateParam("AccountSid", request.AccountSid),
                new TemplateParam("CallSid", request.CallSid),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("Status", request.Status)),
            JsonResponse.Create<ApiV2010AccountCallSiprec>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
