<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrusthubV1CustomerProfiles — operations

Accessor: `client.TrusthubV1CustomerProfiles` · Source: `src/TwilioSdk/Api/TrusthubV1CustomerProfiles.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCustomerProfile

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateCustomerProfile(CreateCustomerProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`, `Email`, `PolicySid`
- **Returns**: `TrusthubV1CustomerProfile`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCustomerProfileRequest` | `src/TwilioSdk/Requests/TrusthubV1CustomerProfiles/CreateCustomerProfileRequest.cs` |
| `TrusthubV1CustomerProfile` | `src/TwilioSdk/Models/TrusthubV1CustomerProfile.cs` |

### DeleteCustomerProfile

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteCustomerProfile(DeleteCustomerProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteCustomerProfileRequest` | `src/TwilioSdk/Requests/TrusthubV1CustomerProfiles/DeleteCustomerProfileRequest.cs` |

### FetchCustomerProfile

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchCustomerProfile(FetchCustomerProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `TrusthubV1CustomerProfile`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchCustomerProfileRequest` | `src/TwilioSdk/Requests/TrusthubV1CustomerProfiles/FetchCustomerProfileRequest.cs` |
| `TrusthubV1CustomerProfile` | `src/TwilioSdk/Models/TrusthubV1CustomerProfile.cs` |

### ListCustomerProfile

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListCustomerProfile(ListCustomerProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `Status` ← `Status`, `FriendlyName` ← `FriendlyName`, `PolicySid` ← `PolicySid`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListCustomerProfileResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListCustomerProfileRequest` | `src/TwilioSdk/Requests/TrusthubV1CustomerProfiles/ListCustomerProfileRequest.cs` |
| `CustomerProfileEnumStatus` | `src/TwilioSdk/Models/Enums/CustomerProfileEnumStatus.cs` |
| `ListCustomerProfileResponse` | `src/TwilioSdk/Models/ListCustomerProfileResponse.cs` |

### UpdateCustomerProfile

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateCustomerProfile(UpdateCustomerProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `TrusthubV1CustomerProfile`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateCustomerProfileRequest` | `src/TwilioSdk/Requests/TrusthubV1CustomerProfiles/UpdateCustomerProfileRequest.cs` |
| `CustomerProfileEnumStatus` | `src/TwilioSdk/Models/Enums/CustomerProfileEnumStatus.cs` |
| `TrusthubV1CustomerProfile` | `src/TwilioSdk/Models/TrusthubV1CustomerProfile.cs` |

