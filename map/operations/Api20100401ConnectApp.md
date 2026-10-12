<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401ConnectApp — operations

Accessor: `client.Api20100401ConnectApp` · Source: `src/TwilioSdk/Api/Api20100401ConnectApp.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteConnectApp

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteConnectApp(DeleteConnectAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteConnectAppRequest` | `src/TwilioSdk/Requests/Api20100401ConnectApp/DeleteConnectAppRequest.cs` |

### FetchConnectApp

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConnectApp(FetchConnectAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountConnectApp`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchConnectAppRequest` | `src/TwilioSdk/Requests/Api20100401ConnectApp/FetchConnectAppRequest.cs` |
| `ApiV2010AccountConnectApp` | `src/TwilioSdk/Models/ApiV2010AccountConnectApp.cs` |

### ListConnectApp

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListConnectApp(ListConnectAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListConnectAppResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListConnectAppRequest` | `src/TwilioSdk/Requests/Api20100401ConnectApp/ListConnectAppRequest.cs` |
| `ListConnectAppResponse` | `src/TwilioSdk/Models/ListConnectAppResponse.cs` |

### UpdateConnectApp

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateConnectApp(UpdateConnectAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountConnectApp`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateConnectAppRequest` | `src/TwilioSdk/Requests/Api20100401ConnectApp/UpdateConnectAppRequest.cs` |
| `DeauthorizeCallbackMethod1` | `src/TwilioSdk/Models/Enums/DeauthorizeCallbackMethod1.cs` |
| `ConnectAppEnumPermission` | `src/TwilioSdk/Models/Enums/ConnectAppEnumPermission.cs` |
| `ApiV2010AccountConnectApp` | `src/TwilioSdk/Models/ApiV2010AccountConnectApp.cs` |

