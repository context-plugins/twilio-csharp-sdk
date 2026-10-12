<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1DomainValidateDns — operations

Accessor: `client.MessagingV1DomainValidateDns` · Source: `src/TwilioSdk/Api/MessagingV1DomainValidateDns.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchDomainDnsValidation

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchDomainDnsValidation(FetchDomainDnsValidationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainSid`
- **Returns**: `MessagingV1DomainDnsValidation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchDomainDnsValidationRequest` | `src/TwilioSdk/Requests/MessagingV1DomainValidateDns/FetchDomainDnsValidationRequest.cs` |
| `MessagingV1DomainDnsValidation` | `src/TwilioSdk/Models/MessagingV1DomainDnsValidation.cs` |

