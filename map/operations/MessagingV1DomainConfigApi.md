<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1DomainConfigApi — operations

Accessor: `client.MessagingV1DomainConfigApi` · Source: `src/TwilioSdk/Api/MessagingV1DomainConfigApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchDomainConfig

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchDomainConfig(FetchDomainConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainSid`
- **Returns**: `MessagingV1DomainConfig`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchDomainConfigRequest` | `src/TwilioSdk/Requests/MessagingV1DomainConfigApi/FetchDomainConfigRequest.cs` |
| `MessagingV1DomainConfig` | `src/TwilioSdk/Models/MessagingV1DomainConfig.cs` |

### UpdateDomainConfig

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateDomainConfig(UpdateDomainConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainSid`
- **Returns**: `MessagingV1DomainConfig`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateDomainConfigRequest` | `src/TwilioSdk/Requests/MessagingV1DomainConfigApi/UpdateDomainConfigRequest.cs` |
| `MessagingV1DomainConfig` | `src/TwilioSdk/Models/MessagingV1DomainConfig.cs` |

