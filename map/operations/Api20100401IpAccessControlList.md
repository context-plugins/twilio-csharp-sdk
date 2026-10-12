<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401IpAccessControlList — operations

Accessor: `client.Api20100401IpAccessControlList` · Source: `src/TwilioSdk/Api/Api20100401IpAccessControlList.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSipIpAccessControlList

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSipIpAccessControlList(CreateSipIpAccessControlListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `FriendlyName`
- **Returns**: `ApiV2010AccountSipSipIpAccessControlList`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSipIpAccessControlListRequest` | `src/TwilioSdk/Requests/Api20100401IpAccessControlList/CreateSipIpAccessControlListRequest.cs` |
| `ApiV2010AccountSipSipIpAccessControlList` | `src/TwilioSdk/Models/ApiV2010AccountSipSipIpAccessControlList.cs` |

### DeleteSipIpAccessControlList

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSipIpAccessControlList(DeleteSipIpAccessControlListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSipIpAccessControlListRequest` | `src/TwilioSdk/Requests/Api20100401IpAccessControlList/DeleteSipIpAccessControlListRequest.cs` |

### FetchSipIpAccessControlList

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSipIpAccessControlList(FetchSipIpAccessControlListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountSipSipIpAccessControlList`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSipIpAccessControlListRequest` | `src/TwilioSdk/Requests/Api20100401IpAccessControlList/FetchSipIpAccessControlListRequest.cs` |
| `ApiV2010AccountSipSipIpAccessControlList` | `src/TwilioSdk/Models/ApiV2010AccountSipSipIpAccessControlList.cs` |

### ListSipIpAccessControlList

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSipIpAccessControlList(ListSipIpAccessControlListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSipIpAccessControlListResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSipIpAccessControlListRequest` | `src/TwilioSdk/Requests/Api20100401IpAccessControlList/ListSipIpAccessControlListRequest.cs` |
| `ListSipIpAccessControlListResponse` | `src/TwilioSdk/Models/ListSipIpAccessControlListResponse.cs` |

### UpdateSipIpAccessControlList

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSipIpAccessControlList(UpdateSipIpAccessControlListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`, `FriendlyName`
- **Returns**: `ApiV2010AccountSipSipIpAccessControlList`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSipIpAccessControlListRequest` | `src/TwilioSdk/Requests/Api20100401IpAccessControlList/UpdateSipIpAccessControlListRequest.cs` |
| `ApiV2010AccountSipSipIpAccessControlList` | `src/TwilioSdk/Models/ApiV2010AccountSipSipIpAccessControlList.cs` |

