<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401NewKey — operations

Accessor: `client.Api20100401NewKey` · Source: `src/TwilioSdk/Api/Api20100401NewKey.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateNewKey

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateNewKey(CreateNewKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Returns**: `ApiV2010AccountNewKey`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateNewKeyRequest` | `src/TwilioSdk/Requests/Api20100401NewKey/CreateNewKeyRequest.cs` |
| `ApiV2010AccountNewKey` | `src/TwilioSdk/Models/ApiV2010AccountNewKey.cs` |

