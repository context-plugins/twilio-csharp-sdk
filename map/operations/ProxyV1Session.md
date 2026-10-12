<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProxyV1Session — operations

Accessor: `client.ProxyV1Session` · Source: `src/TwilioSdk/Api/ProxyV1Session.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSession

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSession(CreateSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Returns**: `ProxyV1ServiceSession`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSessionRequest` | `src/TwilioSdk/Requests/ProxyV1Session/CreateSessionRequest.cs` |
| `SessionEnumMode` | `src/TwilioSdk/Models/Enums/SessionEnumMode.cs` |
| `SessionEnumStatus` | `src/TwilioSdk/Models/Enums/SessionEnumStatus.cs` |
| `ProxyV1ServiceSession` | `src/TwilioSdk/Models/ProxyV1ServiceSession.cs` |

### DeleteSession

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSession(DeleteSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSessionRequest` | `src/TwilioSdk/Requests/ProxyV1Session/DeleteSessionRequest.cs` |

### FetchSession

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSession(FetchSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `ProxyV1ServiceSession`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSessionRequest` | `src/TwilioSdk/Requests/ProxyV1Session/FetchSessionRequest.cs` |
| `ProxyV1ServiceSession` | `src/TwilioSdk/Models/ProxyV1ServiceSession.cs` |

### ListSession

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSession(ListSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSessionResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSessionRequest` | `src/TwilioSdk/Requests/ProxyV1Session/ListSessionRequest.cs` |
| `ListSessionResponse` | `src/TwilioSdk/Models/ListSessionResponse.cs` |

### UpdateSession

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSession(UpdateSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `ProxyV1ServiceSession`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSessionRequest` | `src/TwilioSdk/Requests/ProxyV1Session/UpdateSessionRequest.cs` |
| `SessionEnumStatus` | `src/TwilioSdk/Models/Enums/SessionEnumStatus.cs` |
| `ProxyV1ServiceSession` | `src/TwilioSdk/Models/ProxyV1ServiceSession.cs` |

