<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401CallTranscription — operations

Accessor: `client.Api20100401CallTranscription` · Source: `src/TwilioSdk/Api/Api20100401CallTranscription.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRealtimeTranscription

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateRealtimeTranscription(CreateRealtimeTranscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`
- **Returns**: `ApiV2010AccountCallRealtimeTranscription`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateRealtimeTranscriptionRequest` | `src/TwilioSdk/Requests/Api20100401CallTranscription/CreateRealtimeTranscriptionRequest.cs` |
| `RealtimeTranscriptionEnumTrack` | `src/TwilioSdk/Models/Enums/RealtimeTranscriptionEnumTrack.cs` |
| `StatusCallbackMethod17` | `src/TwilioSdk/Models/Enums/StatusCallbackMethod17.cs` |
| `ApiV2010AccountCallRealtimeTranscription` | `src/TwilioSdk/Models/ApiV2010AccountCallRealtimeTranscription.cs` |

### UpdateRealtimeTranscription

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateRealtimeTranscription(UpdateRealtimeTranscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`, `Sid`, `Status`
- **Returns**: `ApiV2010AccountCallRealtimeTranscription`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateRealtimeTranscriptionRequest` | `src/TwilioSdk/Requests/Api20100401CallTranscription/UpdateRealtimeTranscriptionRequest.cs` |
| `RealtimeTranscriptionEnumUpdateStatus` | `src/TwilioSdk/Models/Enums/RealtimeTranscriptionEnumUpdateStatus.cs` |
| `ApiV2010AccountCallRealtimeTranscription` | `src/TwilioSdk/Models/ApiV2010AccountCallRealtimeTranscription.cs` |

