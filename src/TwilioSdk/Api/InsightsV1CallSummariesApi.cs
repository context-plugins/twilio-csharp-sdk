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
using TwilioSdk.Requests.InsightsV1CallSummariesApi;

namespace TwilioSdk.Api;

public sealed class InsightsV1CallSummariesApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal InsightsV1CallSummariesApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get a list of Call Summaries.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCallSummariesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of Call Summaries.
    /// </remarks>
    public Task<ListCallSummariesResponse> ListCallSummaries(ListCallSummariesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default14("/v1/Voice/Summaries"),
            [],
            [
                new Param("From", request.From),
                new Param("To", request.To),
                new Param("FromCarrier", request.FromCarrier),
                new Param("ToCarrier", request.ToCarrier),
                new Param("FromCountryCode", request.FromCountryCode),
                new Param("ToCountryCode", request.ToCountryCode),
                new Param("VerifiedCaller", request.VerifiedCaller),
                new Param("HasTag", request.HasTag),
                new Param("StartTime", request.StartTime),
                new Param("EndTime", request.EndTime),
                new Param("CallType", request.CallType),
                new Param("CallState", request.CallState),
                new Param("Direction", request.Direction),
                new Param("ProcessingState", request.ProcessingState),
                new Param("SortBy", request.SortBy),
                new Param("Subaccount", request.Subaccount),
                new Param("AbnormalSession", request.AbnormalSession),
                new Param("AnsweredBy", request.AnsweredBy),
                new Param("AnsweredByAnnotation", request.AnsweredByAnnotation),
                new Param("ConnectivityIssueAnnotation", request.ConnectivityIssueAnnotation),
                new Param("QualityIssueAnnotation", request.QualityIssueAnnotation),
                new Param("SpamAnnotation", request.SpamAnnotation),
                new Param("CallScoreAnnotation", request.CallScoreAnnotation),
                new Param("BrandedEnabled", request.BrandedEnabled),
                new Param("VoiceIntegrityEnabled", request.VoiceIntegrityEnabled),
                new Param("BrandedBundleSid", request.BrandedBundleSid),
                new Param("BrandedLogo", request.BrandedLogo),
                new Param("BrandedType", request.BrandedType),
                new Param("BrandedUseCase", request.BrandedUseCase),
                new Param("BrandedCallReason", request.BrandedCallReason),
                new Param("VoiceIntegrityBundleSid", request.VoiceIntegrityBundleSid),
                new Param("VoiceIntegrityUseCase", request.VoiceIntegrityUseCase),
                new Param("BusinessProfileIdentity", request.BusinessProfileIdentity),
                new Param("BusinessProfileIndustry", request.BusinessProfileIndustry),
                new Param("BusinessProfileBundleSid", request.BusinessProfileBundleSid),
                new Param("BusinessProfileType", request.BusinessProfileType),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCallSummariesResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
