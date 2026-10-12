<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightsV1Room — operations

Accessor: `client.InsightsV1Room` · Source: `src/TwilioSdk/Api/InsightsV1Room.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchVideoRoomSummary

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchVideoRoomSummary(FetchVideoRoomSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`
- **Returns**: `InsightsV1VideoRoomSummary`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchVideoRoomSummaryRequest` | `src/TwilioSdk/Requests/InsightsV1Room/FetchVideoRoomSummaryRequest.cs` |
| `InsightsV1VideoRoomSummary` | `src/TwilioSdk/Models/InsightsV1VideoRoomSummary.cs` |

### ListVideoRoomSummary

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListVideoRoomSummary(ListVideoRoomSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `RoomType` ← `RoomType`, `Codec` ← `Codec`, `RoomName` ← `RoomName`, `CreatedAfter` ← `CreatedAfter`, `CreatedBefore` ← `CreatedBefore`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListVideoRoomSummaryResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListVideoRoomSummaryRequest` | `src/TwilioSdk/Requests/InsightsV1Room/ListVideoRoomSummaryRequest.cs` |
| `VideoRoomSummaryEnumRoomType` | `src/TwilioSdk/Models/Enums/VideoRoomSummaryEnumRoomType.cs` |
| `VideoRoomSummaryEnumCodec` | `src/TwilioSdk/Models/Enums/VideoRoomSummaryEnumCodec.cs` |
| `ListVideoRoomSummaryResponse` | `src/TwilioSdk/Models/ListVideoRoomSummaryResponse.cs` |

