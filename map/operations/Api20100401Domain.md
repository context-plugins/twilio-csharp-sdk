<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Domain — operations

Accessor: `client.Api20100401Domain` · Source: `src/TwilioSdk/Api/Api20100401Domain.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSipDomain

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSipDomain(CreateSipDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `DomainName`
- **Returns**: `ApiV2010AccountSipSipDomain`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSipDomainRequest` | `src/TwilioSdk/Requests/Api20100401Domain/CreateSipDomainRequest.cs` |
| `VoiceMethod7` | `src/TwilioSdk/Models/Enums/VoiceMethod7.cs` |
| `VoiceFallbackMethod7` | `src/TwilioSdk/Models/Enums/VoiceFallbackMethod7.cs` |
| `VoiceStatusCallbackMethod1` | `src/TwilioSdk/Models/Enums/VoiceStatusCallbackMethod1.cs` |
| `ApiV2010AccountSipSipDomain` | `src/TwilioSdk/Models/ApiV2010AccountSipSipDomain.cs` |

### DeleteSipDomain

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteSipDomain(DeleteSipDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSipDomainRequest` | `src/TwilioSdk/Requests/Api20100401Domain/DeleteSipDomainRequest.cs` |

### FetchSipDomain

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSipDomain(FetchSipDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountSipSipDomain`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSipDomainRequest` | `src/TwilioSdk/Requests/Api20100401Domain/FetchSipDomainRequest.cs` |
| `ApiV2010AccountSipSipDomain` | `src/TwilioSdk/Models/ApiV2010AccountSipSipDomain.cs` |

### ListSipDomain

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSipDomain(ListSipDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSipDomainResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSipDomainRequest` | `src/TwilioSdk/Requests/Api20100401Domain/ListSipDomainRequest.cs` |
| `ListSipDomainResponse` | `src/TwilioSdk/Models/ListSipDomainResponse.cs` |

### UpdateSipDomain

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSipDomain(UpdateSipDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountSipSipDomain`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSipDomainRequest` | `src/TwilioSdk/Requests/Api20100401Domain/UpdateSipDomainRequest.cs` |
| `VoiceFallbackMethod7` | `src/TwilioSdk/Models/Enums/VoiceFallbackMethod7.cs` |
| `VoiceMethod15` | `src/TwilioSdk/Models/Enums/VoiceMethod15.cs` |
| `VoiceStatusCallbackMethod1` | `src/TwilioSdk/Models/Enums/VoiceStatusCallbackMethod1.cs` |
| `ApiV2010AccountSipSipDomain` | `src/TwilioSdk/Models/ApiV2010AccountSipSipDomain.cs` |

