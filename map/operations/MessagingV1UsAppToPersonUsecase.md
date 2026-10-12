<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1UsAppToPersonUsecase — operations

Accessor: `client.MessagingV1UsAppToPersonUsecase` · Source: `src/TwilioSdk/Api/MessagingV1UsAppToPersonUsecase.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchUsAppToPersonUsecase

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchUsAppToPersonUsecase(FetchUsAppToPersonUsecaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MessagingServiceSid`
- **Query params (wire ← C#)**: `BrandRegistrationSid` ← `BrandRegistrationSid`
- **Returns**: `MessagingV1ServiceUsAppToPersonUsecase`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchUsAppToPersonUsecaseRequest` | `src/TwilioSdk/Requests/MessagingV1UsAppToPersonUsecase/FetchUsAppToPersonUsecaseRequest.cs` |
| `MessagingV1ServiceUsAppToPersonUsecase` | `src/TwilioSdk/Models/MessagingV1ServiceUsAppToPersonUsecase.cs` |

