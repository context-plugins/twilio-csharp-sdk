<!-- Generated file — do not edit; regenerated with the SDK. -->

# TwilioSdkClient — operations

Accessor: `client` · Source: `src/TwilioSdk/TwilioSdkClient.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBulkLookup

- **Server group**: `Default4`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateBulkLookup(CreateBulkLookupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `LookupResponse1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateBulkLookupRequest` | `src/TwilioSdk/Requests/CreateBulkLookupRequest.cs` |
| `LookupRequest` | `src/TwilioSdk/Models/LookupRequest.cs` |
| `LookupResponse1` | `src/TwilioSdk/Models/LookupResponse1.cs` |

### CreateLookupPhoneNumberOverrides

- **Server group**: `Default4`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateLookupPhoneNumberOverrides(CreateLookupPhoneNumberOverridesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Field`, `PhoneNumber`
- **Returns**: `OverridesResponse`
- **Error**: `ApiException<CreateLookupPhoneNumberOverridesError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLookupPhoneNumberOverridesRequest` | `src/TwilioSdk/Requests/CreateLookupPhoneNumberOverridesRequest.cs` |
| `OverridesRequest` | `src/TwilioSdk/Models/OverridesRequest.cs` |
| `OverridesResponse` | `src/TwilioSdk/Models/OverridesResponse.cs` |
| `CreateLookupPhoneNumberOverridesError` | `src/TwilioSdk/Errors/CreateLookupPhoneNumberOverridesError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### DeleteLookupPhoneNumberOverrides

- **Server group**: `Default4`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteLookupPhoneNumberOverrides(DeleteLookupPhoneNumberOverridesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Field`, `PhoneNumber`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteLookupPhoneNumberOverridesError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLookupPhoneNumberOverridesRequest` | `src/TwilioSdk/Requests/DeleteLookupPhoneNumberOverridesRequest.cs` |
| `DeleteLookupPhoneNumberOverridesError` | `src/TwilioSdk/Errors/DeleteLookupPhoneNumberOverridesError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### DeleteLookupRateLimit

- **Server group**: `Default4`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteLookupRateLimit(DeleteLookupRateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Field`, `Bucket`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteLookupRateLimitError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLookupRateLimitRequest` | `src/TwilioSdk/Requests/DeleteLookupRateLimitRequest.cs` |
| `DeleteLookupRateLimitError` | `src/TwilioSdk/Errors/DeleteLookupRateLimitError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### FetchLookupAccountRateLimits

- **Server group**: `Default4`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchLookupAccountRateLimits(FetchLookupAccountRateLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `Fields` ← `Fields`
- **Returns**: `RateLimitListResponse`
- **Error**: `ApiException<FetchLookupAccountRateLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `FetchLookupAccountRateLimitsRequest` | `src/TwilioSdk/Requests/FetchLookupAccountRateLimitsRequest.cs` |
| `RateLimitListResponse` | `src/TwilioSdk/Models/RateLimitListResponse.cs` |
| `FetchLookupAccountRateLimitsError` | `src/TwilioSdk/Errors/FetchLookupAccountRateLimitsError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### FetchLookupPhoneNumberOverrides

- **Server group**: `Default4`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchLookupPhoneNumberOverrides(FetchLookupPhoneNumberOverridesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Field`, `PhoneNumber`
- **Returns**: `OverridesResponse`
- **Error**: `ApiException<FetchLookupPhoneNumberOverridesError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `FetchLookupPhoneNumberOverridesRequest` | `src/TwilioSdk/Requests/FetchLookupPhoneNumberOverridesRequest.cs` |
| `OverridesResponse` | `src/TwilioSdk/Models/OverridesResponse.cs` |
| `FetchLookupPhoneNumberOverridesError` | `src/TwilioSdk/Errors/FetchLookupPhoneNumberOverridesError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### FetchLookupRateLimit

- **Server group**: `Default4`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchLookupRateLimit(FetchLookupRateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Field`, `Bucket`
- **Returns**: `RateLimitResponse`
- **Error**: `ApiException<FetchLookupRateLimitError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `FetchLookupRateLimitRequest` | `src/TwilioSdk/Requests/FetchLookupRateLimitRequest.cs` |
| `RateLimitResponse` | `src/TwilioSdk/Models/RateLimitResponse.cs` |
| `FetchLookupRateLimitError` | `src/TwilioSdk/Errors/FetchLookupRateLimitError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### UpdateChallengePasskeys

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateChallengePasskeys(UpdateChallengePasskeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Body`
- **Returns**: `V2ServicesPasskeysApproveChallengeResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateChallengePasskeysRequest` | `src/TwilioSdk/Requests/UpdateChallengePasskeysRequest.cs` |
| `ApprovePasskeysChallengeRequest` | `src/TwilioSdk/Models/ApprovePasskeysChallengeRequest.cs` |
| `V2ServicesPasskeysApproveChallengeResponse` | `src/TwilioSdk/Models/V2ServicesPasskeysApproveChallengeResponse.cs` |

### UpdateLookupPhoneNumberOverrides

- **Server group**: `Default4`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateLookupPhoneNumberOverrides(UpdateLookupPhoneNumberOverridesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Field`, `PhoneNumber`
- **Returns**: `OverridesResponse`
- **Error**: `ApiException<UpdateLookupPhoneNumberOverridesError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLookupPhoneNumberOverridesRequest` | `src/TwilioSdk/Requests/UpdateLookupPhoneNumberOverridesRequest.cs` |
| `OverridesRequest` | `src/TwilioSdk/Models/OverridesRequest.cs` |
| `OverridesResponse` | `src/TwilioSdk/Models/OverridesResponse.cs` |
| `UpdateLookupPhoneNumberOverridesError` | `src/TwilioSdk/Errors/UpdateLookupPhoneNumberOverridesError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### UpdateLookupRateLimit

- **Server group**: `Default4`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateLookupRateLimit(UpdateLookupRateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Field`, `Bucket`
- **Returns**: `RateLimitResponse`
- **Error**: `ApiException<UpdateLookupRateLimitError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLookupRateLimitRequest` | `src/TwilioSdk/Requests/UpdateLookupRateLimitRequest.cs` |
| `RateLimitRequest` | `src/TwilioSdk/Models/RateLimitRequest.cs` |
| `RateLimitResponse` | `src/TwilioSdk/Models/RateLimitResponse.cs` |
| `UpdateLookupRateLimitError` | `src/TwilioSdk/Errors/UpdateLookupRateLimitError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### UpdatePasskeysFactor

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdatePasskeysFactor(UpdatePasskeysFactorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Body`
- **Returns**: `V2ServicesPasskeysVerifyFactorResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdatePasskeysFactorRequest` | `src/TwilioSdk/Requests/UpdatePasskeysFactorRequest.cs` |
| `VerifyPasskeysFactorRequest` | `src/TwilioSdk/Models/VerifyPasskeysFactorRequest.cs` |
| `V2ServicesPasskeysVerifyFactorResponse` | `src/TwilioSdk/Models/V2ServicesPasskeysVerifyFactorResponse.cs` |

