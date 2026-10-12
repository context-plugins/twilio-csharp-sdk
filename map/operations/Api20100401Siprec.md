<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Siprec — operations

Accessor: `client.Api20100401Siprec` · Source: `src/TwilioSdk/Api/Api20100401Siprec.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSiprec

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSiprec(CreateSiprecRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`
- **Returns**: `ApiV2010AccountCallSiprec`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSiprecRequest` | `src/TwilioSdk/Requests/Api20100401Siprec/CreateSiprecRequest.cs` |
| `SiprecEnumTrack` | `src/TwilioSdk/Models/Enums/SiprecEnumTrack.cs` |
| `StatusCallbackMethod17` | `src/TwilioSdk/Models/Enums/StatusCallbackMethod17.cs` |
| `ApiV2010AccountCallSiprec` | `src/TwilioSdk/Models/ApiV2010AccountCallSiprec.cs` |

### UpdateSiprec

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateSiprec(UpdateSiprecRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`, `Sid`, `Status`
- **Returns**: `ApiV2010AccountCallSiprec`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSiprecRequest` | `src/TwilioSdk/Requests/Api20100401Siprec/UpdateSiprecRequest.cs` |
| `SiprecEnumUpdateStatus` | `src/TwilioSdk/Models/Enums/SiprecEnumUpdateStatus.cs` |
| `ApiV2010AccountCallSiprec` | `src/TwilioSdk/Models/ApiV2010AccountCallSiprec.cs` |

