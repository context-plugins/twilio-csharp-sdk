using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VideoV1CompositionHookApi;

/// <summary>
/// The inputs of the UpdateCompositionHook operation.
/// </summary>
public sealed record UpdateCompositionHookRequest
{
    /// <summary>
    /// The SID of the CompositionHook resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^HK[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the resource. It can be up to  100 characters long and it must be unique within the account.
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// Whether the composition hook is active. When <c>true</c>, the composition hook will be triggered for every completed Group Room in the account. When <c>false</c>, the composition hook never triggers.
    /// </summary>
    public bool? Enabled { get; init; }

    /// <summary>
    /// A JSON object that describes the video layout of the composition hook in terms of regions. See <see href="https://www.twilio.com/docs/video/api/compositions-resource#specifying-video-layouts">Specifying Video Layouts</see> for more info.
    /// </summary>
    public object? VideoLayout { get; init; }

    /// <summary>
    /// An array of track names from the same group room to merge into the compositions created by the composition hook. Can include zero or more track names. A composition triggered by the composition hook includes all audio sources specified in <c>audio_sources</c> except those specified in <c>audio_sources_excluded</c>. The track names in this parameter can include an asterisk as a wild card character, which matches zero or more characters in a track name. For example, <c>student*</c> includes tracks named <c>student</c> as well as <c>studentTeam</c>.
    /// </summary>
    public IReadOnlyList<string>? AudioSources { get; init; }

    /// <summary>
    /// An array of track names to exclude. A composition triggered by the composition hook includes all audio sources specified in <c>audio_sources</c> except for those specified in <c>audio_sources_excluded</c>. The track names in this parameter can include an asterisk as a wild card character, which matches zero or more characters in a track name. For example, <c>student*</c> excludes <c>student</c> as well as <c>studentTeam</c>. This parameter can also be empty.
    /// </summary>
    public IReadOnlyList<string>? AudioSourcesExcluded { get; init; }

    /// <summary>
    /// Whether to clip the intervals where there is no active media in the compositions triggered by the composition hook. The default is <c>true</c>. Compositions with <c>trim</c> enabled are shorter when the Room is created and no Participant joins for a while as well as if all the Participants leave the room and join later, because those gaps will be removed. See <see href="https://www.twilio.com/docs/video/api/compositions-resource#specifying-video-layouts">Specifying Video Layouts</see> for more info.
    /// </summary>
    public bool? Trim { get; init; }

    /// <summary>
    /// The container format of the media files used by the compositions created by the composition hook. If <c>mp4</c> or <c>webm</c>, <c>audio_sources</c> must have one or more tracks and/or a <c>video_layout</c> element must contain a valid <c>video_sources</c> list, otherwise an error occurs.
    /// </summary>
    public CompositionHookEnumFormat? Format { get; init; }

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
    /// The URL we should call using the <c>status_callback_method</c> to send status information to your application on every composition event. If not provided, status callback events will not be dispatched.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>status_callback</c>. Can be: <c>POST</c> or <c>GET</c> and the default is <c>POST</c>.
    /// </summary>
    public AmdStatusCallbackMethod? StatusCallbackMethod { get; init; }
}
