<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1DomainConfigMessagingServiceApi — operations

Accessor: `client.MessagingV1DomainConfigMessagingServiceApi` · Source: `src/TwilioSdk/Api/MessagingV1DomainConfigMessagingServiceApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchDomainConfigMessagingService

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchDomainConfigMessagingService(FetchDomainConfigMessagingServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MessagingServiceSid`
- **Returns**: `MessagingV1DomainConfigMessagingService`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchDomainConfigMessagingServiceRequest` | `src/TwilioSdk/Requests/MessagingV1DomainConfigMessagingServiceApi/FetchDomainConfigMessagingServiceRequest.cs` |
| `MessagingV1DomainConfigMessagingService` | `src/TwilioSdk/Models/MessagingV1DomainConfigMessagingService.cs` |

