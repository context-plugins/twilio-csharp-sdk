<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2Verification — operations

Accessor: `client.VerifyV2Verification` · Source: `src/TwilioSdk/Api/VerifyV2Verification.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVerification

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateVerification(CreateVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `To`, `Channel`
- **Returns**: `VerifyV2ServiceVerification`
- **Error**: `ApiException<CreateVerificationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [429] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateVerificationRequest` | `src/TwilioSdk/Requests/VerifyV2Verification/CreateVerificationRequest.cs` |
| `MessageEnumRiskCheck` | `src/TwilioSdk/Models/Enums/MessageEnumRiskCheck.cs` |
| `VerifyV2ServiceVerification` | `src/TwilioSdk/Models/VerifyV2ServiceVerification.cs` |
| `CreateVerificationError` | `src/TwilioSdk/Errors/CreateVerificationError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### FetchVerification

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchVerification(FetchVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `VerifyV2ServiceVerification`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchVerificationRequest` | `src/TwilioSdk/Requests/VerifyV2Verification/FetchVerificationRequest.cs` |
| `VerifyV2ServiceVerification` | `src/TwilioSdk/Models/VerifyV2ServiceVerification.cs` |

### UpdateVerification

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateVerification(UpdateVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`, `Status`
- **Returns**: `VerifyV2ServiceVerification`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateVerificationRequest` | `src/TwilioSdk/Requests/VerifyV2Verification/UpdateVerificationRequest.cs` |
| `VerificationEnumStatus` | `src/TwilioSdk/Models/Enums/VerificationEnumStatus.cs` |
| `VerifyV2ServiceVerification` | `src/TwilioSdk/Models/VerifyV2ServiceVerification.cs` |

