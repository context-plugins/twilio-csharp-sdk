<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401CredentialListMapping — operations

Accessor: `client.Api20100401CredentialListMapping` · Source: `src/TwilioSdk/Api/Api20100401CredentialListMapping.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSipCredentialListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSipCredentialListMapping(CreateSipCredentialListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`, `CredentialListSid`
- **Returns**: `ApiV2010AccountSipSipDomainSipCredentialListMapping`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSipCredentialListMappingRequest` | `src/TwilioSdk/Requests/Api20100401CredentialListMapping/CreateSipCredentialListMappingRequest.cs` |
| `ApiV2010AccountSipSipDomainSipCredentialListMapping` | `src/TwilioSdk/Models/ApiV2010AccountSipSipDomainSipCredentialListMapping.cs` |

### DeleteSipCredentialListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSipCredentialListMapping(DeleteSipCredentialListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSipCredentialListMappingRequest` | `src/TwilioSdk/Requests/Api20100401CredentialListMapping/DeleteSipCredentialListMappingRequest.cs` |

### FetchSipCredentialListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSipCredentialListMapping(FetchSipCredentialListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`, `Sid`
- **Returns**: `ApiV2010AccountSipSipDomainSipCredentialListMapping`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSipCredentialListMappingRequest` | `src/TwilioSdk/Requests/Api20100401CredentialListMapping/FetchSipCredentialListMappingRequest.cs` |
| `ApiV2010AccountSipSipDomainSipCredentialListMapping` | `src/TwilioSdk/Models/ApiV2010AccountSipSipDomainSipCredentialListMapping.cs` |

### ListSipCredentialListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSipCredentialListMapping(ListSipCredentialListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSipCredentialListMappingResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSipCredentialListMappingRequest` | `src/TwilioSdk/Requests/Api20100401CredentialListMapping/ListSipCredentialListMappingRequest.cs` |
| `ListSipCredentialListMappingResponse` | `src/TwilioSdk/Models/ListSipCredentialListMappingResponse.cs` |

