<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1BrandRegistration — operations

Accessor: `client.MessagingV1BrandRegistration` · Source: `src/TwilioSdk/Api/MessagingV1BrandRegistration.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBrandRegistrations

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateBrandRegistrations(CreateBrandRegistrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerProfileBundleSid`, `A2PProfileBundleSid`
- **Returns**: `MessagingV1BrandRegistrations`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateBrandRegistrationsRequest` | `src/TwilioSdk/Requests/MessagingV1BrandRegistration/CreateBrandRegistrationsRequest.cs` |
| `MessagingV1BrandRegistrations` | `src/TwilioSdk/Models/MessagingV1BrandRegistrations.cs` |

### FetchBrandRegistrations

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchBrandRegistrations(FetchBrandRegistrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `MessagingV1BrandRegistrations`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchBrandRegistrationsRequest` | `src/TwilioSdk/Requests/MessagingV1BrandRegistration/FetchBrandRegistrationsRequest.cs` |
| `MessagingV1BrandRegistrations` | `src/TwilioSdk/Models/MessagingV1BrandRegistrations.cs` |

### ListBrandRegistrations

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListBrandRegistrations(ListBrandRegistrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListBrandRegistrationsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListBrandRegistrationsRequest` | `src/TwilioSdk/Requests/MessagingV1BrandRegistration/ListBrandRegistrationsRequest.cs` |
| `ListBrandRegistrationsResponse` | `src/TwilioSdk/Models/ListBrandRegistrationsResponse.cs` |

### UpdateBrandRegistrations

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateBrandRegistrations(UpdateBrandRegistrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `MessagingV1BrandRegistrations`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateBrandRegistrationsRequest` | `src/TwilioSdk/Requests/MessagingV1BrandRegistration/UpdateBrandRegistrationsRequest.cs` |
| `MessagingV1BrandRegistrations` | `src/TwilioSdk/Models/MessagingV1BrandRegistrations.cs` |

