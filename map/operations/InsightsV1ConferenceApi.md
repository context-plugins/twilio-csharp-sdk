<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightsV1ConferenceApi — operations

Accessor: `client.InsightsV1ConferenceApi` · Source: `src/TwilioSdk/Api/InsightsV1ConferenceApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchConference2

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConference2(FetchConference2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConferenceSid`
- **Returns**: `InsightsV1Conference`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchConference2Request` | `src/TwilioSdk/Requests/InsightsV1ConferenceApi/FetchConference2Request.cs` |
| `InsightsV1Conference` | `src/TwilioSdk/Models/InsightsV1Conference.cs` |

### ListConference2

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListConference2(ListConference2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `ConferenceSid` ← `ConferenceSid`, `FriendlyName` ← `FriendlyName`, `Status` ← `Status`, `CreatedAfter` ← `CreatedAfter`, `CreatedBefore` ← `CreatedBefore`, `MixerRegion` ← `MixerRegion`, `Tags` ← `Tags`, `Subaccount` ← `Subaccount`, `DetectedIssues` ← `DetectedIssues`, `EndReason` ← `EndReason`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListConferenceResponse1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListConference2Request` | `src/TwilioSdk/Requests/InsightsV1ConferenceApi/ListConference2Request.cs` |
| `ListConferenceResponse1` | `src/TwilioSdk/Models/ListConferenceResponse1.cs` |

