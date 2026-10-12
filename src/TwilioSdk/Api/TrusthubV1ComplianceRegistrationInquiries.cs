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
using TwilioSdk.Requests.TrusthubV1ComplianceRegistrationInquiries;

namespace TwilioSdk.Api;

public sealed class TrusthubV1ComplianceRegistrationInquiries
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TrusthubV1ComplianceRegistrationInquiries(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new Compliance Registration Inquiry for the authenticated account. This is necessary to start a new embedded session.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrusthubV1ComplianceRegistration"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new Compliance Registration Inquiry for the authenticated account. This is necessary to start a new embedded session.
    /// </remarks>
    public Task<TrusthubV1ComplianceRegistration> CreateComplianceRegistration(CreateComplianceRegistrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default9("/v1/ComplianceInquiries/Registration/RegulatoryCompliance/GB/Initialize"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("EndUserType", request.EndUserType),
                new Param("PhoneNumberType", request.PhoneNumberType),
                new Param("BusinessIdentityType", request.BusinessIdentityType),
                new Param("BusinessRegistrationAuthority", request.BusinessRegistrationAuthority),
                new Param("BusinessLegalName", request.BusinessLegalName),
                new Param("NotificationEmail", request.NotificationEmail),
                new Param("AcceptedNotificationReceipt", request.AcceptedNotificationReceipt),
                new Param("BusinessRegistrationNumber", request.BusinessRegistrationNumber),
                new Param("BusinessWebsiteUrl", request.BusinessWebsiteUrl),
                new Param("FriendlyName", request.FriendlyName),
                new Param("AuthorizedRepresentative1FirstName", request.AuthorizedRepresentative1FirstName),
                new Param("AuthorizedRepresentative1LastName", request.AuthorizedRepresentative1LastName),
                new Param("AuthorizedRepresentative1Phone", request.AuthorizedRepresentative1Phone),
                new Param("AuthorizedRepresentative1Email", request.AuthorizedRepresentative1Email),
                new Param("AuthorizedRepresentative1DateOfBirth", request.AuthorizedRepresentative1DateOfBirth),
                new Param("AddressStreet", request.AddressStreet),
                new Param("AddressStreetSecondary", request.AddressStreetSecondary),
                new Param("AddressCity", request.AddressCity),
                new Param("AddressSubdivision", request.AddressSubdivision),
                new Param("AddressPostalCode", request.AddressPostalCode),
                new Param("AddressCountryCode", request.AddressCountryCode),
                new Param("EmergencyAddressStreet", request.EmergencyAddressStreet),
                new Param("EmergencyAddressStreetSecondary", request.EmergencyAddressStreetSecondary),
                new Param("EmergencyAddressCity", request.EmergencyAddressCity),
                new Param("EmergencyAddressSubdivision", request.EmergencyAddressSubdivision),
                new Param("EmergencyAddressPostalCode", request.EmergencyAddressPostalCode),
                new Param("EmergencyAddressCountryCode", request.EmergencyAddressCountryCode),
                new Param("UseAddressAsEmergencyAddress", request.UseAddressAsEmergencyAddress),
                new Param("FileName", request.FileName),
                new Param("File", request.File),
                new Param("FirstName", request.FirstName),
                new Param("LastName", request.LastName),
                new Param("DateOfBirth", request.DateOfBirth),
                new Param("IndividualEmail", request.IndividualEmail),
                new Param("IndividualPhone", request.IndividualPhone),
                new Param("IsIsvEmbed", request.IsIsvEmbed),
                new Param("IsvRegisteringForSelfOrTenant", request.IsvRegisteringForSelfOrTenant),
                new Param("StatusCallbackUrl", request.StatusCallbackUrl),
                new Param("ThemeSetId", request.ThemeSetId)),
            JsonResponse.Create<TrusthubV1ComplianceRegistration>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resume a specific Regulatory Compliance Inquiry that has expired, or re-open a rejected Compliance Inquiry for editing.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrusthubV1ComplianceRegistration"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Resume a specific Regulatory Compliance Inquiry that has expired, or re-open a rejected Compliance Inquiry for editing.
    /// </remarks>
    public Task<TrusthubV1ComplianceRegistration> UpdateComplianceRegistration(UpdateComplianceRegistrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default9(
                "/v1/ComplianceInquiries/Registration/{RegistrationId}/RegulatoryCompliance/GB/Initialize"),
            [new TemplateParam("RegistrationId", request.RegistrationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("IsIsvEmbed", request.IsIsvEmbed),
                new Param("ThemeSetId", request.ThemeSetId)),
            JsonResponse.Create<TrusthubV1ComplianceRegistration>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
