using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Stream;

/// <summary>
/// The inputs of the CreateStream operation.
/// </summary>
public sealed record CreateStreamRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created this Stream resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/voice/api/call-resource">Call</see> the Stream resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }

    /// <summary>
    /// Relative or absolute URL where WebSocket connection will be established.
    /// </summary>
    [Format(FormatKind.Uri)]
    public required string Url { get; init; }

    /// <summary>
    /// The user-specified name of this Stream, if one was given when the Stream was created. This can be used to stop the Stream.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The tracks to be included in the Stream. Possible values are <c>inbound_track</c>, <c>outbound_track</c>, <c>both_tracks</c>. Default value is <c>inbound_track</c>.
    /// </summary>
    public StreamEnumTrack? Track { get; init; }

    /// <summary>
    /// Absolute URL to which Twilio sends status callback HTTP requests.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallback { get; init; }

    /// <summary>
    /// The HTTP method Twilio uses when sending <c>status_callback</c> requests. Possible values are <c>GET</c> and <c>POST</c>. Default is <c>POST</c>.
    /// </summary>
    public StatusCallbackMethod19? StatusCallbackMethod { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter1Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter1Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter2Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter2Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter3Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter3Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter4Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter4Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter5Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter5Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter6Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter6Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter7Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter7Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter8Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter8Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter9Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter9Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter10Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter10Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter11Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter11Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter12Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter12Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter13Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter13Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter14Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter14Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter15Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter15Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter16Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter16Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter17Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter17Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter18Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter18Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter19Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter19Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter20Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter20Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter21Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter21Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter22Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter22Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter23Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter23Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter24Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter24Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter25Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter25Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter26Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter26Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter27Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter27Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter28Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter28Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter29Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter29Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter30Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter30Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter31Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter31Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter32Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter32Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter33Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter33Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter34Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter34Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter35Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter35Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter36Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter36Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter37Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter37Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter38Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter38Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter39Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter39Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter40Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter40Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter41Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter41Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter42Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter42Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter43Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter43Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter44Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter44Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter45Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter45Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter46Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter46Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter47Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter47Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter48Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter48Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter49Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter49Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter50Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter50Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter51Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter51Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter52Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter52Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter53Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter53Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter54Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter54Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter55Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter55Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter56Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter56Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter57Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter57Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter58Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter58Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter59Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter59Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter60Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter60Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter61Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter61Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter62Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter62Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter63Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter63Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter64Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter64Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter65Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter65Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter66Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter66Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter67Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter67Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter68Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter68Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter69Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter69Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter70Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter70Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter71Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter71Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter72Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter72Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter73Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter73Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter74Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter74Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter75Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter75Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter76Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter76Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter77Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter77Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter78Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter78Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter79Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter79Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter80Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter80Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter81Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter81Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter82Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter82Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter83Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter83Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter84Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter84Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter85Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter85Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter86Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter86Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter87Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter87Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter88Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter88Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter89Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter89Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter90Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter90Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter91Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter91Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter92Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter92Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter93Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter93Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter94Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter94Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter95Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter95Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter96Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter96Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter97Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter97Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter98Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter98Value { get; init; }

    /// <summary>
    /// Parameter name
    /// </summary>
    public string? Parameter99Name { get; init; }

    /// <summary>
    /// Parameter value
    /// </summary>
    public string? Parameter99Value { get; init; }
}
