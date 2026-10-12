<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1LinkshorteningMessagingServiceApi — operations

Accessor: `client.MessagingV1LinkshorteningMessagingServiceApi` · Source: `src/TwilioSdk/Api/MessagingV1LinkshorteningMessagingServiceApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLinkshorteningMessagingService

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateLinkshorteningMessagingService(CreateLinkshorteningMessagingServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainSid`, `MessagingServiceSid`
- **Returns**: `MessagingV1LinkshorteningMessagingService`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateLinkshorteningMessagingServiceRequest` | `src/TwilioSdk/Requests/MessagingV1LinkshorteningMessagingServiceApi/CreateLinkshorteningMessagingServiceRequest.cs` |
| `MessagingV1LinkshorteningMessagingService` | `src/TwilioSdk/Models/MessagingV1LinkshorteningMessagingService.cs` |

### DeleteLinkshorteningMessagingService

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteLinkshorteningMessagingService(DeleteLinkshorteningMessagingServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainSid`, `MessagingServiceSid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteLinkshorteningMessagingServiceRequest` | `src/TwilioSdk/Requests/MessagingV1LinkshorteningMessagingServiceApi/DeleteLinkshorteningMessagingServiceRequest.cs` |

