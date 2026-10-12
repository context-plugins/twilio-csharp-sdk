<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV2EndUser — operations

Accessor: `client.NumbersV2EndUser` · Source: `src/TwilioSdk/Api/NumbersV2EndUser.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEndUser

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateEndUser(CreateEndUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`, `Type`
- **Returns**: `NumbersV2RegulatoryComplianceEndUser`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateEndUserRequest` | `src/TwilioSdk/Requests/NumbersV2EndUser/CreateEndUserRequest.cs` |
| `EndUserEnumType` | `src/TwilioSdk/Models/Enums/EndUserEnumType.cs` |
| `NumbersV2RegulatoryComplianceEndUser` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceEndUser.cs` |

### DeleteEndUser

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteEndUser(DeleteEndUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteEndUserRequest` | `src/TwilioSdk/Requests/NumbersV2EndUser/DeleteEndUserRequest.cs` |

### FetchEndUser

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchEndUser(FetchEndUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `NumbersV2RegulatoryComplianceEndUser`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchEndUserRequest` | `src/TwilioSdk/Requests/NumbersV2EndUser/FetchEndUserRequest.cs` |
| `NumbersV2RegulatoryComplianceEndUser` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceEndUser.cs` |

### ListEndUser

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListEndUser(ListEndUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListEndUserResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListEndUserRequest` | `src/TwilioSdk/Requests/NumbersV2EndUser/ListEndUserRequest.cs` |
| `ListEndUserResponse` | `src/TwilioSdk/Models/ListEndUserResponse.cs` |

### UpdateEndUser

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateEndUser(UpdateEndUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `NumbersV2RegulatoryComplianceEndUser`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateEndUserRequest` | `src/TwilioSdk/Requests/NumbersV2EndUser/UpdateEndUserRequest.cs` |
| `NumbersV2RegulatoryComplianceEndUser` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceEndUser.cs` |

