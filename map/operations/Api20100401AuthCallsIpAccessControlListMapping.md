<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401AuthCallsIpAccessControlListMapping — operations

Accessor: `client.Api20100401AuthCallsIpAccessControlListMapping` · Source: `src/TwilioSdk/Api/Api20100401AuthCallsIpAccessControlListMapping.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSipAuthCallsIpAccessControlListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSipAuthCallsIpAccessControlListMapping(CreateSipAuthCallsIpAccessControlListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`, `IpAccessControlListSid`
- **Returns**: `SipAuthCallsIpAccessControlListMapping`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSipAuthCallsIpAccessControlListMappingRequest` | `src/TwilioSdk/Requests/Api20100401AuthCallsIpAccessControlListMapping/CreateSipAuthCallsIpAccessControlListMappingRequest.cs` |
| `SipAuthCallsIpAccessControlListMapping` | `src/TwilioSdk/Models/SipAuthCallsIpAccessControlListMapping.cs` |

### DeleteSipAuthCallsIpAccessControlListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSipAuthCallsIpAccessControlListMapping(DeleteSipAuthCallsIpAccessControlListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSipAuthCallsIpAccessControlListMappingRequest` | `src/TwilioSdk/Requests/Api20100401AuthCallsIpAccessControlListMapping/DeleteSipAuthCallsIpAccessControlListMappingRequest.cs` |

### FetchSipAuthCallsIpAccessControlListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSipAuthCallsIpAccessControlListMapping(FetchSipAuthCallsIpAccessControlListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`, `Sid`
- **Returns**: `SipAuthCallsIpAccessControlListMapping`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSipAuthCallsIpAccessControlListMappingRequest` | `src/TwilioSdk/Requests/Api20100401AuthCallsIpAccessControlListMapping/FetchSipAuthCallsIpAccessControlListMappingRequest.cs` |
| `SipAuthCallsIpAccessControlListMapping` | `src/TwilioSdk/Models/SipAuthCallsIpAccessControlListMapping.cs` |

### ListSipAuthCallsIpAccessControlListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSipAuthCallsIpAccessControlListMapping(ListSipAuthCallsIpAccessControlListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSipAuthCallsIpAccessControlListMappingResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSipAuthCallsIpAccessControlListMappingRequest` | `src/TwilioSdk/Requests/Api20100401AuthCallsIpAccessControlListMapping/ListSipAuthCallsIpAccessControlListMappingRequest.cs` |
| `ListSipAuthCallsIpAccessControlListMappingResponse` | `src/TwilioSdk/Models/ListSipAuthCallsIpAccessControlListMappingResponse.cs` |

