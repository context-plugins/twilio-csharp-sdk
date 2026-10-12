<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1TollfreeVerificationApi — operations

Accessor: `client.MessagingV1TollfreeVerificationApi` · Source: `src/TwilioSdk/Api/MessagingV1TollfreeVerificationApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTollfreeVerification

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateTollfreeVerification(CreateTollfreeVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BusinessName`, `BusinessWebsite`, `NotificationEmail`, `UseCaseCategories`, `UseCaseSummary`, `ProductionMessageSample`, `OptInImageUrls`, `OptInType`, `MessageVolume`, `TollfreePhoneNumberSid`
- **Returns**: `MessagingV1TollfreeVerification`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTollfreeVerificationRequest` | `src/TwilioSdk/Requests/MessagingV1TollfreeVerificationApi/CreateTollfreeVerificationRequest.cs` |
| `TollfreeVerificationEnumUseCaseCategory` | `src/TwilioSdk/Models/Enums/TollfreeVerificationEnumUseCaseCategory.cs` |
| `TollfreeVerificationEnumOptInType` | `src/TwilioSdk/Models/Enums/TollfreeVerificationEnumOptInType.cs` |
| `TollfreeVerificationEnumBusinessRegistrationAuthority` | `src/TwilioSdk/Models/Enums/TollfreeVerificationEnumBusinessRegistrationAuthority.cs` |
| `TollfreeVerificationEnumBusinessType` | `src/TwilioSdk/Models/Enums/TollfreeVerificationEnumBusinessType.cs` |
| `TollfreeVerificationEnumVettingProvider` | `src/TwilioSdk/Models/Enums/TollfreeVerificationEnumVettingProvider.cs` |
| `MessagingV1TollfreeVerification` | `src/TwilioSdk/Models/MessagingV1TollfreeVerification.cs` |

### DeleteTollfreeVerification

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteTollfreeVerification(DeleteTollfreeVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTollfreeVerificationRequest` | `src/TwilioSdk/Requests/MessagingV1TollfreeVerificationApi/DeleteTollfreeVerificationRequest.cs` |

### FetchTollfreeVerification

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchTollfreeVerification(FetchTollfreeVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `MessagingV1TollfreeVerification`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchTollfreeVerificationRequest` | `src/TwilioSdk/Requests/MessagingV1TollfreeVerificationApi/FetchTollfreeVerificationRequest.cs` |
| `MessagingV1TollfreeVerification` | `src/TwilioSdk/Models/MessagingV1TollfreeVerification.cs` |

### ListTollfreeVerification

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListTollfreeVerification(ListTollfreeVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `TollfreePhoneNumberSid` ← `TollfreePhoneNumberSid`, `Status` ← `Status`, `ExternalReferenceId` ← `ExternalReferenceId`, `IncludeSubAccounts` ← `IncludeSubAccounts`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`, `TrustProductSid` ← `TrustProductSid`
- **Returns**: `ListTollfreeVerificationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListTollfreeVerificationRequest` | `src/TwilioSdk/Requests/MessagingV1TollfreeVerificationApi/ListTollfreeVerificationRequest.cs` |
| `TollfreeVerificationEnumStatus` | `src/TwilioSdk/Models/Enums/TollfreeVerificationEnumStatus.cs` |
| `ListTollfreeVerificationResponse` | `src/TwilioSdk/Models/ListTollfreeVerificationResponse.cs` |

### UpdateTollfreeVerification

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateTollfreeVerification(UpdateTollfreeVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `MessagingV1TollfreeVerification`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateTollfreeVerificationRequest` | `src/TwilioSdk/Requests/MessagingV1TollfreeVerificationApi/UpdateTollfreeVerificationRequest.cs` |
| `TollfreeVerificationEnumUseCaseCategory` | `src/TwilioSdk/Models/Enums/TollfreeVerificationEnumUseCaseCategory.cs` |
| `TollfreeVerificationEnumOptInType` | `src/TwilioSdk/Models/Enums/TollfreeVerificationEnumOptInType.cs` |
| `TollfreeVerificationEnumBusinessRegistrationAuthority` | `src/TwilioSdk/Models/Enums/TollfreeVerificationEnumBusinessRegistrationAuthority.cs` |
| `TollfreeVerificationEnumBusinessType` | `src/TwilioSdk/Models/Enums/TollfreeVerificationEnumBusinessType.cs` |
| `TollfreeVerificationEnumVettingProvider` | `src/TwilioSdk/Models/Enums/TollfreeVerificationEnumVettingProvider.cs` |
| `MessagingV1TollfreeVerification` | `src/TwilioSdk/Models/MessagingV1TollfreeVerification.cs` |

