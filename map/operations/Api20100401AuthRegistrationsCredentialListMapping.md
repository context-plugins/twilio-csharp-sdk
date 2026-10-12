<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401AuthRegistrationsCredentialListMapping — operations

Accessor: `client.Api20100401AuthRegistrationsCredentialListMapping` · Source: `src/TwilioSdk/Api/Api20100401AuthRegistrationsCredentialListMapping.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSipAuthRegistrationsCredentialListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSipAuthRegistrationsCredentialListMapping(CreateSipAuthRegistrationsCredentialListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`, `CredentialListSid`
- **Returns**: `SipAuthRegistrationsCredentialListMapping`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSipAuthRegistrationsCredentialListMappingRequest` | `src/TwilioSdk/Requests/Api20100401AuthRegistrationsCredentialListMapping/CreateSipAuthRegistrationsCredentialListMappingRequest.cs` |
| `SipAuthRegistrationsCredentialListMapping` | `src/TwilioSdk/Models/SipAuthRegistrationsCredentialListMapping.cs` |

### DeleteSipAuthRegistrationsCredentialListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSipAuthRegistrationsCredentialListMapping(DeleteSipAuthRegistrationsCredentialListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSipAuthRegistrationsCredentialListMappingRequest` | `src/TwilioSdk/Requests/Api20100401AuthRegistrationsCredentialListMapping/DeleteSipAuthRegistrationsCredentialListMappingRequest.cs` |

### FetchSipAuthRegistrationsCredentialListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSipAuthRegistrationsCredentialListMapping(FetchSipAuthRegistrationsCredentialListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`, `Sid`
- **Returns**: `SipAuthRegistrationsCredentialListMapping`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSipAuthRegistrationsCredentialListMappingRequest` | `src/TwilioSdk/Requests/Api20100401AuthRegistrationsCredentialListMapping/FetchSipAuthRegistrationsCredentialListMappingRequest.cs` |
| `SipAuthRegistrationsCredentialListMapping` | `src/TwilioSdk/Models/SipAuthRegistrationsCredentialListMapping.cs` |

### ListSipAuthRegistrationsCredentialListMapping

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSipAuthRegistrationsCredentialListMapping(ListSipAuthRegistrationsCredentialListMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSipAuthRegistrationsCredentialListMappingResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSipAuthRegistrationsCredentialListMappingRequest` | `src/TwilioSdk/Requests/Api20100401AuthRegistrationsCredentialListMapping/ListSipAuthRegistrationsCredentialListMappingRequest.cs` |
| `ListSipAuthRegistrationsCredentialListMappingResponse` | `src/TwilioSdk/Models/ListSipAuthRegistrationsCredentialListMappingResponse.cs` |

