<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401CredentialList — operations

Accessor: `client.Api20100401CredentialList` · Source: `src/TwilioSdk/Api/Api20100401CredentialList.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSipCredentialList

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSipCredentialList(CreateSipCredentialListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `FriendlyName`
- **Returns**: `ApiV2010AccountSipSipCredentialList`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSipCredentialListRequest` | `src/TwilioSdk/Requests/Api20100401CredentialList/CreateSipCredentialListRequest.cs` |
| `ApiV2010AccountSipSipCredentialList` | `src/TwilioSdk/Models/ApiV2010AccountSipSipCredentialList.cs` |

### DeleteSipCredentialList

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSipCredentialList(DeleteSipCredentialListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSipCredentialListRequest` | `src/TwilioSdk/Requests/Api20100401CredentialList/DeleteSipCredentialListRequest.cs` |

### FetchSipCredentialList

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSipCredentialList(FetchSipCredentialListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountSipSipCredentialList`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSipCredentialListRequest` | `src/TwilioSdk/Requests/Api20100401CredentialList/FetchSipCredentialListRequest.cs` |
| `ApiV2010AccountSipSipCredentialList` | `src/TwilioSdk/Models/ApiV2010AccountSipSipCredentialList.cs` |

### ListSipCredentialList

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSipCredentialList(ListSipCredentialListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSipCredentialListResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSipCredentialListRequest` | `src/TwilioSdk/Requests/Api20100401CredentialList/ListSipCredentialListRequest.cs` |
| `ListSipCredentialListResponse` | `src/TwilioSdk/Models/ListSipCredentialListResponse.cs` |

### UpdateSipCredentialList

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSipCredentialList(UpdateSipCredentialListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`, `FriendlyName`
- **Returns**: `ApiV2010AccountSipSipCredentialList`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSipCredentialListRequest` | `src/TwilioSdk/Requests/Api20100401CredentialList/UpdateSipCredentialListRequest.cs` |
| `ApiV2010AccountSipSipCredentialList` | `src/TwilioSdk/Models/ApiV2010AccountSipSipCredentialList.cs` |

