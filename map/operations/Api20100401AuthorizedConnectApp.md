<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401AuthorizedConnectApp — operations

Accessor: `client.Api20100401AuthorizedConnectApp` · Source: `src/TwilioSdk/Api/Api20100401AuthorizedConnectApp.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchAuthorizedConnectApp

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchAuthorizedConnectApp(FetchAuthorizedConnectAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ConnectAppSid`
- **Returns**: `ApiV2010AccountAuthorizedConnectApp`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchAuthorizedConnectAppRequest` | `src/TwilioSdk/Requests/Api20100401AuthorizedConnectApp/FetchAuthorizedConnectAppRequest.cs` |
| `ApiV2010AccountAuthorizedConnectApp` | `src/TwilioSdk/Models/ApiV2010AccountAuthorizedConnectApp.cs` |

### ListAuthorizedConnectApp

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListAuthorizedConnectApp(ListAuthorizedConnectAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListAuthorizedConnectAppResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListAuthorizedConnectAppRequest` | `src/TwilioSdk/Requests/Api20100401AuthorizedConnectApp/ListAuthorizedConnectAppRequest.cs` |
| `ListAuthorizedConnectAppResponse` | `src/TwilioSdk/Models/ListAuthorizedConnectAppResponse.cs` |

