<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Application — operations

Accessor: `client.Api20100401Application` · Source: `src/TwilioSdk/Api/Api20100401Application.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateApplication

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateApplication(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Returns**: `ApiV2010AccountApplication`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateApplicationRequest` | `src/TwilioSdk/Requests/Api20100401Application/CreateApplicationRequest.cs` |
| `VoiceMethod7` | `src/TwilioSdk/Models/Enums/VoiceMethod7.cs` |
| `VoiceFallbackMethod7` | `src/TwilioSdk/Models/Enums/VoiceFallbackMethod7.cs` |
| `StatusCallbackMethod6` | `src/TwilioSdk/Models/Enums/StatusCallbackMethod6.cs` |
| `SmsMethod7` | `src/TwilioSdk/Models/Enums/SmsMethod7.cs` |
| `SmsFallbackMethod7` | `src/TwilioSdk/Models/Enums/SmsFallbackMethod7.cs` |
| `ApiV2010AccountApplication` | `src/TwilioSdk/Models/ApiV2010AccountApplication.cs` |

### DeleteApplication

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteApplication(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteApplicationRequest` | `src/TwilioSdk/Requests/Api20100401Application/DeleteApplicationRequest.cs` |

### FetchApplication

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchApplication(FetchApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountApplication`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchApplicationRequest` | `src/TwilioSdk/Requests/Api20100401Application/FetchApplicationRequest.cs` |
| `ApiV2010AccountApplication` | `src/TwilioSdk/Models/ApiV2010AccountApplication.cs` |

### ListApplication

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListApplication(ListApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `FriendlyName` ← `FriendlyName`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListApplicationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListApplicationRequest` | `src/TwilioSdk/Requests/Api20100401Application/ListApplicationRequest.cs` |
| `ListApplicationResponse` | `src/TwilioSdk/Models/ListApplicationResponse.cs` |

### UpdateApplication

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateApplication(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountApplication`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateApplicationRequest` | `src/TwilioSdk/Requests/Api20100401Application/UpdateApplicationRequest.cs` |
| `VoiceMethod7` | `src/TwilioSdk/Models/Enums/VoiceMethod7.cs` |
| `VoiceFallbackMethod7` | `src/TwilioSdk/Models/Enums/VoiceFallbackMethod7.cs` |
| `StatusCallbackMethod6` | `src/TwilioSdk/Models/Enums/StatusCallbackMethod6.cs` |
| `SmsMethod7` | `src/TwilioSdk/Models/Enums/SmsMethod7.cs` |
| `SmsFallbackMethod7` | `src/TwilioSdk/Models/Enums/SmsFallbackMethod7.cs` |
| `ApiV2010AccountApplication` | `src/TwilioSdk/Models/ApiV2010AccountApplication.cs` |

