<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrusthubV1ComplianceRegistrationInquiries — operations

Accessor: `client.TrusthubV1ComplianceRegistrationInquiries` · Source: `src/TwilioSdk/Api/TrusthubV1ComplianceRegistrationInquiries.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateComplianceRegistration

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateComplianceRegistration(CreateComplianceRegistrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EndUserType`, `PhoneNumberType`
- **Returns**: `TrusthubV1ComplianceRegistration`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateComplianceRegistrationRequest` | `src/TwilioSdk/Requests/TrusthubV1ComplianceRegistrationInquiries/CreateComplianceRegistrationRequest.cs` |
| `CustomerType` | `src/TwilioSdk/Models/Enums/CustomerType.cs` |
| `ComplianceRegistrationEnumPhoneNumberType` | `src/TwilioSdk/Models/Enums/ComplianceRegistrationEnumPhoneNumberType.cs` |
| `ComplianceRegistrationEnumBusinessIdentityType` | `src/TwilioSdk/Models/Enums/ComplianceRegistrationEnumBusinessIdentityType.cs` |
| `ComplianceRegistrationEnumBusinessRegistrationAuthority` | `src/TwilioSdk/Models/Enums/ComplianceRegistrationEnumBusinessRegistrationAuthority.cs` |
| `TrusthubV1ComplianceRegistration` | `src/TwilioSdk/Models/TrusthubV1ComplianceRegistration.cs` |

### UpdateComplianceRegistration

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateComplianceRegistration(UpdateComplianceRegistrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RegistrationId`
- **Returns**: `TrusthubV1ComplianceRegistration`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateComplianceRegistrationRequest` | `src/TwilioSdk/Requests/TrusthubV1ComplianceRegistrationInquiries/UpdateComplianceRegistrationRequest.cs` |
| `TrusthubV1ComplianceRegistration` | `src/TwilioSdk/Models/TrusthubV1ComplianceRegistration.cs` |

