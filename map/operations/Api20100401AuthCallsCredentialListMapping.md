<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401AuthCallsCredentialListMapping — operations

Accessor: `client.Api20100401AuthCallsCredentialListMapping` · Source: `src/TwilioSdk/Api/Api20100401AuthCallsCredentialListMapping.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSipAuthCallsCredentialListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSipAuthCallsCredentialListMapping(CreateSipAuthCallsCredentialListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`, `CredentialListSid`
- **Returns**: `ApiV2010AccountSipSipDomainSipAuthSipAuthCallsSipAuthCallsCredentialListMapping`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSipAuthCallsCredentialListMappingRequest` | `src/TwilioSdk/Requests/Api20100401AuthCallsCredentialListMapping/CreateSipAuthCallsCredentialListMappingRequest.cs` |
| `ApiV2010AccountSipSipDomainSipAuthSipAuthCallsSipAuthCallsCredentialListMapping` | `src/TwilioSdk/Models/ApiV2010AccountSipSipDomainSipAuthSipAuthCallsSipAuthCallsCredentialListMapping.cs` |

### DeleteSipAuthCallsCredentialListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSipAuthCallsCredentialListMapping(DeleteSipAuthCallsCredentialListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSipAuthCallsCredentialListMappingRequest` | `src/TwilioSdk/Requests/Api20100401AuthCallsCredentialListMapping/DeleteSipAuthCallsCredentialListMappingRequest.cs` |

### FetchSipAuthCallsCredentialListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSipAuthCallsCredentialListMapping(FetchSipAuthCallsCredentialListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`, `Sid`
- **Returns**: `ApiV2010AccountSipSipDomainSipAuthSipAuthCallsSipAuthCallsCredentialListMapping`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSipAuthCallsCredentialListMappingRequest` | `src/TwilioSdk/Requests/Api20100401AuthCallsCredentialListMapping/FetchSipAuthCallsCredentialListMappingRequest.cs` |
| `ApiV2010AccountSipSipDomainSipAuthSipAuthCallsSipAuthCallsCredentialListMapping` | `src/TwilioSdk/Models/ApiV2010AccountSipSipDomainSipAuthSipAuthCallsSipAuthCallsCredentialListMapping.cs` |

### ListSipAuthCallsCredentialListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSipAuthCallsCredentialListMapping(ListSipAuthCallsCredentialListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSipAuthCallsCredentialListMappingResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSipAuthCallsCredentialListMappingRequest` | `src/TwilioSdk/Requests/Api20100401AuthCallsCredentialListMapping/ListSipAuthCallsCredentialListMappingRequest.cs` |
| `ListSipAuthCallsCredentialListMappingResponse` | `src/TwilioSdk/Models/ListSipAuthCallsCredentialListMappingResponse.cs` |

