<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV2DomainCerts — operations

Accessor: `client.MessagingV2DomainCerts` · Source: `src/TwilioSdk/Api/MessagingV2DomainCerts.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchDomainCertV42

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchDomainCertV42(FetchDomainCertV42Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainSid`
- **Returns**: `MessagingV2DomainCertV4`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchDomainCertV42Request` | `src/TwilioSdk/Requests/MessagingV2DomainCerts/FetchDomainCertV42Request.cs` |
| `MessagingV2DomainCertV4` | `src/TwilioSdk/Models/MessagingV2DomainCertV4.cs` |

