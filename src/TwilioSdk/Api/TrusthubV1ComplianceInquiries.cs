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
using TwilioSdk.Requests.TrusthubV1ComplianceInquiries;

namespace TwilioSdk.Api;

public sealed class TrusthubV1ComplianceInquiries
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TrusthubV1ComplianceInquiries(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new Compliance Inquiry for the authenticated account. This is necessary to start a new embedded session.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrusthubV1ComplianceInquiry"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new Compliance Inquiry for the authenticated account. This is necessary to start a new embedded session.
    /// </remarks>
    public Task<TrusthubV1ComplianceInquiry> CreateComplianceInquiry(CreateComplianceInquiryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default9("/v1/ComplianceInquiries/Customers/Initialize"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("NotificationEmail", request.NotificationEmail),
                new Param("ThemeSetId", request.ThemeSetId),
                new Param("PrimaryProfileSid", request.PrimaryProfileSid)),
            JsonResponse.Create<TrusthubV1ComplianceInquiry>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resume a specific Compliance Inquiry that has expired, or re-open a rejected Compliance Inquiry for editing.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrusthubV1ComplianceInquiry"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Resume a specific Compliance Inquiry that has expired, or re-open a rejected Compliance Inquiry for editing.
    /// </remarks>
    public Task<TrusthubV1ComplianceInquiry> UpdateComplianceInquiry(UpdateComplianceInquiryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default9("/v1/ComplianceInquiries/Customers/{CustomerId}/Initialize"),
            [new TemplateParam("CustomerId", request.CustomerId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("PrimaryProfileSid", request.PrimaryProfileSid),
                new Param("ThemeSetId", request.ThemeSetId)),
            JsonResponse.Create<TrusthubV1ComplianceInquiry>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
