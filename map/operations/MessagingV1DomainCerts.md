<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1DomainCerts — operations

Accessor: `client.MessagingV1DomainCerts` · Source: `src/TwilioSdk/Api/MessagingV1DomainCerts.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteDomainCertV4

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteDomainCertV4(DeleteDomainCertV4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainSid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteDomainCertV4Request` | `src/TwilioSdk/Requests/MessagingV1DomainCerts/DeleteDomainCertV4Request.cs` |

### FetchDomainCertV4

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchDomainCertV4(FetchDomainCertV4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainSid`
- **Returns**: `MessagingV1DomainCertV4`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchDomainCertV4Request` | `src/TwilioSdk/Requests/MessagingV1DomainCerts/FetchDomainCertV4Request.cs` |
| `MessagingV1DomainCertV4` | `src/TwilioSdk/Models/MessagingV1DomainCertV4.cs` |

### UpdateDomainCertV4

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateDomainCertV4(UpdateDomainCertV4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainSid`, `TlsCert`
- **Returns**: `MessagingV1DomainCertV4`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateDomainCertV4Request` | `src/TwilioSdk/Requests/MessagingV1DomainCerts/UpdateDomainCertV4Request.cs` |
| `MessagingV1DomainCertV4` | `src/TwilioSdk/Models/MessagingV1DomainCertV4.cs` |

