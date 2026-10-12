<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1InteractionChannelParticipant — operations

Accessor: `client.FlexV1InteractionChannelParticipant` · Source: `src/TwilioSdk/Api/FlexV1InteractionChannelParticipant.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInteractionChannelParticipant

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateInteractionChannelParticipant(CreateInteractionChannelParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InteractionSid`, `ChannelSid`, `Type`, `MediaProperties`
- **Returns**: `FlexV1InteractionInteractionChannelInteractionChannelParticipant`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateInteractionChannelParticipantRequest` | `src/TwilioSdk/Requests/FlexV1InteractionChannelParticipant/CreateInteractionChannelParticipantRequest.cs` |
| `InteractionChannelParticipantEnumType` | `src/TwilioSdk/Models/Enums/InteractionChannelParticipantEnumType.cs` |
| `FlexV1InteractionInteractionChannelInteractionChannelParticipant` | `src/TwilioSdk/Models/FlexV1InteractionInteractionChannelInteractionChannelParticipant.cs` |

### ListInteractionChannelParticipant

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListInteractionChannelParticipant(ListInteractionChannelParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InteractionSid`, `ChannelSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListInteractionChannelParticipantResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListInteractionChannelParticipantRequest` | `src/TwilioSdk/Requests/FlexV1InteractionChannelParticipant/ListInteractionChannelParticipantRequest.cs` |
| `ListInteractionChannelParticipantResponse` | `src/TwilioSdk/Models/ListInteractionChannelParticipantResponse.cs` |

### UpdateInteractionChannelParticipant

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateInteractionChannelParticipant(UpdateInteractionChannelParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InteractionSid`, `ChannelSid`, `Sid`, `Status`
- **Returns**: `FlexV1InteractionInteractionChannelInteractionChannelParticipant`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateInteractionChannelParticipantRequest` | `src/TwilioSdk/Requests/FlexV1InteractionChannelParticipant/UpdateInteractionChannelParticipantRequest.cs` |
| `InteractionChannelParticipantEnumStatus` | `src/TwilioSdk/Models/Enums/InteractionChannelParticipantEnumStatus.cs` |
| `FlexV1InteractionInteractionChannelInteractionChannelParticipant` | `src/TwilioSdk/Models/FlexV1InteractionInteractionChannelInteractionChannelParticipant.cs` |

