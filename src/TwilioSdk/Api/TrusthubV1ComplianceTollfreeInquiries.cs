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
using TwilioSdk.Requests.TrusthubV1ComplianceTollfreeInquiries;

namespace TwilioSdk.Api;

public sealed class TrusthubV1ComplianceTollfreeInquiries
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TrusthubV1ComplianceTollfreeInquiries(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new Compliance Tollfree Verification Inquiry for the authenticated account. This is necessary to start a new embedded session.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrusthubV1ComplianceTollfreeInquiry"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new Compliance Tollfree Verification Inquiry for the authenticated account. This is necessary to start a new embedded session.
    /// </remarks>
    public Task<TrusthubV1ComplianceTollfreeInquiry> CreateComplianceTollfreeInquiry(CreateComplianceTollfreeInquiryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default9("/v1/ComplianceInquiries/Tollfree/Initialize"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("TollfreePhoneNumber", request.TollfreePhoneNumber),
                new Param("NotificationEmail", request.NotificationEmail),
                new Param("CustomerProfileSid", request.CustomerProfileSid),
                new Param("BusinessName", request.BusinessName),
                new Param("BusinessWebsite", request.BusinessWebsite),
                new Param("UseCaseCategories", request.UseCaseCategories),
                new Param("UseCaseSummary", request.UseCaseSummary),
                new Param("ProductionMessageSample", request.ProductionMessageSample),
                new Param("OptInImageUrls", request.OptInImageUrls),
                new Param("OptInType", request.OptInType),
                new Param("MessageVolume", request.MessageVolume),
                new Param("BusinessStreetAddress", request.BusinessStreetAddress),
                new Param("BusinessStreetAddress2", request.BusinessStreetAddress2),
                new Param("BusinessCity", request.BusinessCity),
                new Param("BusinessStateProvinceRegion", request.BusinessStateProvinceRegion),
                new Param("BusinessPostalCode", request.BusinessPostalCode),
                new Param("BusinessCountry", request.BusinessCountry),
                new Param("AdditionalInformation", request.AdditionalInformation),
                new Param("BusinessContactFirstName", request.BusinessContactFirstName),
                new Param("BusinessContactLastName", request.BusinessContactLastName),
                new Param("BusinessContactEmail", request.BusinessContactEmail),
                new Param("BusinessContactPhone", request.BusinessContactPhone),
                new Param("ThemeSetId", request.ThemeSetId),
                new Param("SkipMessagingUseCase", request.SkipMessagingUseCase),
                new Param("BusinessRegistrationNumber", request.BusinessRegistrationNumber),
                new Param("BusinessRegistrationAuthority", request.BusinessRegistrationAuthority),
                new Param("BusinessRegistrationCountry", request.BusinessRegistrationCountry),
                new Param("BusinessType", request.BusinessType),
                new Param("DoingBusinessAs", request.DoingBusinessAs),
                new Param("OptInConfirmationMessage", request.OptInConfirmationMessage),
                new Param("HelpMessageSample", request.HelpMessageSample),
                new Param("PrivacyPolicyUrl", request.PrivacyPolicyUrl),
                new Param("TermsAndConditionsUrl", request.TermsAndConditionsUrl),
                new Param("AgeGatedContent", request.AgeGatedContent),
                new Param("ExternalReferenceId", request.ExternalReferenceId),
                new Param("OptInKeywords", request.OptInKeywords),
                new Param("VettingId", request.VettingId),
                new Param("VettingProvider", request.VettingProvider)),
            JsonResponse.Create<TrusthubV1ComplianceTollfreeInquiry>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
