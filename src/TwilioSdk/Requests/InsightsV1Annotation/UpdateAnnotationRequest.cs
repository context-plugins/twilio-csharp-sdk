using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.InsightsV1Annotation;

/// <summary>
/// The inputs of the UpdateAnnotation operation.
/// </summary>
public sealed record UpdateAnnotationRequest
{
    /// <summary>
    /// The unique string that Twilio created to identify this Call resource. It always starts with a CA.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }

    public AnnotationEnumAnsweredBy? AnsweredBy { get; init; }

    public AnnotationEnumConnectivityIssue? ConnectivityIssue { get; init; }

    /// <summary>
    /// Specify if the call had any subjective quality issues. Possible values, one or more of <c>no_quality_issue</c>, <c>low_volume</c>, <c>choppy_robotic</c>, <c>echo</c>, <c>dtmf</c>, <c>latency</c>, <c>owa</c>, <c>static_noise</c>. Use comma separated values to indicate multiple quality issues for the same call.
    /// </summary>
    public string? QualityIssues { get; init; }

    /// <summary>
    /// A boolean flag to indicate if the call was a spam call. Use this to provide feedback on whether calls placed from your account were marked as spam, or if inbound calls received by your account were unwanted spam. Use <c>true</c> if the call was a spam call.
    /// </summary>
    public bool? Spam { get; init; }

    /// <summary>
    /// Specify the call score. This is of type integer. Use a range of 1-5 to indicate the call experience score, with the following mapping as a reference for rating the call [5: Excellent, 4: Good, 3 : Fair, 2 : Poor, 1: Bad].
    /// </summary>
    public int? CallScore { get; init; }

    /// <summary>
    /// Specify any comments pertaining to the call. <c>comment</c> has a maximum character limit of 100. Twilio does not treat this field as PII, so no PII should be included in the <c>comment</c>.
    /// </summary>
    public string? Comment { get; init; }

    /// <summary>
    /// Associate this call with an incident or support ticket. The <c>incident</c> parameter is of type string with a maximum character limit of 100. Twilio does not treat this field as PII, so no PII should be included in <c>incident</c>.
    /// </summary>
    public string? Incident { get; init; }
}
