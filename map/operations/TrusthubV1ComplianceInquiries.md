<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrusthubV1ComplianceInquiries — operations

Accessor: `client.TrusthubV1ComplianceInquiries` · Source: `src/TwilioSdk/Api/TrusthubV1ComplianceInquiries.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateComplianceInquiry

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateComplianceInquiry(CreateComplianceInquiryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TrusthubV1ComplianceInquiry`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateComplianceInquiryRequest` | `src/TwilioSdk/Requests/TrusthubV1ComplianceInquiries/CreateComplianceInquiryRequest.cs` |
| `TrusthubV1ComplianceInquiry` | `src/TwilioSdk/Models/TrusthubV1ComplianceInquiry.cs` |

### UpdateComplianceInquiry

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateComplianceInquiry(UpdateComplianceInquiryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerId`, `PrimaryProfileSid`
- **Returns**: `TrusthubV1ComplianceInquiry`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateComplianceInquiryRequest` | `src/TwilioSdk/Requests/TrusthubV1ComplianceInquiries/UpdateComplianceInquiryRequest.cs` |
| `TrusthubV1ComplianceInquiry` | `src/TwilioSdk/Models/TrusthubV1ComplianceInquiry.cs` |

