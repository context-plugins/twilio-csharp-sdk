<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrusthubV1ComplianceTollfreeInquiries — operations

Accessor: `client.TrusthubV1ComplianceTollfreeInquiries` · Source: `src/TwilioSdk/Api/TrusthubV1ComplianceTollfreeInquiries.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateComplianceTollfreeInquiry

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateComplianceTollfreeInquiry(CreateComplianceTollfreeInquiryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TollfreePhoneNumber`, `NotificationEmail`
- **Returns**: `TrusthubV1ComplianceTollfreeInquiry`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateComplianceTollfreeInquiryRequest` | `src/TwilioSdk/Requests/TrusthubV1ComplianceTollfreeInquiries/CreateComplianceTollfreeInquiryRequest.cs` |
| `ComplianceTollfreeInquiryEnumOptInType` | `src/TwilioSdk/Models/Enums/ComplianceTollfreeInquiryEnumOptInType.cs` |
| `TollfreeVerificationEnumBusinessType` | `src/TwilioSdk/Models/Enums/TollfreeVerificationEnumBusinessType.cs` |
| `TrusthubV1ComplianceTollfreeInquiry` | `src/TwilioSdk/Models/TrusthubV1ComplianceTollfreeInquiry.cs` |

