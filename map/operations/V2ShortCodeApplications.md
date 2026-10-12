<!-- Generated file — do not edit; regenerated with the SDK. -->

# V2ShortCodeApplications — operations

Accessor: `client.V2ShortCodeApplications` · Source: `src/TwilioSdk/Api/V2ShortCodeApplications.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateShortCodeApplication

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateShortCodeApplication(CreateShortCodeApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CreateShortCodeApplicationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateShortCodeApplicationOperationRequest` | `src/TwilioSdk/Requests/V2ShortCodeApplications/CreateShortCodeApplicationOperationRequest.cs` |
| `CreateShortCodeApplicationRequest` | `src/TwilioSdk/Models/CreateShortCodeApplicationRequest.cs` |
| `CreateShortCodeApplicationResponse` | `src/TwilioSdk/Models/CreateShortCodeApplicationResponse.cs` |

### FetchShortCodeApplication

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchShortCodeApplication(FetchShortCodeApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ShortCodeApplication`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchShortCodeApplicationRequest` | `src/TwilioSdk/Requests/V2ShortCodeApplications/FetchShortCodeApplicationRequest.cs` |
| `ShortCodeApplication` | `src/TwilioSdk/Models/ShortCodeApplication.cs` |

### ListShortCodeApplications

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListShortCodeApplications(ListShortCodeApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `AccountSid` ← `AccountSid`, `IsoCountry` ← `IsoCountry`, `Status` ← `Status`, `FriendlyName` ← `FriendlyName`, `Sid` ← `Sid`, `PageSize` ← `PageSize`, `Page` ← `Page`
- **Returns**: `ShortCodeApplicationResponsePage`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListShortCodeApplicationsRequest` | `src/TwilioSdk/Requests/V2ShortCodeApplications/ListShortCodeApplicationsRequest.cs` |
| `ShortCodeApplicationResponsePage` | `src/TwilioSdk/Models/ShortCodeApplicationResponsePage.cs` |

