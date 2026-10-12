<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1ConfigurationApi — operations

Accessor: `client.FlexV1ConfigurationApi` · Source: `src/TwilioSdk/Api/FlexV1ConfigurationApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchConfiguration3

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConfiguration3(FetchConfiguration3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `UiVersion` ← `UiVersion`
- **Returns**: `FlexV1Configuration`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchConfiguration3Request` | `src/TwilioSdk/Requests/FlexV1ConfigurationApi/FetchConfiguration3Request.cs` |
| `FlexV1Configuration` | `src/TwilioSdk/Models/FlexV1Configuration.cs` |

### UpdateConfiguration3

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateConfiguration3(UpdateConfiguration3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `FlexV1Configuration`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateConfiguration3Request` | `src/TwilioSdk/Requests/FlexV1ConfigurationApi/UpdateConfiguration3Request.cs` |
| `FlexV1Configuration` | `src/TwilioSdk/Models/FlexV1Configuration.cs` |

