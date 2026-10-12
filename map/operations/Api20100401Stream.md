<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Stream — operations

Accessor: `client.Api20100401Stream` · Source: `src/TwilioSdk/Api/Api20100401Stream.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStream

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateStream(CreateStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`, `Url`
- **Returns**: `ApiV2010AccountCallStream`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateStreamRequest` | `src/TwilioSdk/Requests/Api20100401Stream/CreateStreamRequest.cs` |
| `StreamEnumTrack` | `src/TwilioSdk/Models/Enums/StreamEnumTrack.cs` |
| `StatusCallbackMethod19` | `src/TwilioSdk/Models/Enums/StatusCallbackMethod19.cs` |
| `ApiV2010AccountCallStream` | `src/TwilioSdk/Models/ApiV2010AccountCallStream.cs` |

### UpdateStream

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateStream(UpdateStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`, `Sid`, `Status`
- **Returns**: `ApiV2010AccountCallStream`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateStreamRequest` | `src/TwilioSdk/Requests/Api20100401Stream/UpdateStreamRequest.cs` |
| `StreamEnumUpdateStatus` | `src/TwilioSdk/Models/Enums/StreamEnumUpdateStatus.cs` |
| `ApiV2010AccountCallStream` | `src/TwilioSdk/Models/ApiV2010AccountCallStream.cs` |

