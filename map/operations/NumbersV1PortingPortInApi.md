<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV1PortingPortInApi — operations

Accessor: `client.NumbersV1PortingPortInApi` · Source: `src/TwilioSdk/Api/NumbersV1PortingPortInApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePortingPortIn

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreatePortingPortIn(CreatePortingPortInRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `NumbersV1PortingPortIn`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreatePortingPortInRequest` | `src/TwilioSdk/Requests/NumbersV1PortingPortInApi/CreatePortingPortInRequest.cs` |
| `PortInRequest` | `src/TwilioSdk/Models/PortInRequest.cs` |
| `NumbersV1PortingPortIn` | `src/TwilioSdk/Models/NumbersV1PortingPortIn.cs` |

### DeletePortingPortIn

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeletePortingPortIn(DeletePortingPortInRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PortInRequestSid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeletePortingPortInRequest` | `src/TwilioSdk/Requests/NumbersV1PortingPortInApi/DeletePortingPortInRequest.cs` |

### FetchPortingPortIn

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchPortingPortIn(FetchPortingPortInRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PortInRequestSid`
- **Returns**: `NumbersV1PortingPortIn`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchPortingPortInRequest` | `src/TwilioSdk/Requests/NumbersV1PortingPortInApi/FetchPortingPortInRequest.cs` |
| `NumbersV1PortingPortIn` | `src/TwilioSdk/Models/NumbersV1PortingPortIn.cs` |

### ListPortInRequests

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListPortInRequests(ListPortInRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `Token` ← `Token`, `Size` ← `Size`, `PortInRequestSid` ← `PortInRequestSid`, `PortInRequestStatus` ← `PortInRequestStatus`, `CreatedBefore` ← `CreatedBefore`, `CreatedAfter` ← `CreatedAfter`
- **Returns**: `ListPortInRequestsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListPortInRequestsRequest` | `src/TwilioSdk/Requests/NumbersV1PortingPortInApi/ListPortInRequestsRequest.cs` |
| `ListPortInRequestsResponse` | `src/TwilioSdk/Models/ListPortInRequestsResponse.cs` |

