using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VideoV1CompositionApi;

/// <summary>
/// The inputs of the CreateComposition operation.
/// </summary>
public sealed record CreateCompositionRequest
{
    /// <summary>
    /// The SID of the Group Room with the media tracks to be used as composition sources.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RM[0-9a-fA-F]{32}$")]
    public required string RoomSid { get; init; }

    /// <summary>
    /// An object that describes the video layout of the composition in terms of regions. See <see href="https://www.twilio.com/docs/video/api/compositions-resource#specifying-video-layouts">Specifying Video Layouts</see> for more info. Please, be aware that either video_layout or audio_sources have to be provided to get a valid creation request
    /// </summary>
    public object? VideoLayout { get; init; }

    /// <summary>
    /// An array of track names from the same group room to merge into the new composition. Can include zero or more track names. The new composition includes all audio sources specified in <c>audio_sources</c> except for those specified in <c>audio_sources_excluded</c>. The track names in this parameter can include an asterisk as a wild card character, which will match zero or more characters in a track name. For example, <c>student*</c> includes <c>student</c> as well as <c>studentTeam</c>. Please, be aware that either video_layout or audio_sources have to be provided to get a valid creation request
    /// </summary>
    public IReadOnlyList<string>? AudioSources { get; init; }

    /// <summary>
    /// An array of track names to exclude. The new composition includes all audio sources specified in <c>audio_sources</c> except for those specified in <c>audio_sources_excluded</c>. The track names in this parameter can include an asterisk as a wild card character, which will match zero or more characters in a track name. For example, <c>student*</c> excludes <c>student</c> as well as <c>studentTeam</c>. This parameter can also be empty.
    /// </summary>
    public IReadOnlyList<string>? AudioSourcesExcluded { get; init; }

    /// <summary>
    /// A string that describes the columns (width) and rows (height) of the generated composed video in pixels. Defaults to <c>640x480</c>.
    /// The string's format is <c>{width}x{height}</c> where:
    /// <list type="bullet">
    ///   <item><description>16 &lt;= <c>{width}</c> &lt;= 1280</description></item>
    ///   <item><description>16 &lt;= <c>{height}</c> &lt;= 1280</description></item>
    ///   <item><description><c>{width}</c> * <c>{height}</c> &lt;= 921,600</description></item>
    /// </list>
    /// <para>
    /// Typical values are:
    /// </para>
    /// <list type="bullet">
    ///   <item><description>HD = <c>1280x720</c></description></item>
    ///   <item><description>PAL = <c>1024x576</c></description></item>
    ///   <item><description>VGA = <c>640x480</c></description></item>
    ///   <item><description>CIF = <c>320x240</c></description></item>
    /// </list>
    /// <para>
    /// Note that the <c>resolution</c> imposes an aspect ratio to the resulting composition. When the original video tracks are constrained by the aspect ratio, they are scaled to fit. See <see href="https://www.twilio.com/docs/video/api/compositions-resource#specifying-video-layouts">Specifying Video Layouts</see> for more info.
    /// </para>
    /// </summary>
    public string? Resolution { get; init; }

    /// <summary>
    /// The container format of the composition's media files as specified in the POST request that created the Composition resource. See <see href="https://www.twilio.com/docs/video/api/compositions-resource#http-post-parameters">POST Parameters</see> for more information.
    /// </summary>
    public CompositionEnumFormat? Format { get; init; }

    /// <summary>
    /// The URL we should call using the <c>status_callback_method</c> to send status information to your application on every composition event. If not provided, status callback events will not be dispatched.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>status_callback</c>. Can be: <c>POST</c> or <c>GET</c> and the default is <c>POST</c>.
    /// </summary>
    public AmdStatusCallbackMethod? StatusCallbackMethod { get; init; }

    /// <summary>
    /// Whether to clip the intervals where there is no active media in the composition. The default is <c>true</c>. Compositions with <c>trim</c> enabled are shorter when the Room is created and no Participant joins for a while as well as if all the Participants leave the room and join later, because those gaps will be removed. See <see href="https://www.twilio.com/docs/video/api/compositions-resource#specifying-video-layouts">Specifying Video Layouts</see> for more info.
    /// </summary>
    public bool? Trim { get; init; }
}
