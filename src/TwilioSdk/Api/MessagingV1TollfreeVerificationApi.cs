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
using TwilioSdk.Requests.MessagingV1TollfreeVerificationApi;

namespace TwilioSdk.Api;

public sealed class MessagingV1TollfreeVerificationApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MessagingV1TollfreeVerificationApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a tollfree verification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MessagingV1TollfreeVerification"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a tollfree verification
    /// </remarks>
    public Task<MessagingV1TollfreeVerification> CreateTollfreeVerification(CreateTollfreeVerificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1("/v1/Tollfree/Verifications"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("BusinessName", request.BusinessName),
                new Param("BusinessWebsite", request.BusinessWebsite),
                new Param("NotificationEmail", request.NotificationEmail),
                new Param("UseCaseCategories", request.UseCaseCategories),
                new Param("UseCaseSummary", request.UseCaseSummary),
                new Param("ProductionMessageSample", request.ProductionMessageSample),
                new Param("OptInImageUrls", request.OptInImageUrls),
                new Param("OptInType", request.OptInType),
                new Param("MessageVolume", request.MessageVolume),
                new Param("TollfreePhoneNumberSid", request.TollfreePhoneNumberSid),
                new Param("CustomerProfileSid", request.CustomerProfileSid),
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
                new Param("ExternalReferenceId", request.ExternalReferenceId),
                new Param("BusinessRegistrationNumber", request.BusinessRegistrationNumber),
                new Param("BusinessRegistrationAuthority", request.BusinessRegistrationAuthority),
                new Param("BusinessRegistrationCountry", request.BusinessRegistrationCountry),
                new Param("BusinessType", request.BusinessType),
                new Param("BusinessRegistrationPhoneNumber", request.BusinessRegistrationPhoneNumber),
                new Param("DoingBusinessAs", request.DoingBusinessAs),
                new Param("OptInConfirmationMessage", request.OptInConfirmationMessage),
                new Param("HelpMessageSample", request.HelpMessageSample),
                new Param("PrivacyPolicyUrl", request.PrivacyPolicyUrl),
                new Param("TermsAndConditionsUrl", request.TermsAndConditionsUrl),
                new Param("AgeGatedContent", request.AgeGatedContent),
                new Param("OptInKeywords", request.OptInKeywords),
                new Param("VettingProvider", request.VettingProvider),
                new Param("VettingId", request.VettingId)),
            JsonResponse.Create<MessagingV1TollfreeVerification>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a tollfree verification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a tollfree verification
    /// </remarks>
    public Task DeleteTollfreeVerification(DeleteTollfreeVerificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1("/v1/Tollfree/Verifications/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a tollfree verification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MessagingV1TollfreeVerification"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a tollfree verification
    /// </remarks>
    public Task<MessagingV1TollfreeVerification> FetchTollfreeVerification(FetchTollfreeVerificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1("/v1/Tollfree/Verifications/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MessagingV1TollfreeVerification>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List tollfree verifications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTollfreeVerificationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List tollfree verifications
    /// </remarks>
    public Task<ListTollfreeVerificationResponse> ListTollfreeVerification(ListTollfreeVerificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1("/v1/Tollfree/Verifications"),
            [],
            [
                new Param("TollfreePhoneNumberSid", request.TollfreePhoneNumberSid),
                new Param("Status", request.Status),
                new Param("ExternalReferenceId", request.ExternalReferenceId),
                new Param("IncludeSubAccounts", request.IncludeSubAccounts),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
                new Param("TrustProductSid", request.TrustProductSid),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTollfreeVerificationResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Edit a tollfree verification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MessagingV1TollfreeVerification"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Edit a tollfree verification
    /// </remarks>
    public Task<MessagingV1TollfreeVerification> UpdateTollfreeVerification(UpdateTollfreeVerificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1("/v1/Tollfree/Verifications/{Sid}"),
            [new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("BusinessName", request.BusinessName),
                new Param("BusinessWebsite", request.BusinessWebsite),
                new Param("NotificationEmail", request.NotificationEmail),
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
                new Param("EditReason", request.EditReason),
                new Param("BusinessRegistrationNumber", request.BusinessRegistrationNumber),
                new Param("BusinessRegistrationAuthority", request.BusinessRegistrationAuthority),
                new Param("BusinessRegistrationCountry", request.BusinessRegistrationCountry),
                new Param("BusinessType", request.BusinessType),
                new Param("BusinessRegistrationPhoneNumber", request.BusinessRegistrationPhoneNumber),
                new Param("DoingBusinessAs", request.DoingBusinessAs),
                new Param("OptInConfirmationMessage", request.OptInConfirmationMessage),
                new Param("HelpMessageSample", request.HelpMessageSample),
                new Param("PrivacyPolicyUrl", request.PrivacyPolicyUrl),
                new Param("TermsAndConditionsUrl", request.TermsAndConditionsUrl),
                new Param("AgeGatedContent", request.AgeGatedContent),
                new Param("OptInKeywords", request.OptInKeywords),
                new Param("VettingProvider", request.VettingProvider),
                new Param("VettingId", request.VettingId)),
            JsonResponse.Create<MessagingV1TollfreeVerification>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
