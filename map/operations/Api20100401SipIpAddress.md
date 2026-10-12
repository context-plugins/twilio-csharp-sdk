<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401SipIpAddress — operations

Accessor: `client.Api20100401SipIpAddress` · Source: `src/TwilioSdk/Api/Api20100401SipIpAddress.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSipIpAddress

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSipIpAddress(CreateSipIpAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `IpAccessControlListSid`, `FriendlyName`, `IpAddress`
- **Returns**: `ApiV2010AccountSipSipIpAccessControlListSipIpAddress`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSipIpAddressRequest` | `src/TwilioSdk/Requests/Api20100401SipIpAddress/CreateSipIpAddressRequest.cs` |
| `ApiV2010AccountSipSipIpAccessControlListSipIpAddress` | `src/TwilioSdk/Models/ApiV2010AccountSipSipIpAccessControlListSipIpAddress.cs` |

### DeleteSipIpAddress

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSipIpAddress(DeleteSipIpAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `IpAccessControlListSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSipIpAddressRequest` | `src/TwilioSdk/Requests/Api20100401SipIpAddress/DeleteSipIpAddressRequest.cs` |

### FetchSipIpAddress

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSipIpAddress(FetchSipIpAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `IpAccessControlListSid`, `Sid`
- **Returns**: `ApiV2010AccountSipSipIpAccessControlListSipIpAddress`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSipIpAddressRequest` | `src/TwilioSdk/Requests/Api20100401SipIpAddress/FetchSipIpAddressRequest.cs` |
| `ApiV2010AccountSipSipIpAccessControlListSipIpAddress` | `src/TwilioSdk/Models/ApiV2010AccountSipSipIpAccessControlListSipIpAddress.cs` |

### ListSipIpAddress

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSipIpAddress(ListSipIpAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `IpAccessControlListSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSipIpAddressResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSipIpAddressRequest` | `src/TwilioSdk/Requests/Api20100401SipIpAddress/ListSipIpAddressRequest.cs` |
| `ListSipIpAddressResponse` | `src/TwilioSdk/Models/ListSipIpAddressResponse.cs` |

### UpdateSipIpAddress

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSipIpAddress(UpdateSipIpAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `IpAccessControlListSid`, `Sid`
- **Returns**: `ApiV2010AccountSipSipIpAccessControlListSipIpAddress`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSipIpAddressRequest` | `src/TwilioSdk/Requests/Api20100401SipIpAddress/UpdateSipIpAddressRequest.cs` |
| `ApiV2010AccountSipSipIpAccessControlListSipIpAddress` | `src/TwilioSdk/Models/ApiV2010AccountSipSipIpAccessControlListSipIpAddress.cs` |

