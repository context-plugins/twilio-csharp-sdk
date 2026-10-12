<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1BrandRegistrationOtp — operations

Accessor: `client.MessagingV1BrandRegistrationOtp` · Source: `src/TwilioSdk/Api/MessagingV1BrandRegistrationOtp.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBrandRegistrationOtp

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateBrandRegistrationOtp(CreateBrandRegistrationOtpRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BrandRegistrationSid`
- **Returns**: `MessagingV1BrandRegistrationsBrandRegistrationOtp`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateBrandRegistrationOtpRequest` | `src/TwilioSdk/Requests/MessagingV1BrandRegistrationOtp/CreateBrandRegistrationOtpRequest.cs` |
| `MessagingV1BrandRegistrationsBrandRegistrationOtp` | `src/TwilioSdk/Models/MessagingV1BrandRegistrationsBrandRegistrationOtp.cs` |

