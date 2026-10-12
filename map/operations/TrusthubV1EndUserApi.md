<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrusthubV1EndUserApi — operations

Accessor: `client.TrusthubV1EndUserApi` · Source: `src/TwilioSdk/Api/TrusthubV1EndUserApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEndUser2

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateEndUser2(CreateEndUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`, `Type`
- **Returns**: `TrusthubV1EndUser`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateEndUser2Request` | `src/TwilioSdk/Requests/TrusthubV1EndUserApi/CreateEndUser2Request.cs` |
| `TrusthubV1EndUser` | `src/TwilioSdk/Models/TrusthubV1EndUser.cs` |

### DeleteEndUser2

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteEndUser2(DeleteEndUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteEndUser2Request` | `src/TwilioSdk/Requests/TrusthubV1EndUserApi/DeleteEndUser2Request.cs` |

### FetchEndUser2

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchEndUser2(FetchEndUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `TrusthubV1EndUser`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchEndUser2Request` | `src/TwilioSdk/Requests/TrusthubV1EndUserApi/FetchEndUser2Request.cs` |
| `TrusthubV1EndUser` | `src/TwilioSdk/Models/TrusthubV1EndUser.cs` |

### ListEndUser2

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListEndUser2(ListEndUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListEndUserResponse1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListEndUser2Request` | `src/TwilioSdk/Requests/TrusthubV1EndUserApi/ListEndUser2Request.cs` |
| `ListEndUserResponse1` | `src/TwilioSdk/Models/ListEndUserResponse1.cs` |

### UpdateEndUser2

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateEndUser2(UpdateEndUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `TrusthubV1EndUser`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateEndUser2Request` | `src/TwilioSdk/Requests/TrusthubV1EndUserApi/UpdateEndUser2Request.cs` |
| `TrusthubV1EndUser` | `src/TwilioSdk/Models/TrusthubV1EndUser.cs` |

