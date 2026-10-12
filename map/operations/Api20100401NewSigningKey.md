<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401NewSigningKey — operations

Accessor: `client.Api20100401NewSigningKey` · Source: `src/TwilioSdk/Api/Api20100401NewSigningKey.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateNewSigningKey

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateNewSigningKey(CreateNewSigningKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Returns**: `ApiV2010AccountNewSigningKey`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateNewSigningKeyRequest` | `src/TwilioSdk/Requests/Api20100401NewSigningKey/CreateNewSigningKeyRequest.cs` |
| `ApiV2010AccountNewSigningKey` | `src/TwilioSdk/Models/ApiV2010AccountNewSigningKey.cs` |

