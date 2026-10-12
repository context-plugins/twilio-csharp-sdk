<!-- Generated file — do not edit; regenerated with the SDK. -->

# VideoV1RecordingRules — operations

Accessor: `client.VideoV1RecordingRules` · Source: `src/TwilioSdk/Api/VideoV1RecordingRules.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchRoomRecordingRule

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRoomRecordingRule(FetchRoomRecordingRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`
- **Returns**: `VideoV1RoomRoomRecordingRule`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchRoomRecordingRuleRequest` | `src/TwilioSdk/Requests/VideoV1RecordingRules/FetchRoomRecordingRuleRequest.cs` |
| `VideoV1RoomRoomRecordingRule` | `src/TwilioSdk/Models/VideoV1RoomRoomRecordingRule.cs` |

### UpdateRoomRecordingRule

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateRoomRecordingRule(UpdateRoomRecordingRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`
- **Returns**: `VideoV1RoomRoomRecordingRule`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateRoomRecordingRuleRequest` | `src/TwilioSdk/Requests/VideoV1RecordingRules/UpdateRoomRecordingRuleRequest.cs` |
| `VideoV1RoomRoomRecordingRule` | `src/TwilioSdk/Models/VideoV1RoomRoomRecordingRule.cs` |

