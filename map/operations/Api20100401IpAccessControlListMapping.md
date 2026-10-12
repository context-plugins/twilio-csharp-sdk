<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401IpAccessControlListMapping — operations

Accessor: `client.Api20100401IpAccessControlListMapping` · Source: `src/TwilioSdk/Api/Api20100401IpAccessControlListMapping.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSipIpAccessControlListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSipIpAccessControlListMapping(CreateSipIpAccessControlListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`, `IpAccessControlListSid`
- **Returns**: `ApiV2010AccountSipSipDomainSipIpAccessControlListMapping`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSipIpAccessControlListMappingRequest` | `src/TwilioSdk/Requests/Api20100401IpAccessControlListMapping/CreateSipIpAccessControlListMappingRequest.cs` |
| `ApiV2010AccountSipSipDomainSipIpAccessControlListMapping` | `src/TwilioSdk/Models/ApiV2010AccountSipSipDomainSipIpAccessControlListMapping.cs` |

### DeleteSipIpAccessControlListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSipIpAccessControlListMapping(DeleteSipIpAccessControlListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSipIpAccessControlListMappingRequest` | `src/TwilioSdk/Requests/Api20100401IpAccessControlListMapping/DeleteSipIpAccessControlListMappingRequest.cs` |

### FetchSipIpAccessControlListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSipIpAccessControlListMapping(FetchSipIpAccessControlListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`, `Sid`
- **Returns**: `ApiV2010AccountSipSipDomainSipIpAccessControlListMapping`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSipIpAccessControlListMappingRequest` | `src/TwilioSdk/Requests/Api20100401IpAccessControlListMapping/FetchSipIpAccessControlListMappingRequest.cs` |
| `ApiV2010AccountSipSipDomainSipIpAccessControlListMapping` | `src/TwilioSdk/Models/ApiV2010AccountSipSipDomainSipIpAccessControlListMapping.cs` |

### ListSipIpAccessControlListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSipIpAccessControlListMapping(ListSipIpAccessControlListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSipIpAccessControlListMappingResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSipIpAccessControlListMappingRequest` | `src/TwilioSdk/Requests/Api20100401IpAccessControlListMapping/ListSipIpAccessControlListMappingRequest.cs` |
| `ListSipIpAccessControlListMappingResponse` | `src/TwilioSdk/Models/ListSipIpAccessControlListMappingResponse.cs` |

