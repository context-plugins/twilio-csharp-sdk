<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401MediaInstance — operations

Accessor: `client.Api20100401MediaInstance` · Source: `src/TwilioSdk/Api/Api20100401MediaInstance.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteMedia

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteMedia(DeleteMediaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `MessageSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteMediaRequest` | `src/TwilioSdk/Requests/Api20100401MediaInstance/DeleteMediaRequest.cs` |

### FetchMedia

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchMedia(FetchMediaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `MessageSid`, `Sid`
- **Returns**: `ApiV2010AccountMessageMedia`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchMediaRequest` | `src/TwilioSdk/Requests/Api20100401MediaInstance/FetchMediaRequest.cs` |
| `ApiV2010AccountMessageMedia` | `src/TwilioSdk/Models/ApiV2010AccountMessageMedia.cs` |

