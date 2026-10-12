<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1BrandVetting — operations

Accessor: `client.MessagingV1BrandVetting` · Source: `src/TwilioSdk/Api/MessagingV1BrandVetting.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBrandVetting

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateBrandVetting(CreateBrandVettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BrandSid`, `VettingProvider`
- **Returns**: `MessagingV1BrandRegistrationsBrandVetting`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateBrandVettingRequest` | `src/TwilioSdk/Requests/MessagingV1BrandVetting/CreateBrandVettingRequest.cs` |
| `BrandVettingEnumVettingProvider` | `src/TwilioSdk/Models/Enums/BrandVettingEnumVettingProvider.cs` |
| `MessagingV1BrandRegistrationsBrandVetting` | `src/TwilioSdk/Models/MessagingV1BrandRegistrationsBrandVetting.cs` |

### FetchBrandVetting

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchBrandVetting(FetchBrandVettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BrandSid`, `BrandVettingSid`
- **Returns**: `MessagingV1BrandRegistrationsBrandVetting`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchBrandVettingRequest` | `src/TwilioSdk/Requests/MessagingV1BrandVetting/FetchBrandVettingRequest.cs` |
| `MessagingV1BrandRegistrationsBrandVetting` | `src/TwilioSdk/Models/MessagingV1BrandRegistrationsBrandVetting.cs` |

### ListBrandVetting

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListBrandVetting(ListBrandVettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BrandSid`
- **Query params (wire ← C#)**: `VettingProvider` ← `VettingProvider`
- **Returns**: `ListBrandVettingResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListBrandVettingRequest` | `src/TwilioSdk/Requests/MessagingV1BrandVetting/ListBrandVettingRequest.cs` |
| `BrandVettingEnumVettingProvider` | `src/TwilioSdk/Models/Enums/BrandVettingEnumVettingProvider.cs` |
| `ListBrandVettingResponse` | `src/TwilioSdk/Models/ListBrandVettingResponse.cs` |

