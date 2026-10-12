<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Message — operations

Accessor: `client.Api20100401Message` · Source: `src/TwilioSdk/Api/Api20100401Message.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMessage

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateMessage(CreateMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `To`
- **Returns**: `ApiV2010AccountMessage`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateMessageRequest` | `src/TwilioSdk/Requests/Api20100401Message/CreateMessageRequest.cs` |
| `MessageEnumContentRetention` | `src/TwilioSdk/Models/Enums/MessageEnumContentRetention.cs` |
| `MessageEnumAddressRetention` | `src/TwilioSdk/Models/Enums/MessageEnumAddressRetention.cs` |
| `MessageEnumTrafficType` | `src/TwilioSdk/Models/Enums/MessageEnumTrafficType.cs` |
| `MessageEnumScheduleType` | `src/TwilioSdk/Models/Enums/MessageEnumScheduleType.cs` |
| `MessageEnumRiskCheck` | `src/TwilioSdk/Models/Enums/MessageEnumRiskCheck.cs` |
| `ApiV2010AccountMessage` | `src/TwilioSdk/Models/ApiV2010AccountMessage.cs` |

### DeleteMessage

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteMessage(DeleteMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteMessageRequest` | `src/TwilioSdk/Requests/Api20100401Message/DeleteMessageRequest.cs` |

### FetchMessage

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchMessage(FetchMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountMessage`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchMessageRequest` | `src/TwilioSdk/Requests/Api20100401Message/FetchMessageRequest.cs` |
| `ApiV2010AccountMessage` | `src/TwilioSdk/Models/ApiV2010AccountMessage.cs` |

### ListMessage

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListMessage(ListMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `To` ← `To`, `From` ← `From`, `DateSent` ← `DateSent`, `DateSent<` ← `DateSentQuery`, `DateSent>` ← `DateSentQueryQuery`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListMessageResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListMessageRequest` | `src/TwilioSdk/Requests/Api20100401Message/ListMessageRequest.cs` |
| `ListMessageResponse` | `src/TwilioSdk/Models/ListMessageResponse.cs` |

### UpdateMessage

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateMessage(UpdateMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountMessage`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateMessageRequest` | `src/TwilioSdk/Requests/Api20100401Message/UpdateMessageRequest.cs` |
| `MessageEnumUpdateStatus` | `src/TwilioSdk/Models/Enums/MessageEnumUpdateStatus.cs` |
| `ApiV2010AccountMessage` | `src/TwilioSdk/Models/ApiV2010AccountMessage.cs` |

