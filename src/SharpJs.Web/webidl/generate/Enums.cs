namespace SharpJs.Web;

/// <summary>
/// WebIDL enum AacBitstreamFormat。定义于 AAC WebCodecs Registration。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/aac_codec_registration.html#enumdef-aacbitstreamformat">AAC WebCodecs Registration: 6.2 AacBitstreamFormat</see>
/// </remarks>
[String]
[ESName("AacBitstreamFormat")]
public enum AacBitstreamFormat
{
    /// <summary>
    /// JavaScript 字符串取值 “aac”；属于 AacBitstreamFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/aac_codec_registration.html#dom-aacbitstreamformat-aac">AAC WebCodecs Registration: 6.2 AacBitstreamFormat</see>
    /// </remarks>
    [ESName("aac")]
    Aac = 0,

    /// <summary>
    /// JavaScript 字符串取值 “adts”；属于 AacBitstreamFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/aac_codec_registration.html#dom-aacbitstreamformat-adts">AAC WebCodecs Registration: 6.2 AacBitstreamFormat</see>
    /// </remarks>
    [ESName("adts")]
    Adts = 1
}

/// <summary>
/// WebIDL enum AccelerometerLocalCoordinateSystem。定义于 Accelerometer。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/accelerometer/#enumdef-accelerometerlocalcoordinatesystem">Accelerometer: 7.1 The Accelerometer Interface</see>
/// </remarks>
[String]
[ESName("AccelerometerLocalCoordinateSystem")]
public enum AccelerometerLocalCoordinateSystem
{
    /// <summary>
    /// JavaScript 字符串取值 “device”；属于 AccelerometerLocalCoordinateSystem 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/accelerometer/#dom-accelerometerlocalcoordinatesystem-device">Accelerometer: 7.1 The Accelerometer Interface</see>
    /// </remarks>
    [ESName("device")]
    Device = 0,

    /// <summary>
    /// JavaScript 字符串取值 “screen”；属于 AccelerometerLocalCoordinateSystem 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/accelerometer/#dom-accelerometerlocalcoordinatesystem-screen">Accelerometer: 7.1 The Accelerometer Interface</see>
    /// </remarks>
    [ESName("screen")]
    Screen = 1
}

/// <summary>
/// WebIDL enum ActivationBlockersMixinBlockerReason。定义于 The HTML Geolocation Element。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/PEPC/geolocation-element.html#enumdef-activationblockersmixinblockerreason">The HTML Geolocation Element: 3.1.2 Action Blockers, Blocker Reasons, and Blocker Lifetimes</see>
/// </remarks>
[String]
[ESName("ActivationBlockersMixinBlockerReason")]
public enum ActivationBlockersMixinBlockerReason
{
    /// <summary>
    /// JavaScript 字符串取值 “”；属于 ActivationBlockersMixinBlockerReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/PEPC/geolocation-element.html">The HTML Geolocation Element: ActivationBlockersMixinBlockerReason.</see>
    /// </remarks>
    [ESName("")]
    Empty = 0,

    /// <summary>
    /// JavaScript 字符串取值 “illegal_subframe”；属于 ActivationBlockersMixinBlockerReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/PEPC/geolocation-element.html#dom-activationblockersmixinblockerreason-illegal_subframe">The HTML Geolocation Element: 3.1.2 Action Blockers, Blocker Reasons, and Blocker Lifetimes</see>
    /// </remarks>
    [ESName("illegal_subframe")]
    IllegalSubframe = 1,

    /// <summary>
    /// JavaScript 字符串取值 “unsuccessful_registration”；属于 ActivationBlockersMixinBlockerReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/PEPC/geolocation-element.html#dom-activationblockersmixinblockerreason-unsuccessful_registration">The HTML Geolocation Element: 3.1.2 Action Blockers, Blocker Reasons, and Blocker Lifetimes</see>
    /// </remarks>
    [ESName("unsuccessful_registration")]
    UnsuccessfulRegistration = 2,

    /// <summary>
    /// JavaScript 字符串取值 “recently_attached”；属于 ActivationBlockersMixinBlockerReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/PEPC/geolocation-element.html#dom-activationblockersmixinblockerreason-recently_attached">The HTML Geolocation Element: 3.1.2 Action Blockers, Blocker Reasons, and Blocker Lifetimes</see>
    /// </remarks>
    [ESName("recently_attached")]
    RecentlyAttached = 3,

    /// <summary>
    /// JavaScript 字符串取值 “intersection_changed”；属于 ActivationBlockersMixinBlockerReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/PEPC/geolocation-element.html#dom-activationblockersmixinblockerreason-intersection_changed">The HTML Geolocation Element: 3.1.2 Action Blockers, Blocker Reasons, and Blocker Lifetimes</see>
    /// </remarks>
    [ESName("intersection_changed")]
    IntersectionChanged = 4,

    /// <summary>
    /// JavaScript 字符串取值 “intersection_out_of_viewport_or_clipped”；属于 ActivationBlockersMixinBlockerReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/PEPC/geolocation-element.html#dom-activationblockersmixinblockerreason-intersection_out_of_viewport_or_clipped">The HTML Geolocation Element: 3.1.2 Action Blockers, Blocker Reasons, and Blocker Lifetimes</see>
    /// </remarks>
    [ESName("intersection_out_of_viewport_or_clipped")]
    IntersectionOutOfViewportOrClipped = 5,

    /// <summary>
    /// JavaScript 字符串取值 “intersection_occluded_or_distorted”；属于 ActivationBlockersMixinBlockerReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/PEPC/geolocation-element.html#dom-activationblockersmixinblockerreason-intersection_occluded_or_distorted">The HTML Geolocation Element: 3.1.2 Action Blockers, Blocker Reasons, and Blocker Lifetimes</see>
    /// </remarks>
    [ESName("intersection_occluded_or_distorted")]
    IntersectionOccludedOrDistorted = 6,

    /// <summary>
    /// JavaScript 字符串取值 “style_invalid”；属于 ActivationBlockersMixinBlockerReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/PEPC/geolocation-element.html#dom-activationblockersmixinblockerreason-style_invalid">The HTML Geolocation Element: 3.1.2 Action Blockers, Blocker Reasons, and Blocker Lifetimes</see>
    /// </remarks>
    [ESName("style_invalid")]
    StyleInvalid = 7,

    /// <summary>
    /// JavaScript 字符串取值 “type_invalid”；属于 ActivationBlockersMixinBlockerReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/PEPC/geolocation-element.html#dom-activationblockersmixinblockerreason-type_invalid">The HTML Geolocation Element: 3.1.2 Action Blockers, Blocker Reasons, and Blocker Lifetimes</see>
    /// </remarks>
    [ESName("type_invalid")]
    TypeInvalid = 8
}

/// <summary>
/// WebIDL enum AlignSetting。定义于 WebVTT: The Web Video Text Tracks Format。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webvtt/#enumdef-alignsetting">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
/// </remarks>
[String]
[ESName("AlignSetting")]
public enum AlignSetting
{
    /// <summary>
    /// JavaScript 字符串取值 “start”；属于 AlignSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/#dom-alignsetting-start">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
    /// </remarks>
    [ESName("start")]
    Start = 0,

    /// <summary>
    /// JavaScript 字符串取值 “center”；属于 AlignSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/#dom-alignsetting-center">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
    /// </remarks>
    [ESName("center")]
    Center = 1,

    /// <summary>
    /// JavaScript 字符串取值 “end”；属于 AlignSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/#dom-alignsetting-end">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
    /// </remarks>
    [ESName("end")]
    End = 2,

    /// <summary>
    /// JavaScript 字符串取值 “left”；属于 AlignSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/#dom-alignsetting-left">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
    /// </remarks>
    [ESName("left")]
    Left = 3,

    /// <summary>
    /// JavaScript 字符串取值 “right”；属于 AlignSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/#dom-alignsetting-right">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
    /// </remarks>
    [ESName("right")]
    Right = 4
}

/// <summary>
/// WebIDL enum AlphaOption。定义于 WebCodecs。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/#enumdef-alphaoption">WebCodecs: 7.10 Alpha Option</see>
/// </remarks>
[String]
[ESName("AlphaOption")]
public enum AlphaOption
{
    /// <summary>
    /// JavaScript 字符串取值 “keep”；属于 AlphaOption 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-alphaoption-keep">WebCodecs: 7.10 Alpha Option</see>
    /// </remarks>
    [ESName("keep")]
    Keep = 0,

    /// <summary>
    /// JavaScript 字符串取值 “discard”；属于 AlphaOption 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-alphaoption-discard">WebCodecs: 7.10 Alpha Option</see>
    /// </remarks>
    [ESName("discard")]
    Discard = 1
}

/// <summary>
/// WebIDL enum AnimationPlayState。定义于 Web Animations Module Level 1。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/web-animations-1/#enumdef-animationplaystate">Web Animations Module Level 1: 6.4.1 The AnimationPlayState enumeration</see>
/// </remarks>
[String]
[ESName("AnimationPlayState")]
public enum AnimationPlayState
{
    /// <summary>
    /// JavaScript 字符串取值 “idle”；属于 AnimationPlayState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-animationplaystate-idle">Web Animations Module Level 1: 6.4.1 The AnimationPlayState enumeration</see>
    /// </remarks>
    [ESName("idle")]
    Idle = 0,

    /// <summary>
    /// JavaScript 字符串取值 “running”；属于 AnimationPlayState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-animationplaystate-running">Web Animations Module Level 1: 6.4.1 The AnimationPlayState enumeration</see>
    /// </remarks>
    [ESName("running")]
    Running = 1,

    /// <summary>
    /// JavaScript 字符串取值 “paused”；属于 AnimationPlayState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-animationplaystate-paused">Web Animations Module Level 1: 6.4.1 The AnimationPlayState enumeration</see>
    /// </remarks>
    [ESName("paused")]
    Paused = 2,

    /// <summary>
    /// JavaScript 字符串取值 “finished”；属于 AnimationPlayState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-animationplaystate-finished">Web Animations Module Level 1: 6.4.1 The AnimationPlayState enumeration</see>
    /// </remarks>
    [ESName("finished")]
    Finished = 3
}

/// <summary>
/// WebIDL enum AnimationReplaceState。定义于 Web Animations Module Level 1。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/web-animations-1/#enumdef-animationreplacestate">Web Animations Module Level 1: 6.4.2 The AnimationReplaceState enumeration</see>
/// </remarks>
[String]
[ESName("AnimationReplaceState")]
public enum AnimationReplaceState
{
    /// <summary>
    /// JavaScript 字符串取值 “active”；属于 AnimationReplaceState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-animationreplacestate-active">Web Animations Module Level 1: 6.4.2 The AnimationReplaceState enumeration</see>
    /// </remarks>
    [ESName("active")]
    Active = 0,

    /// <summary>
    /// JavaScript 字符串取值 “removed”；属于 AnimationReplaceState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-animationreplacestate-removed">Web Animations Module Level 1: 6.4.2 The AnimationReplaceState enumeration</see>
    /// </remarks>
    [ESName("removed")]
    Removed = 1,

    /// <summary>
    /// JavaScript 字符串取值 “persisted”；属于 AnimationReplaceState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-animationreplacestate-persisted">Web Animations Module Level 1: 6.4.2 The AnimationReplaceState enumeration</see>
    /// </remarks>
    [ESName("persisted")]
    Persisted = 2
}

/// <summary>
/// WebIDL enum AnimationTriggerBehavior。定义于 Animation Triggers。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/animation-triggers-1/">Animation Triggers: AnimationTriggerBehavior</see>
/// </remarks>
[String]
[ESName("AnimationTriggerBehavior")]
public enum AnimationTriggerBehavior
{
    /// <summary>
    /// JavaScript 字符串取值 “once”；属于 AnimationTriggerBehavior 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/animation-triggers-1/">Animation Triggers: AnimationTriggerBehavior.once</see>
    /// </remarks>
    [ESName("once")]
    Once = 0,

    /// <summary>
    /// JavaScript 字符串取值 “repeat”；属于 AnimationTriggerBehavior 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/animation-triggers-1/">Animation Triggers: AnimationTriggerBehavior.repeat</see>
    /// </remarks>
    [ESName("repeat")]
    Repeat = 1,

    /// <summary>
    /// JavaScript 字符串取值 “alternate”；属于 AnimationTriggerBehavior 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/animation-triggers-1/">Animation Triggers: AnimationTriggerBehavior.alternate</see>
    /// </remarks>
    [ESName("alternate")]
    Alternate = 2,

    /// <summary>
    /// JavaScript 字符串取值 “state”；属于 AnimationTriggerBehavior 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/animation-triggers-1/">Animation Triggers: AnimationTriggerBehavior.state</see>
    /// </remarks>
    [ESName("state")]
    State = 3
}

/// <summary>
/// WebIDL enum AppBannerPromptOutcome。定义于 Manifest Incubations。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/manifest-incubations/#dom-appbannerpromptoutcome">Manifest Incubations: 16.1.3 AppBannerPromptOutcome enum</see>
/// </remarks>
[String]
[ESName("AppBannerPromptOutcome")]
public enum AppBannerPromptOutcome
{
    /// <summary>
    /// JavaScript 字符串取值 “accepted”；属于 AppBannerPromptOutcome 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/manifest-incubations/#dom-appbannerpromptoutcome-accepted">Manifest Incubations: 16.1.3 AppBannerPromptOutcome enum</see>
    /// </remarks>
    [ESName("accepted")]
    Accepted = 0,

    /// <summary>
    /// JavaScript 字符串取值 “dismissed”；属于 AppBannerPromptOutcome 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/manifest-incubations/#dom-appbannerpromptoutcome-dismissed">Manifest Incubations: 16.1.3 AppBannerPromptOutcome enum</see>
    /// </remarks>
    [ESName("dismissed")]
    Dismissed = 1
}

/// <summary>
/// WebIDL enum AppendMode。定义于 Media Source Extensions™。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/media-source/#dom-appendmode">Media Source Extensions™: 5 SourceBuffer interface</see>
/// </remarks>
[String]
[ESName("AppendMode")]
public enum AppendMode
{
    /// <summary>
    /// JavaScript 字符串取值 “segments”；属于 AppendMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-source/#dom-appendmode-segments">Media Source Extensions™: 5 SourceBuffer interface</see>
    /// </remarks>
    [ESName("segments")]
    Segments = 0,

    /// <summary>
    /// JavaScript 字符串取值 “sequence”；属于 AppendMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-source/#dom-appendmode-sequence">Media Source Extensions™: 5 SourceBuffer interface</see>
    /// </remarks>
    [ESName("sequence")]
    Sequence = 1
}

/// <summary>
/// WebIDL enum AriaNotifyPriority。定义于 Accessible Rich Internet Applications (WAI-ARIA) 1.3。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/aria/#dom-arianotifypriority">Accessible Rich Internet Applications (WAI-ARIA) 1.3: 10.2 Interface Mixin ARIANotifyMixin</see>
/// </remarks>
[String]
[ESName("AriaNotifyPriority")]
public enum AriaNotifyPriority
{
    /// <summary>
    /// JavaScript 字符串取值 “normal”；属于 AriaNotifyPriority 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/aria/#dom-arianotifypriority-normal">Accessible Rich Internet Applications (WAI-ARIA) 1.3: 10.2 Interface Mixin ARIANotifyMixin</see>
    /// </remarks>
    [ESName("normal")]
    Normal = 0,

    /// <summary>
    /// JavaScript 字符串取值 “high”；属于 AriaNotifyPriority 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/aria/#dom-arianotifypriority-high">Accessible Rich Internet Applications (WAI-ARIA) 1.3: 10.2 Interface Mixin ARIANotifyMixin</see>
    /// </remarks>
    [ESName("high")]
    High = 1
}

/// <summary>
/// WebIDL enum AttestationConveyancePreference。定义于 Web Authentication: An API for accessing Public Key Credentials - Level 3。
/// </summary>
/// <remarks>
/// <see href="https://www.w3.org/TR/webauthn-3/#enumdef-attestationconveyancepreference">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.4.7 Attestation Conveyance Preference Enumeration (enum AttestationConveyancePreference)</see>
/// </remarks>
[String]
[ESName("AttestationConveyancePreference")]
public enum AttestationConveyancePreference
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 AttestationConveyancePreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-attestationconveyancepreference-none">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.4.7 Attestation Conveyance Preference Enumeration (enum AttestationConveyancePreference)</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “indirect”；属于 AttestationConveyancePreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-attestationconveyancepreference-indirect">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.4.7 Attestation Conveyance Preference Enumeration (enum AttestationConveyancePreference)</see>
    /// </remarks>
    [ESName("indirect")]
    Indirect = 1,

    /// <summary>
    /// JavaScript 字符串取值 “direct”；属于 AttestationConveyancePreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-attestationconveyancepreference-direct">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.4.7 Attestation Conveyance Preference Enumeration (enum AttestationConveyancePreference)</see>
    /// </remarks>
    [ESName("direct")]
    Direct = 2,

    /// <summary>
    /// JavaScript 字符串取值 “enterprise”；属于 AttestationConveyancePreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-attestationconveyancepreference-enterprise">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.4.7 Attestation Conveyance Preference Enumeration (enum AttestationConveyancePreference)</see>
    /// </remarks>
    [ESName("enterprise")]
    Enterprise = 3
}

/// <summary>
/// WebIDL enum AttributionAggregationProtocol。定义于 Attribution Level 1。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/attribution/#enumdef-attributionaggregationprotocol">Attribution Level 1: 3.3 Finding a Supported Aggregation Service</see>
/// </remarks>
[String]
[ESName("AttributionAggregationProtocol")]
public enum AttributionAggregationProtocol
{
    /// <summary>
    /// JavaScript 字符串取值 “dap-18-histogram”；属于 AttributionAggregationProtocol 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/attribution/#dom-attributionaggregationprotocol-dap-18-histogram">Attribution Level 1: 3.3 Finding a Supported Aggregation Service</see>
    /// </remarks>
    [ESName("dap-18-histogram")]
    Dap18Histogram = 0
}

/// <summary>
/// The AudioContext() constructor creates a new AudioContext object which represents an audio-processing graph, built from audio modules linked together, each represented by an AudioNode.
/// </summary>
/// <remarks>
/// <see href="https://developer.mozilla.org/en-US/docs/Web/API/AudioContext/AudioContext">MDN Web Docs: AudioContextLatencyCategory</see>
/// </remarks>
[String]
[ESName("AudioContextLatencyCategory")]
public enum AudioContextLatencyCategory
{
    /// <summary>
    /// JavaScript 字符串取值 “balanced”；属于 AudioContextLatencyCategory 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-audiocontextlatencycategory-balanced">Web Audio API 1.1: 1.2 The AudioContext Interface</see>
    /// </remarks>
    [ESName("balanced")]
    Balanced = 0,

    /// <summary>
    /// JavaScript 字符串取值 “interactive”；属于 AudioContextLatencyCategory 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-audiocontextlatencycategory-interactive">Web Audio API 1.1: 1.2 The AudioContext Interface</see>
    /// </remarks>
    [ESName("interactive")]
    Interactive = 1,

    /// <summary>
    /// JavaScript 字符串取值 “playback”；属于 AudioContextLatencyCategory 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-audiocontextlatencycategory-playback">Web Audio API 1.1: 1.2 The AudioContext Interface</see>
    /// </remarks>
    [ESName("playback")]
    Playback = 2
}

/// <summary>
/// WebIDL enum AudioContextRenderSizeCategory。定义于 Web Audio API 1.1。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-audio-api/#enumdef-audiocontextrendersizecategory">Web Audio API 1.1: 1.1 The BaseAudioContext Interface</see>
/// </remarks>
[String]
[ESName("AudioContextRenderSizeCategory")]
public enum AudioContextRenderSizeCategory
{
    /// <summary>
    /// JavaScript 字符串取值 “default”；属于 AudioContextRenderSizeCategory 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-audiocontextrendersizecategory-default">Web Audio API 1.1: 1.1 The BaseAudioContext Interface</see>
    /// </remarks>
    [ESName("default")]
    Default = 0,

    /// <summary>
    /// JavaScript 字符串取值 “hardware”；属于 AudioContextRenderSizeCategory 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-audiocontextrendersizecategory-hardware">Web Audio API 1.1: 1.1 The BaseAudioContext Interface</see>
    /// </remarks>
    [ESName("hardware")]
    Hardware = 1
}

/// <summary>
/// WebIDL enum AudioContextState。定义于 Web Audio API 1.1。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-audio-api/#enumdef-audiocontextstate">Web Audio API 1.1: 1.1 The BaseAudioContext Interface</see>
/// </remarks>
[String]
[ESName("AudioContextState")]
public enum AudioContextState
{
    /// <summary>
    /// JavaScript 字符串取值 “suspended”；属于 AudioContextState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-audiocontextstate-suspended">Web Audio API 1.1: 1.1 The BaseAudioContext Interface</see>
    /// </remarks>
    [ESName("suspended")]
    Suspended = 0,

    /// <summary>
    /// JavaScript 字符串取值 “running”；属于 AudioContextState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-audiocontextstate-running">Web Audio API 1.1: 1.1 The BaseAudioContext Interface</see>
    /// </remarks>
    [ESName("running")]
    Running = 1,

    /// <summary>
    /// JavaScript 字符串取值 “closed”；属于 AudioContextState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-audiocontextstate-closed">Web Audio API 1.1: 1.1 The BaseAudioContext Interface</see>
    /// </remarks>
    [ESName("closed")]
    Closed = 2,

    /// <summary>
    /// JavaScript 字符串取值 “interrupted”；属于 AudioContextState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-audiocontextstate-interrupted">Web Audio API 1.1: 1.1 The BaseAudioContext Interface</see>
    /// </remarks>
    [ESName("interrupted")]
    Interrupted = 3
}

/// <summary>
/// WebIDL enum AudioSampleFormat。定义于 WebCodecs。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/#enumdef-audiosampleformat">WebCodecs: 9.3 Audio Sample Format</see>
/// </remarks>
[String]
[ESName("AudioSampleFormat")]
public enum AudioSampleFormat
{
    /// <summary>
    /// JavaScript 字符串取值 “u8”；属于 AudioSampleFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-audiosampleformat-u8">WebCodecs: 9.3 Audio Sample Format</see>
    /// </remarks>
    [ESName("u8")]
    U8 = 0,

    /// <summary>
    /// JavaScript 字符串取值 “s16”；属于 AudioSampleFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-audiosampleformat-s16">WebCodecs: 9.3 Audio Sample Format</see>
    /// </remarks>
    [ESName("s16")]
    S16 = 1,

    /// <summary>
    /// JavaScript 字符串取值 “s32”；属于 AudioSampleFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-audiosampleformat-s32">WebCodecs: 9.3 Audio Sample Format</see>
    /// </remarks>
    [ESName("s32")]
    S32 = 2,

    /// <summary>
    /// JavaScript 字符串取值 “f32”；属于 AudioSampleFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-audiosampleformat-f32">WebCodecs: 9.3 Audio Sample Format</see>
    /// </remarks>
    [ESName("f32")]
    F32 = 3,

    /// <summary>
    /// JavaScript 字符串取值 “u8-planar”；属于 AudioSampleFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-audiosampleformat-u8-planar">WebCodecs: 9.3 Audio Sample Format</see>
    /// </remarks>
    [ESName("u8-planar")]
    U8Planar = 4,

    /// <summary>
    /// JavaScript 字符串取值 “s16-planar”；属于 AudioSampleFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-audiosampleformat-s16-planar">WebCodecs: 9.3 Audio Sample Format</see>
    /// </remarks>
    [ESName("s16-planar")]
    S16Planar = 5,

    /// <summary>
    /// JavaScript 字符串取值 “s32-planar”；属于 AudioSampleFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-audiosampleformat-s32-planar">WebCodecs: 9.3 Audio Sample Format</see>
    /// </remarks>
    [ESName("s32-planar")]
    S32Planar = 6,

    /// <summary>
    /// JavaScript 字符串取值 “f32-planar”；属于 AudioSampleFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-audiosampleformat-f32-planar">WebCodecs: 9.3 Audio Sample Format</see>
    /// </remarks>
    [ESName("f32-planar")]
    F32Planar = 7
}

/// <summary>
/// WebIDL enum AudioSelectionPreferenceEnum。定义于 Screen Capture。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-screen-share/#dom-audioselectionpreferenceenum">Screen Capture: 5.4.9 AudioSelectionPreferenceEnum</see>
/// </remarks>
[String]
[ESName("AudioSelectionPreferenceEnum")]
public enum AudioSelectionPreferenceEnum
{
    /// <summary>
    /// JavaScript 字符串取值 “preferred”；属于 AudioSelectionPreferenceEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-AudioSelectionPreferenceEnum.preferred">Screen Capture: 5.4.9 AudioSelectionPreferenceEnum</see>
    /// </remarks>
    [ESName("preferred")]
    Preferred = 0
}

/// <summary>
/// WebIDL enum AudioSessionState。定义于 Audio Session。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/audio-session/#enumdef-audiosessionstate">Audio Session: 3.2 Audio session states</see>
/// </remarks>
[String]
[ESName("AudioSessionState")]
public enum AudioSessionState
{
    /// <summary>
    /// JavaScript 字符串取值 “inactive”；属于 AudioSessionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/audio-session/#dom-audiosessionstate-inactive">Audio Session: 3.2 Audio session states</see>
    /// </remarks>
    [ESName("inactive")]
    Inactive = 0,

    /// <summary>
    /// JavaScript 字符串取值 “active”；属于 AudioSessionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/audio-session/#dom-audiosessionstate-active">Audio Session: 3.2 Audio session states</see>
    /// </remarks>
    [ESName("active")]
    Active = 1,

    /// <summary>
    /// JavaScript 字符串取值 “interrupted”；属于 AudioSessionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/audio-session/#dom-audiosessionstate-interrupted">Audio Session: 3.2 Audio session states</see>
    /// </remarks>
    [ESName("interrupted")]
    Interrupted = 2
}

/// <summary>
/// WebIDL enum AudioSessionType。定义于 Audio Session。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/audio-session/#enumdef-audiosessiontype">Audio Session: 3.1 Audio session types</see>
/// </remarks>
[String]
[ESName("AudioSessionType")]
public enum AudioSessionType
{
    /// <summary>
    /// JavaScript 字符串取值 “auto”；属于 AudioSessionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/audio-session/#dom-audiosessiontype-auto">Audio Session: 3.1 Audio session types</see>
    /// </remarks>
    [ESName("auto")]
    Auto = 0,

    /// <summary>
    /// JavaScript 字符串取值 “playback”；属于 AudioSessionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/audio-session/#dom-audiosessiontype-playback">Audio Session: 3.1 Audio session types</see>
    /// </remarks>
    [ESName("playback")]
    Playback = 1,

    /// <summary>
    /// JavaScript 字符串取值 “transient”；属于 AudioSessionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/audio-session/#dom-audiosessiontype-transient">Audio Session: 3.1 Audio session types</see>
    /// </remarks>
    [ESName("transient")]
    Transient = 2,

    /// <summary>
    /// JavaScript 字符串取值 “transient-solo”；属于 AudioSessionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/audio-session/#dom-audiosessiontype-transient-solo">Audio Session: 3.1 Audio session types</see>
    /// </remarks>
    [ESName("transient-solo")]
    TransientSolo = 3,

    /// <summary>
    /// JavaScript 字符串取值 “ambient”；属于 AudioSessionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/audio-session/#dom-audiosessiontype-ambient">Audio Session: 3.1 Audio session types</see>
    /// </remarks>
    [ESName("ambient")]
    Ambient = 4,

    /// <summary>
    /// JavaScript 字符串取值 “play-and-record”；属于 AudioSessionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/audio-session/#dom-audiosessiontype-play-and-record">Audio Session: 3.1 Audio session types</see>
    /// </remarks>
    [ESName("play-and-record")]
    PlayAndRecord = 5
}

/// <summary>
/// WebIDL enum AudioSinkType。定义于 Web Audio API 1.1。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-audio-api/#enumdef-audiosinktype">Web Audio API 1.1: 1.2 The AudioContext Interface</see>
/// </remarks>
[String]
[ESName("AudioSinkType")]
public enum AudioSinkType
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 AudioSinkType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-audiosinktype-none">Web Audio API 1.1: 1.2 The AudioContext Interface</see>
    /// </remarks>
    [ESName("none")]
    None = 0
}

/// <summary>
/// WebIDL enum AuthenticatorAttachment。定义于 Web Authentication: An API for accessing Public Key Credentials - Level 3。
/// </summary>
/// <remarks>
/// <see href="https://www.w3.org/TR/webauthn-3/#enumdef-authenticatorattachment">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.4.5 Authenticator Attachment Enumeration (enum AuthenticatorAttachment)</see>
/// </remarks>
[String]
[ESName("AuthenticatorAttachment")]
public enum AuthenticatorAttachment
{
    /// <summary>
    /// JavaScript 字符串取值 “platform”；属于 AuthenticatorAttachment 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-authenticatorattachment-platform">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.4.5 Authenticator Attachment Enumeration (enum AuthenticatorAttachment)</see>
    /// </remarks>
    [ESName("platform")]
    Platform = 0,

    /// <summary>
    /// JavaScript 字符串取值 “cross-platform”；属于 AuthenticatorAttachment 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-authenticatorattachment-cross-platform">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.4.5 Authenticator Attachment Enumeration (enum AuthenticatorAttachment)</see>
    /// </remarks>
    [ESName("cross-platform")]
    CrossPlatform = 1
}

/// <summary>
/// WebIDL enum AuthenticatorTransport。定义于 Web Authentication: An API for accessing Public Key Credentials - Level 3。
/// </summary>
/// <remarks>
/// <see href="https://www.w3.org/TR/webauthn-3/#enumdef-authenticatortransport">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.4 Authenticator Transport Enumeration (enum AuthenticatorTransport)</see>
/// </remarks>
[String]
[ESName("AuthenticatorTransport")]
public enum AuthenticatorTransport
{
    /// <summary>
    /// JavaScript 字符串取值 “usb”；属于 AuthenticatorTransport 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-authenticatortransport-usb">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.4 Authenticator Transport Enumeration (enum AuthenticatorTransport)</see>
    /// </remarks>
    [ESName("usb")]
    Usb = 0,

    /// <summary>
    /// JavaScript 字符串取值 “nfc”；属于 AuthenticatorTransport 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-authenticatortransport-nfc">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.4 Authenticator Transport Enumeration (enum AuthenticatorTransport)</see>
    /// </remarks>
    [ESName("nfc")]
    Nfc = 1,

    /// <summary>
    /// JavaScript 字符串取值 “ble”；属于 AuthenticatorTransport 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-authenticatortransport-ble">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.4 Authenticator Transport Enumeration (enum AuthenticatorTransport)</see>
    /// </remarks>
    [ESName("ble")]
    Ble = 2,

    /// <summary>
    /// JavaScript 字符串取值 “smart-card”；属于 AuthenticatorTransport 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-authenticatortransport-smart-card">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.4 Authenticator Transport Enumeration (enum AuthenticatorTransport)</see>
    /// </remarks>
    [ESName("smart-card")]
    SmartCard = 3,

    /// <summary>
    /// JavaScript 字符串取值 “hybrid”；属于 AuthenticatorTransport 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-authenticatortransport-hybrid">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.4 Authenticator Transport Enumeration (enum AuthenticatorTransport)</see>
    /// </remarks>
    [ESName("hybrid")]
    Hybrid = 4,

    /// <summary>
    /// JavaScript 字符串取值 “internal”；属于 AuthenticatorTransport 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-authenticatortransport-internal">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.4 Authenticator Transport Enumeration (enum AuthenticatorTransport)</see>
    /// </remarks>
    [ESName("internal")]
    Internal = 5
}

/// <summary>
/// WebIDL enum AutoKeyword。定义于 WebVTT: The Web Video Text Tracks Format。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webvtt/#enumdef-autokeyword">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
/// </remarks>
[String]
[ESName("AutoKeyword")]
public enum AutoKeyword
{
    /// <summary>
    /// JavaScript 字符串取值 “auto”；属于 AutoKeyword 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/#dom-autokeyword-auto">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
    /// </remarks>
    [ESName("auto")]
    Auto = 0
}

/// <summary>
/// WebIDL enum AutomationRate。定义于 Web Audio API 1.1。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-audio-api/#enumdef-automationrate">Web Audio API 1.1: 1.6 The AudioParam Interface</see>
/// </remarks>
[String]
[ESName("AutomationRate")]
public enum AutomationRate
{
    /// <summary>
    /// JavaScript 字符串取值 “a-rate”；属于 AutomationRate 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-automationrate-a-rate">Web Audio API 1.1: 1.6 The AudioParam Interface</see>
    /// </remarks>
    [ESName("a-rate")]
    ARate = 0,

    /// <summary>
    /// JavaScript 字符串取值 “k-rate”；属于 AutomationRate 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-automationrate-k-rate">Web Audio API 1.1: 1.6 The AudioParam Interface</see>
    /// </remarks>
    [ESName("k-rate")]
    KRate = 1
}

/// <summary>
/// WebIDL enum AutoplayPolicy。定义于 Autoplay Policy Detection。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/autoplay/#enumdef-autoplaypolicy">Autoplay Policy Detection: 2.1 Autoplay Policy Enum</see>
/// </remarks>
[String]
[ESName("AutoplayPolicy")]
public enum AutoplayPolicy
{
    /// <summary>
    /// JavaScript 字符串取值 “allowed”；属于 AutoplayPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/autoplay/#dom-autoplaypolicy-allowed">Autoplay Policy Detection: 2.1 Autoplay Policy Enum</see>
    /// </remarks>
    [ESName("allowed")]
    Allowed = 0,

    /// <summary>
    /// JavaScript 字符串取值 “allowed-muted”；属于 AutoplayPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/autoplay/#dom-autoplaypolicy-allowed-muted">Autoplay Policy Detection: 2.1 Autoplay Policy Enum</see>
    /// </remarks>
    [ESName("allowed-muted")]
    AllowedMuted = 1,

    /// <summary>
    /// JavaScript 字符串取值 “disallowed”；属于 AutoplayPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/autoplay/#dom-autoplaypolicy-disallowed">Autoplay Policy Detection: 2.1 Autoplay Policy Enum</see>
    /// </remarks>
    [ESName("disallowed")]
    Disallowed = 2
}

/// <summary>
/// WebIDL enum AutoplayPolicyMediaType。定义于 Autoplay Policy Detection。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/autoplay/#enumdef-autoplaypolicymediatype">Autoplay Policy Detection: 2.2 The Autoplay Detection Methods</see>
/// </remarks>
[String]
[ESName("AutoplayPolicyMediaType")]
public enum AutoplayPolicyMediaType
{
    /// <summary>
    /// JavaScript 字符串取值 “mediaelement”；属于 AutoplayPolicyMediaType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/autoplay/#dom-autoplaypolicymediatype-mediaelement">Autoplay Policy Detection: 2.2 The Autoplay Detection Methods</see>
    /// </remarks>
    [ESName("mediaelement")]
    Mediaelement = 0,

    /// <summary>
    /// JavaScript 字符串取值 “audiocontext”；属于 AutoplayPolicyMediaType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/autoplay/#dom-autoplaypolicymediatype-audiocontext">Autoplay Policy Detection: 2.2 The Autoplay Detection Methods</see>
    /// </remarks>
    [ESName("audiocontext")]
    Audiocontext = 1
}

/// <summary>
/// WebIDL enum Availability。定义于 Writing Assistance APIs。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#enumdef-availability">Writing Assistance APIs: 5.1 Common APIs</see>
/// </remarks>
[String]
[ESName("Availability")]
public enum Availability
{
    /// <summary>
    /// JavaScript 字符串取值 “unavailable”；属于 Availability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-availability-unavailable">Writing Assistance APIs: 5.1 Common APIs</see>
    /// </remarks>
    [ESName("unavailable")]
    Unavailable = 0,

    /// <summary>
    /// JavaScript 字符串取值 “downloadable”；属于 Availability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-availability-downloadable">Writing Assistance APIs: 5.1 Common APIs</see>
    /// </remarks>
    [ESName("downloadable")]
    Downloadable = 1,

    /// <summary>
    /// JavaScript 字符串取值 “downloading”；属于 Availability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-availability-downloading">Writing Assistance APIs: 5.1 Common APIs</see>
    /// </remarks>
    [ESName("downloading")]
    Downloading = 2,

    /// <summary>
    /// JavaScript 字符串取值 “available”；属于 Availability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-availability-available">Writing Assistance APIs: 5.1 Common APIs</see>
    /// </remarks>
    [ESName("available")]
    Available = 3
}

/// <summary>
/// WebIDL enum AvcBitstreamFormat。定义于 AVC (H.264) WebCodecs Registration。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/avc_codec_registration.html#enumdef-avcbitstreamformat">AVC (H.264) WebCodecs Registration: 5.2 AvcBitstreamFormat</see>
/// </remarks>
[String]
[ESName("AvcBitstreamFormat")]
public enum AvcBitstreamFormat
{
    /// <summary>
    /// JavaScript 字符串取值 “annexb”；属于 AvcBitstreamFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/avc_codec_registration.html#dom-avcbitstreamformat-annexb">AVC (H.264) WebCodecs Registration: 5.2 AvcBitstreamFormat</see>
    /// </remarks>
    [ESName("annexb")]
    Annexb = 0,

    /// <summary>
    /// JavaScript 字符串取值 “avc”；属于 AvcBitstreamFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/avc_codec_registration.html#dom-avcbitstreamformat-avc">AVC (H.264) WebCodecs Registration: 5.2 AvcBitstreamFormat</see>
    /// </remarks>
    [ESName("avc")]
    Avc = 1
}

/// <summary>
/// WebIDL enum BackgroundFetchFailureReason。定义于 Background Fetch。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/background-fetch/#enumdef-backgroundfetchfailurereason">Background Fetch: 6.4 BackgroundFetchRegistration</see>
/// </remarks>
[String]
[ESName("BackgroundFetchFailureReason")]
public enum BackgroundFetchFailureReason
{
    /// <summary>
    /// JavaScript 字符串取值 “”；属于 BackgroundFetchFailureReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/background-fetch/">Background Fetch: BackgroundFetchFailureReason.</see>
    /// </remarks>
    [ESName("")]
    Empty = 0,

    /// <summary>
    /// JavaScript 字符串取值 “aborted”；属于 BackgroundFetchFailureReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/background-fetch/#dom-backgroundfetchfailurereason-aborted">Background Fetch: 6.4 BackgroundFetchRegistration</see>
    /// </remarks>
    [ESName("aborted")]
    Aborted = 1,

    /// <summary>
    /// JavaScript 字符串取值 “bad-status”；属于 BackgroundFetchFailureReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/background-fetch/#dom-backgroundfetchfailurereason-bad-status">Background Fetch: 6.4 BackgroundFetchRegistration</see>
    /// </remarks>
    [ESName("bad-status")]
    BadStatus = 2,

    /// <summary>
    /// JavaScript 字符串取值 “fetch-error”；属于 BackgroundFetchFailureReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/background-fetch/#dom-backgroundfetchfailurereason-fetch-error">Background Fetch: 6.4 BackgroundFetchRegistration</see>
    /// </remarks>
    [ESName("fetch-error")]
    FetchError = 3,

    /// <summary>
    /// JavaScript 字符串取值 “quota-exceeded”；属于 BackgroundFetchFailureReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/background-fetch/#dom-backgroundfetchfailurereason-quota-exceeded">Background Fetch: 6.4 BackgroundFetchRegistration</see>
    /// </remarks>
    [ESName("quota-exceeded")]
    QuotaExceeded = 4,

    /// <summary>
    /// JavaScript 字符串取值 “download-total-exceeded”；属于 BackgroundFetchFailureReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/background-fetch/#dom-backgroundfetchfailurereason-download-total-exceeded">Background Fetch: 6.4 BackgroundFetchRegistration</see>
    /// </remarks>
    [ESName("download-total-exceeded")]
    DownloadTotalExceeded = 5
}

/// <summary>
/// WebIDL enum BackgroundFetchResult。定义于 Background Fetch。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/background-fetch/#enumdef-backgroundfetchresult">Background Fetch: 6.4 BackgroundFetchRegistration</see>
/// </remarks>
[String]
[ESName("BackgroundFetchResult")]
public enum BackgroundFetchResult
{
    /// <summary>
    /// JavaScript 字符串取值 “”；属于 BackgroundFetchResult 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/background-fetch/">Background Fetch: BackgroundFetchResult.</see>
    /// </remarks>
    [ESName("")]
    Empty = 0,

    /// <summary>
    /// JavaScript 字符串取值 “success”；属于 BackgroundFetchResult 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/background-fetch/#dom-backgroundfetchresult-success">Background Fetch: 6.4 BackgroundFetchRegistration</see>
    /// </remarks>
    [ESName("success")]
    Success = 1,

    /// <summary>
    /// JavaScript 字符串取值 “failure”；属于 BackgroundFetchResult 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/background-fetch/#dom-backgroundfetchresult-failure">Background Fetch: 6.4 BackgroundFetchRegistration</see>
    /// </remarks>
    [ESName("failure")]
    Failure = 2
}

/// <summary>
/// WebIDL enum BarcodeFormat。定义于 Accelerated Shape Detection in Images。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/shape-detection-api/#enumdef-barcodeformat">Accelerated Shape Detection in Images: 2.3.3 BarcodeFormat</see>
/// </remarks>
[String]
[ESName("BarcodeFormat")]
public enum BarcodeFormat
{
    /// <summary>
    /// JavaScript 字符串取值 “aztec”；属于 BarcodeFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-barcodeformat-aztec">Accelerated Shape Detection in Images: 2.3.3 BarcodeFormat</see>
    /// </remarks>
    [ESName("aztec")]
    Aztec = 0,

    /// <summary>
    /// JavaScript 字符串取值 “code_128”；属于 BarcodeFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-barcodeformat-code_128">Accelerated Shape Detection in Images: 2.3.3 BarcodeFormat</see>
    /// </remarks>
    [ESName("code_128")]
    Code128 = 1,

    /// <summary>
    /// JavaScript 字符串取值 “code_39”；属于 BarcodeFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-barcodeformat-code_39">Accelerated Shape Detection in Images: 2.3.3 BarcodeFormat</see>
    /// </remarks>
    [ESName("code_39")]
    Code39 = 2,

    /// <summary>
    /// JavaScript 字符串取值 “code_93”；属于 BarcodeFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-barcodeformat-code_93">Accelerated Shape Detection in Images: 2.3.3 BarcodeFormat</see>
    /// </remarks>
    [ESName("code_93")]
    Code93 = 3,

    /// <summary>
    /// JavaScript 字符串取值 “codabar”；属于 BarcodeFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-barcodeformat-codabar">Accelerated Shape Detection in Images: 2.3.3 BarcodeFormat</see>
    /// </remarks>
    [ESName("codabar")]
    Codabar = 4,

    /// <summary>
    /// JavaScript 字符串取值 “data_matrix”；属于 BarcodeFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-barcodeformat-data_matrix">Accelerated Shape Detection in Images: 2.3.3 BarcodeFormat</see>
    /// </remarks>
    [ESName("data_matrix")]
    DataMatrix = 5,

    /// <summary>
    /// JavaScript 字符串取值 “ean_13”；属于 BarcodeFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-barcodeformat-ean_13">Accelerated Shape Detection in Images: 2.3.3 BarcodeFormat</see>
    /// </remarks>
    [ESName("ean_13")]
    Ean13 = 6,

    /// <summary>
    /// JavaScript 字符串取值 “ean_8”；属于 BarcodeFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-barcodeformat-ean_8">Accelerated Shape Detection in Images: 2.3.3 BarcodeFormat</see>
    /// </remarks>
    [ESName("ean_8")]
    Ean8 = 7,

    /// <summary>
    /// JavaScript 字符串取值 “itf”；属于 BarcodeFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-barcodeformat-itf">Accelerated Shape Detection in Images: 2.3.3 BarcodeFormat</see>
    /// </remarks>
    [ESName("itf")]
    Itf = 8,

    /// <summary>
    /// JavaScript 字符串取值 “pdf417”；属于 BarcodeFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-barcodeformat-pdf417">Accelerated Shape Detection in Images: 2.3.3 BarcodeFormat</see>
    /// </remarks>
    [ESName("pdf417")]
    Pdf417 = 9,

    /// <summary>
    /// JavaScript 字符串取值 “qr_code”；属于 BarcodeFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-barcodeformat-qr_code">Accelerated Shape Detection in Images: 2.3.3 BarcodeFormat</see>
    /// </remarks>
    [ESName("qr_code")]
    QrCode = 10,

    /// <summary>
    /// JavaScript 字符串取值 “unknown”；属于 BarcodeFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-barcodeformat-unknown">Accelerated Shape Detection in Images: 2.3.3 BarcodeFormat</see>
    /// </remarks>
    [ESName("unknown")]
    Unknown = 11,

    /// <summary>
    /// JavaScript 字符串取值 “upc_a”；属于 BarcodeFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-barcodeformat-upc_a">Accelerated Shape Detection in Images: 2.3.3 BarcodeFormat</see>
    /// </remarks>
    [ESName("upc_a")]
    UpcA = 12,

    /// <summary>
    /// JavaScript 字符串取值 “upc_e”；属于 BarcodeFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-barcodeformat-upc_e">Accelerated Shape Detection in Images: 2.3.3 BarcodeFormat</see>
    /// </remarks>
    [ESName("upc_e")]
    UpcE = 13
}

/// <summary>
/// WebIDL enum BinaryType。定义于 WebSockets Standard。
/// </summary>
/// <remarks>
/// <see href="https://websockets.spec.whatwg.org/#enumdef-binarytype">WebSockets Standard: 3.1 Interface definition</see>
/// </remarks>
[String]
[ESName("BinaryType")]
public enum BinaryType
{
    /// <summary>
    /// JavaScript 字符串取值 “blob”；属于 BinaryType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://websockets.spec.whatwg.org/#dom-binarytype-blob">WebSockets Standard: 4 Feedback from the protocol</see>
    /// </remarks>
    /// <example>
    /// <code>&quot;blob&quot;</code>
    /// </example>
    [ESName("blob")]
    Blob = 0,

    /// <summary>
    /// JavaScript 字符串取值 “arraybuffer”；属于 BinaryType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://websockets.spec.whatwg.org/#dom-binarytype-arraybuffer">WebSockets Standard: 4 Feedback from the protocol</see>
    /// </remarks>
    /// <example>
    /// <code>&quot;arraybuffer&quot;</code>
    /// </example>
    [ESName("arraybuffer")]
    Arraybuffer = 1
}

/// <summary>
/// WebIDL enum BiquadFilterType。定义于 Web Audio API 1.1。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-audio-api/#enumdef-biquadfiltertype">Web Audio API 1.1: 1.13 The BiquadFilterNode Interface</see>
/// </remarks>
[String]
[ESName("BiquadFilterType")]
public enum BiquadFilterType
{
    /// <summary>
    /// JavaScript 字符串取值 “lowpass”；属于 BiquadFilterType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-biquadfiltertype-lowpass">Web Audio API 1.1: 1.13 The BiquadFilterNode Interface</see>
    /// </remarks>
    [ESName("lowpass")]
    Lowpass = 0,

    /// <summary>
    /// JavaScript 字符串取值 “highpass”；属于 BiquadFilterType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-biquadfiltertype-highpass">Web Audio API 1.1: 1.13 The BiquadFilterNode Interface</see>
    /// </remarks>
    [ESName("highpass")]
    Highpass = 1,

    /// <summary>
    /// JavaScript 字符串取值 “bandpass”；属于 BiquadFilterType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-biquadfiltertype-bandpass">Web Audio API 1.1: 1.13 The BiquadFilterNode Interface</see>
    /// </remarks>
    [ESName("bandpass")]
    Bandpass = 2,

    /// <summary>
    /// JavaScript 字符串取值 “lowshelf”；属于 BiquadFilterType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-biquadfiltertype-lowshelf">Web Audio API 1.1: 1.13 The BiquadFilterNode Interface</see>
    /// </remarks>
    [ESName("lowshelf")]
    Lowshelf = 3,

    /// <summary>
    /// JavaScript 字符串取值 “highshelf”；属于 BiquadFilterType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-biquadfiltertype-highshelf">Web Audio API 1.1: 1.13 The BiquadFilterNode Interface</see>
    /// </remarks>
    [ESName("highshelf")]
    Highshelf = 4,

    /// <summary>
    /// JavaScript 字符串取值 “peaking”；属于 BiquadFilterType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-biquadfiltertype-peaking">Web Audio API 1.1: 1.13 The BiquadFilterNode Interface</see>
    /// </remarks>
    [ESName("peaking")]
    Peaking = 5,

    /// <summary>
    /// JavaScript 字符串取值 “notch”；属于 BiquadFilterType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-biquadfiltertype-notch">Web Audio API 1.1: 1.13 The BiquadFilterNode Interface</see>
    /// </remarks>
    [ESName("notch")]
    Notch = 6,

    /// <summary>
    /// JavaScript 字符串取值 “allpass”；属于 BiquadFilterType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-biquadfiltertype-allpass">Web Audio API 1.1: 1.13 The BiquadFilterNode Interface</see>
    /// </remarks>
    [ESName("allpass")]
    Allpass = 7
}

/// <summary>
/// WebIDL enum BitrateMode。定义于 MediaStream Recording。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-record/#enumdef-bitratemode">MediaStream Recording: 2.6 BitrateMode</see>
/// </remarks>
[String]
[ESName("BitrateMode")]
public enum BitrateMode
{
    /// <summary>
    /// JavaScript 字符串取值 “constant”；属于 BitrateMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-record/#dom-bitratemode-constant">MediaStream Recording: 2.6.1 Values</see>
    /// </remarks>
    [ESName("constant")]
    Constant = 0,

    /// <summary>
    /// JavaScript 字符串取值 “variable”；属于 BitrateMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-record/#dom-bitratemode-variable">MediaStream Recording: 2.6.1 Values</see>
    /// </remarks>
    [ESName("variable")]
    Variable = 1
}

/// <summary>
/// WebIDL enum CSSBoxType。定义于 CSSOM View Module Level 1。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/cssom-view-1/#enumdef-cssboxtype">CSSOM View Module Level 1: 11.1 The GeometryUtils Interface</see>
/// </remarks>
[String]
[ESName("CSSBoxType")]
public enum CSSBoxType
{
    /// <summary>
    /// JavaScript 字符串取值 “margin”；属于 CSSBoxType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/cssom-view-1/#dom-cssboxtype-margin">CSSOM View Module Level 1: 11.1 The GeometryUtils Interface</see>
    /// </remarks>
    [ESName("margin")]
    Margin = 0,

    /// <summary>
    /// JavaScript 字符串取值 “border”；属于 CSSBoxType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/cssom-view-1/#dom-cssboxtype-border">CSSOM View Module Level 1: 11.1 The GeometryUtils Interface</see>
    /// </remarks>
    [ESName("border")]
    Border = 1,

    /// <summary>
    /// JavaScript 字符串取值 “padding”；属于 CSSBoxType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/cssom-view-1/#dom-cssboxtype-padding">CSSOM View Module Level 1: 11.1 The GeometryUtils Interface</see>
    /// </remarks>
    [ESName("padding")]
    Padding = 2,

    /// <summary>
    /// JavaScript 字符串取值 “content”；属于 CSSBoxType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/cssom-view-1/#dom-cssboxtype-content">CSSOM View Module Level 1: 11.1 The GeometryUtils Interface</see>
    /// </remarks>
    [ESName("content")]
    Content = 3
}

/// <summary>
/// WebIDL enum CanPlayTypeResult。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/media.html#canplaytyperesult">HTML Standard: 4.8.11 Media elements</see>
/// </remarks>
[String]
[ESName("CanPlayTypeResult")]
public enum CanPlayTypeResult
{
    /// <summary>
    /// JavaScript 字符串取值 “”；属于 CanPlayTypeResult 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: CanPlayTypeResult.</see>
    /// </remarks>
    [ESName("")]
    Empty = 0,

    /// <summary>
    /// JavaScript 字符串取值 “maybe”；属于 CanPlayTypeResult 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/media.html#dom-canplaytyperesult-maybe">HTML Standard: 4.8.11.3 MIME types</see>
    /// </remarks>
    [ESName("maybe")]
    Maybe = 1,

    /// <summary>
    /// JavaScript 字符串取值 “probably”；属于 CanPlayTypeResult 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/media.html#dom-canplaytyperesult-probably">HTML Standard: 4.8.11.3 MIME types</see>
    /// </remarks>
    [ESName("probably")]
    Probably = 2
}

/// <summary>
/// WebIDL enum CanvasColorType。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/canvas.html#canvascolortype">HTML Standard: 4.12.5.1 The 2D rendering context</see>
/// </remarks>
[String]
[ESName("CanvasColorType")]
public enum CanvasColorType
{
    /// <summary>
    /// JavaScript 字符串取值 “unorm8”；属于 CanvasColorType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-canvascolortype-unorm8">HTML Standard: 4.12.5.1 The 2D rendering context</see>
    /// </remarks>
    [ESName("unorm8")]
    Unorm8 = 0,

    /// <summary>
    /// JavaScript 字符串取值 “float16”；属于 CanvasColorType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-canvascolortype-float16">HTML Standard: 4.12.5.1 The 2D rendering context</see>
    /// </remarks>
    [ESName("float16")]
    Float16 = 1
}

/// <summary>
/// WebIDL enum CanvasDirection。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/canvas.html#canvasdirection">HTML Standard: 4.12.5.1 The 2D rendering context</see>
/// </remarks>
[String]
[ESName("CanvasDirection")]
public enum CanvasDirection
{
    /// <summary>
    /// JavaScript 字符串取值 “ltr”；属于 CanvasDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-direction-ltr">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("ltr")]
    Ltr = 0,

    /// <summary>
    /// JavaScript 字符串取值 “rtl”；属于 CanvasDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-direction-rtl">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("rtl")]
    Rtl = 1,

    /// <summary>
    /// JavaScript 字符串取值 “inherit”；属于 CanvasDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-direction-inherit">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("inherit")]
    Inherit = 2
}

/// <summary>
/// WebIDL enum CanvasFillRule。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/canvas.html#canvasfillrule">HTML Standard: 4.12.5.1 The 2D rendering context</see>
/// </remarks>
[String]
[ESName("CanvasFillRule")]
public enum CanvasFillRule
{
    /// <summary>
    /// JavaScript 字符串取值 “nonzero”；属于 CanvasFillRule 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fillrule-nonzero">HTML Standard: 4.12.5.1 The 2D rendering context</see>
    /// </remarks>
    [ESName("nonzero")]
    Nonzero = 0,

    /// <summary>
    /// JavaScript 字符串取值 “evenodd”；属于 CanvasFillRule 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fillrule-evenodd">HTML Standard: 4.12.5.1 The 2D rendering context</see>
    /// </remarks>
    [ESName("evenodd")]
    Evenodd = 1
}

/// <summary>
/// WebIDL enum CanvasFontKerning。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/canvas.html#canvasfontkerning">HTML Standard: 4.12.5.1 The 2D rendering context</see>
/// </remarks>
[String]
[ESName("CanvasFontKerning")]
public enum CanvasFontKerning
{
    /// <summary>
    /// JavaScript 字符串取值 “auto”；属于 CanvasFontKerning 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontkerning-auto">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("auto")]
    Auto = 0,

    /// <summary>
    /// JavaScript 字符串取值 “normal”；属于 CanvasFontKerning 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontkerning-normal">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("normal")]
    Normal = 1,

    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 CanvasFontKerning 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontkerning-none">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("none")]
    None = 2
}

/// <summary>
/// WebIDL enum CanvasFontStretch。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/canvas.html#canvasfontstretch">HTML Standard: 4.12.5.1 The 2D rendering context</see>
/// </remarks>
[String]
[ESName("CanvasFontStretch")]
public enum CanvasFontStretch
{
    /// <summary>
    /// JavaScript 字符串取值 “ultra-condensed”；属于 CanvasFontStretch 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontstretch-ultra-condensed">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("ultra-condensed")]
    UltraCondensed = 0,

    /// <summary>
    /// JavaScript 字符串取值 “extra-condensed”；属于 CanvasFontStretch 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontstretch-extra-condensed">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("extra-condensed")]
    ExtraCondensed = 1,

    /// <summary>
    /// JavaScript 字符串取值 “condensed”；属于 CanvasFontStretch 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontstretch-condensed">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("condensed")]
    Condensed = 2,

    /// <summary>
    /// JavaScript 字符串取值 “semi-condensed”；属于 CanvasFontStretch 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontstretch-semi-condensed">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("semi-condensed")]
    SemiCondensed = 3,

    /// <summary>
    /// JavaScript 字符串取值 “normal”；属于 CanvasFontStretch 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontstretch-normal">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("normal")]
    Normal = 4,

    /// <summary>
    /// JavaScript 字符串取值 “semi-expanded”；属于 CanvasFontStretch 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontstretch-semi-expanded">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("semi-expanded")]
    SemiExpanded = 5,

    /// <summary>
    /// JavaScript 字符串取值 “expanded”；属于 CanvasFontStretch 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontstretch-expanded">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("expanded")]
    Expanded = 6,

    /// <summary>
    /// JavaScript 字符串取值 “extra-expanded”；属于 CanvasFontStretch 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontstretch-extra-expanded">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("extra-expanded")]
    ExtraExpanded = 7,

    /// <summary>
    /// JavaScript 字符串取值 “ultra-expanded”；属于 CanvasFontStretch 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontstretch-ultra-expanded">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("ultra-expanded")]
    UltraExpanded = 8
}

/// <summary>
/// WebIDL enum CanvasFontVariantCaps。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/canvas.html#canvasfontvariantcaps">HTML Standard: 4.12.5.1 The 2D rendering context</see>
/// </remarks>
[String]
[ESName("CanvasFontVariantCaps")]
public enum CanvasFontVariantCaps
{
    /// <summary>
    /// JavaScript 字符串取值 “normal”；属于 CanvasFontVariantCaps 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontvariantcaps-normal">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("normal")]
    Normal = 0,

    /// <summary>
    /// JavaScript 字符串取值 “small-caps”；属于 CanvasFontVariantCaps 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontvariantcaps-small-caps">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("small-caps")]
    SmallCaps = 1,

    /// <summary>
    /// JavaScript 字符串取值 “all-small-caps”；属于 CanvasFontVariantCaps 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontvariantcaps-all-small-caps">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("all-small-caps")]
    AllSmallCaps = 2,

    /// <summary>
    /// JavaScript 字符串取值 “petite-caps”；属于 CanvasFontVariantCaps 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontvariantcaps-petite-caps">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("petite-caps")]
    PetiteCaps = 3,

    /// <summary>
    /// JavaScript 字符串取值 “all-petite-caps”；属于 CanvasFontVariantCaps 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontvariantcaps-all-petite-caps">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("all-petite-caps")]
    AllPetiteCaps = 4,

    /// <summary>
    /// JavaScript 字符串取值 “unicase”；属于 CanvasFontVariantCaps 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontvariantcaps-unicase">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("unicase")]
    Unicase = 5,

    /// <summary>
    /// JavaScript 字符串取值 “titling-caps”；属于 CanvasFontVariantCaps 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-fontvariantcaps-titling-caps">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("titling-caps")]
    TitlingCaps = 6
}

/// <summary>
/// WebIDL enum CanvasLineCap。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/canvas.html#canvaslinecap">HTML Standard: 4.12.5.1 The 2D rendering context</see>
/// </remarks>
[String]
[ESName("CanvasLineCap")]
public enum CanvasLineCap
{
    /// <summary>
    /// JavaScript 字符串取值 “butt”；属于 CanvasLineCap 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: CanvasLineCap.butt</see>
    /// </remarks>
    [ESName("butt")]
    Butt = 0,

    /// <summary>
    /// JavaScript 字符串取值 “round”；属于 CanvasLineCap 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: CanvasLineCap.round</see>
    /// </remarks>
    [ESName("round")]
    Round = 1,

    /// <summary>
    /// JavaScript 字符串取值 “square”；属于 CanvasLineCap 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: CanvasLineCap.square</see>
    /// </remarks>
    [ESName("square")]
    Square = 2
}

/// <summary>
/// WebIDL enum CanvasLineJoin。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/canvas.html#canvaslinejoin">HTML Standard: 4.12.5.1 The 2D rendering context</see>
/// </remarks>
[String]
[ESName("CanvasLineJoin")]
public enum CanvasLineJoin
{
    /// <summary>
    /// JavaScript 字符串取值 “round”；属于 CanvasLineJoin 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: CanvasLineJoin.round</see>
    /// </remarks>
    [ESName("round")]
    Round = 0,

    /// <summary>
    /// JavaScript 字符串取值 “bevel”；属于 CanvasLineJoin 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: CanvasLineJoin.bevel</see>
    /// </remarks>
    [ESName("bevel")]
    Bevel = 1,

    /// <summary>
    /// JavaScript 字符串取值 “miter”；属于 CanvasLineJoin 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: CanvasLineJoin.miter</see>
    /// </remarks>
    [ESName("miter")]
    Miter = 2
}

/// <summary>
/// WebIDL enum CanvasTextAlign。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/canvas.html#canvastextalign">HTML Standard: 4.12.5.1 The 2D rendering context</see>
/// </remarks>
[String]
[ESName("CanvasTextAlign")]
public enum CanvasTextAlign
{
    /// <summary>
    /// JavaScript 字符串取值 “start”；属于 CanvasTextAlign 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-textalign-start">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("start")]
    Start = 0,

    /// <summary>
    /// JavaScript 字符串取值 “end”；属于 CanvasTextAlign 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-textalign-end">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("end")]
    End = 1,

    /// <summary>
    /// JavaScript 字符串取值 “left”；属于 CanvasTextAlign 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-textalign-left">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("left")]
    Left = 2,

    /// <summary>
    /// JavaScript 字符串取值 “right”；属于 CanvasTextAlign 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-textalign-right">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("right")]
    Right = 3,

    /// <summary>
    /// JavaScript 字符串取值 “center”；属于 CanvasTextAlign 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-textalign-center">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("center")]
    Center = 4
}

/// <summary>
/// WebIDL enum CanvasTextBaseline。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/canvas.html#canvastextbaseline">HTML Standard: 4.12.5.1 The 2D rendering context</see>
/// </remarks>
[String]
[ESName("CanvasTextBaseline")]
public enum CanvasTextBaseline
{
    /// <summary>
    /// JavaScript 字符串取值 “top”；属于 CanvasTextBaseline 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-textbaseline-top">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("top")]
    Top = 0,

    /// <summary>
    /// JavaScript 字符串取值 “hanging”；属于 CanvasTextBaseline 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-textbaseline-hanging">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("hanging")]
    Hanging = 1,

    /// <summary>
    /// JavaScript 字符串取值 “middle”；属于 CanvasTextBaseline 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-textbaseline-middle">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("middle")]
    Middle = 2,

    /// <summary>
    /// JavaScript 字符串取值 “alphabetic”；属于 CanvasTextBaseline 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-textbaseline-alphabetic">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("alphabetic")]
    Alphabetic = 3,

    /// <summary>
    /// JavaScript 字符串取值 “ideographic”；属于 CanvasTextBaseline 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-textbaseline-ideographic">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("ideographic")]
    Ideographic = 4,

    /// <summary>
    /// JavaScript 字符串取值 “bottom”；属于 CanvasTextBaseline 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-textbaseline-bottom">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("bottom")]
    Bottom = 5
}

/// <summary>
/// WebIDL enum CanvasTextRendering。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/canvas.html#canvastextrendering">HTML Standard: 4.12.5.1 The 2D rendering context</see>
/// </remarks>
[String]
[ESName("CanvasTextRendering")]
public enum CanvasTextRendering
{
    /// <summary>
    /// JavaScript 字符串取值 “auto”；属于 CanvasTextRendering 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-textrendering-auto">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("auto")]
    Auto = 0,

    /// <summary>
    /// JavaScript 字符串取值 “optimizeSpeed”；属于 CanvasTextRendering 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-textrendering-optimizespeed">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("optimizeSpeed")]
    OptimizeSpeed = 1,

    /// <summary>
    /// JavaScript 字符串取值 “optimizeLegibility”；属于 CanvasTextRendering 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-textrendering-optimizelegibility">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("optimizeLegibility")]
    OptimizeLegibility = 2,

    /// <summary>
    /// JavaScript 字符串取值 “geometricPrecision”；属于 CanvasTextRendering 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-textrendering-geometricprecision">HTML Standard: 4.12.5.1.5 Text styles</see>
    /// </remarks>
    [ESName("geometricPrecision")]
    GeometricPrecision = 3
}

/// <summary>
/// WebIDL enum CanvasToneMappingMode。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/canvas.html#canvastonemappingmode">HTML Standard: 4.12.5.4 Color spaces and color space conversion</see>
/// </remarks>
[String]
[ESName("CanvasToneMappingMode")]
public enum CanvasToneMappingMode
{
    /// <summary>
    /// JavaScript 字符串取值 “standard”；属于 CanvasToneMappingMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-canvastonemappingmode-standard">HTML Standard: 4.12.5.4 Color spaces and color space conversion</see>
    /// </remarks>
    [ESName("standard")]
    Standard = 0,

    /// <summary>
    /// JavaScript 字符串取值 “extended”；属于 CanvasToneMappingMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-canvastonemappingmode-extended">HTML Standard: 4.12.5.4 Color spaces and color space conversion</see>
    /// </remarks>
    [ESName("extended")]
    Extended = 1
}

/// <summary>
/// WebIDL enum CaptureAction。定义于 The Capture-Handle Actions Mechanism。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-handle/actions/#dom-captureaction">The Capture-Handle Actions Mechanism: 3.1.1 Registering and responding to capture actions</see>
/// </remarks>
[String]
[ESName("CaptureAction")]
public enum CaptureAction
{
    /// <summary>
    /// JavaScript 字符串取值 “next”；属于 CaptureAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-handle/actions/#dom-captureaction-next">The Capture-Handle Actions Mechanism: 3.1.1 Registering and responding to capture actions</see>
    /// </remarks>
    [ESName("next")]
    Next = 0,

    /// <summary>
    /// JavaScript 字符串取值 “previous”；属于 CaptureAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-handle/actions/#dom-captureaction-previous">The Capture-Handle Actions Mechanism: 3.1.1 Registering and responding to capture actions</see>
    /// </remarks>
    [ESName("previous")]
    Previous = 1,

    /// <summary>
    /// JavaScript 字符串取值 “first”；属于 CaptureAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-handle/actions/#dom-captureaction-first">The Capture-Handle Actions Mechanism: 3.1.1 Registering and responding to capture actions</see>
    /// </remarks>
    [ESName("first")]
    First = 2,

    /// <summary>
    /// JavaScript 字符串取值 “last”；属于 CaptureAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-handle/actions/#dom-captureaction-last">The Capture-Handle Actions Mechanism: 3.1.1 Registering and responding to capture actions</see>
    /// </remarks>
    [ESName("last")]
    Last = 3
}

/// <summary>
/// WebIDL enum CaptureStartFocusBehavior。定义于 Screen Capture。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-screen-share/#dom-capturestartfocusbehavior">Screen Capture: 5.4.2 CaptureStartFocusBehavior</see>
/// </remarks>
[String]
[ESName("CaptureStartFocusBehavior")]
public enum CaptureStartFocusBehavior
{
    /// <summary>
    /// JavaScript 字符串取值 “focus-capturing-application”；属于 CaptureStartFocusBehavior 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-CaptureStartFocusBehavior.focus-capturing-application">Screen Capture: 5.4.2 CaptureStartFocusBehavior</see>
    /// </remarks>
    [ESName("focus-capturing-application")]
    FocusCapturingApplication = 0,

    /// <summary>
    /// JavaScript 字符串取值 “focus-captured-surface”；属于 CaptureStartFocusBehavior 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-CaptureStartFocusBehavior.focus-captured-surface">Screen Capture: 5.4.2 CaptureStartFocusBehavior</see>
    /// </remarks>
    [ESName("focus-captured-surface")]
    FocusCapturedSurface = 1,

    /// <summary>
    /// JavaScript 字符串取值 “no-focus-change”；属于 CaptureStartFocusBehavior 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-CaptureStartFocusBehavior.no-focus-change">Screen Capture: 5.4.2 CaptureStartFocusBehavior</see>
    /// </remarks>
    [ESName("no-focus-change")]
    NoFocusChange = 2
}

/// <summary>
/// WebIDL enum ChannelCountMode。定义于 Web Audio API 1.1。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-audio-api/#enumdef-channelcountmode">Web Audio API 1.1: 1.5.1 AudioNode Creation</see>
/// </remarks>
[String]
[ESName("ChannelCountMode")]
public enum ChannelCountMode
{
    /// <summary>
    /// JavaScript 字符串取值 “max”；属于 ChannelCountMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-channelcountmode-max">Web Audio API 1.1: 1.5.1 AudioNode Creation</see>
    /// </remarks>
    [ESName("max")]
    Max = 0,

    /// <summary>
    /// JavaScript 字符串取值 “clamped-max”；属于 ChannelCountMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-channelcountmode-clamped-max">Web Audio API 1.1: 1.5.1 AudioNode Creation</see>
    /// </remarks>
    [ESName("clamped-max")]
    ClampedMax = 1,

    /// <summary>
    /// JavaScript 字符串取值 “explicit”；属于 ChannelCountMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-channelcountmode-explicit">Web Audio API 1.1: 1.5.1 AudioNode Creation</see>
    /// </remarks>
    [ESName("explicit")]
    Explicit = 2
}

/// <summary>
/// WebIDL enum ChannelInterpretation。定义于 Web Audio API 1.1。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-audio-api/#enumdef-channelinterpretation">Web Audio API 1.1: 1.5.1 AudioNode Creation</see>
/// </remarks>
[String]
[ESName("ChannelInterpretation")]
public enum ChannelInterpretation
{
    /// <summary>
    /// JavaScript 字符串取值 “speakers”；属于 ChannelInterpretation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-channelinterpretation-speakers">Web Audio API 1.1: 1.5.1 AudioNode Creation</see>
    /// </remarks>
    [ESName("speakers")]
    Speakers = 0,

    /// <summary>
    /// JavaScript 字符串取值 “discrete”；属于 ChannelInterpretation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-channelinterpretation-discrete">Web Audio API 1.1: 1.5.1 AudioNode Creation</see>
    /// </remarks>
    [ESName("discrete")]
    Discrete = 1
}

/// <summary>
/// WebIDL enum ClientCapability。定义于 Web Authentication: An API for accessing Public Key Credentials - Level 3。
/// </summary>
/// <remarks>
/// <see href="https://www.w3.org/TR/webauthn-3/#enumdef-clientcapability">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.7 Client Capability Enumeration (enum ClientCapability)</see>
/// </remarks>
[String]
[ESName("ClientCapability")]
public enum ClientCapability
{
    /// <summary>
    /// JavaScript 字符串取值 “conditionalCreate”；属于 ClientCapability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-clientcapability-conditionalcreate">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.7 Client Capability Enumeration (enum ClientCapability)</see>
    /// </remarks>
    [ESName("conditionalCreate")]
    ConditionalCreate = 0,

    /// <summary>
    /// JavaScript 字符串取值 “conditionalGet”；属于 ClientCapability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-clientcapability-conditionalget">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.7 Client Capability Enumeration (enum ClientCapability)</see>
    /// </remarks>
    [ESName("conditionalGet")]
    ConditionalGet = 1,

    /// <summary>
    /// JavaScript 字符串取值 “hybridTransport”；属于 ClientCapability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-clientcapability-hybridtransport">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.7 Client Capability Enumeration (enum ClientCapability)</see>
    /// </remarks>
    [ESName("hybridTransport")]
    HybridTransport = 2,

    /// <summary>
    /// JavaScript 字符串取值 “passkeyPlatformAuthenticator”；属于 ClientCapability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-clientcapability-passkeyplatformauthenticator">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.7 Client Capability Enumeration (enum ClientCapability)</see>
    /// </remarks>
    [ESName("passkeyPlatformAuthenticator")]
    PasskeyPlatformAuthenticator = 3,

    /// <summary>
    /// JavaScript 字符串取值 “userVerifyingPlatformAuthenticator”；属于 ClientCapability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-clientcapability-userverifyingplatformauthenticator">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.7 Client Capability Enumeration (enum ClientCapability)</see>
    /// </remarks>
    [ESName("userVerifyingPlatformAuthenticator")]
    UserVerifyingPlatformAuthenticator = 4,

    /// <summary>
    /// JavaScript 字符串取值 “relatedOrigins”；属于 ClientCapability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-clientcapability-relatedorigins">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.7 Client Capability Enumeration (enum ClientCapability)</see>
    /// </remarks>
    [ESName("relatedOrigins")]
    RelatedOrigins = 5,

    /// <summary>
    /// JavaScript 字符串取值 “signalAllAcceptedCredentials”；属于 ClientCapability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-clientcapability-signalallacceptedcredentials">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.7 Client Capability Enumeration (enum ClientCapability)</see>
    /// </remarks>
    [ESName("signalAllAcceptedCredentials")]
    SignalAllAcceptedCredentials = 6,

    /// <summary>
    /// JavaScript 字符串取值 “signalCurrentUserDetails”；属于 ClientCapability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-clientcapability-signalcurrentuserdetails">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.7 Client Capability Enumeration (enum ClientCapability)</see>
    /// </remarks>
    [ESName("signalCurrentUserDetails")]
    SignalCurrentUserDetails = 7,

    /// <summary>
    /// JavaScript 字符串取值 “signalUnknownCredential”；属于 ClientCapability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-clientcapability-signalunknowncredential">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.7 Client Capability Enumeration (enum ClientCapability)</see>
    /// </remarks>
    [ESName("signalUnknownCredential")]
    SignalUnknownCredential = 8
}

/// <summary>
/// WebIDL enum ClientLifecycleState。定义于 Page Lifecycle。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/page-lifecycle/#enumdef-clientlifecyclestate">Page Lifecycle: 5.3.1 Client</see>
/// </remarks>
[String]
[ESName("ClientLifecycleState")]
public enum ClientLifecycleState
{
    /// <summary>
    /// JavaScript 字符串取值 “active”；属于 ClientLifecycleState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/page-lifecycle/#dom-clientlifecyclestate-active">Page Lifecycle: 5.3.1 Client</see>
    /// </remarks>
    [ESName("active")]
    Active = 0,

    /// <summary>
    /// JavaScript 字符串取值 “frozen”；属于 ClientLifecycleState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/page-lifecycle/#dom-clientlifecyclestate-frozen">Page Lifecycle: 5.3.1 Client</see>
    /// </remarks>
    [ESName("frozen")]
    Frozen = 1
}

/// <summary>
/// WebIDL enum ClientType。定义于 Service Workers Nightly。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/ServiceWorker/#enumdef-clienttype">Service Workers Nightly: 4.3 Clients</see>
/// </remarks>
[String]
[ESName("ClientType")]
public enum ClientType
{
    /// <summary>
    /// JavaScript 字符串取值 “window”；属于 ClientType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-clienttype-window">Service Workers Nightly: 4.3 Clients</see>
    /// </remarks>
    [ESName("window")]
    Window = 0,

    /// <summary>
    /// JavaScript 字符串取值 “worker”；属于 ClientType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-clienttype-worker">Service Workers Nightly: 4.3 Clients</see>
    /// </remarks>
    [ESName("worker")]
    Worker = 1,

    /// <summary>
    /// JavaScript 字符串取值 “sharedworker”；属于 ClientType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-clienttype-sharedworker">Service Workers Nightly: 4.3 Clients</see>
    /// </remarks>
    [ESName("sharedworker")]
    Sharedworker = 2,

    /// <summary>
    /// JavaScript 字符串取值 “all”；属于 ClientType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-clienttype-all">Service Workers Nightly: 4.3 Clients</see>
    /// </remarks>
    [ESName("all")]
    All = 3
}

/// <summary>
/// WebIDL enum CodecState。定义于 WebCodecs。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/#enumdef-codecstate">WebCodecs: 7.15 CodecState</see>
/// </remarks>
[String]
[ESName("CodecState")]
public enum CodecState
{
    /// <summary>
    /// JavaScript 字符串取值 “unconfigured”；属于 CodecState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-codecstate-unconfigured">WebCodecs: 7.15 CodecState</see>
    /// </remarks>
    [ESName("unconfigured")]
    Unconfigured = 0,

    /// <summary>
    /// JavaScript 字符串取值 “configured”；属于 CodecState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-codecstate-configured">WebCodecs: 7.15 CodecState</see>
    /// </remarks>
    [ESName("configured")]
    Configured = 1,

    /// <summary>
    /// JavaScript 字符串取值 “closed”；属于 CodecState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-codecstate-closed">WebCodecs: 7.15 CodecState</see>
    /// </remarks>
    [ESName("closed")]
    Closed = 2
}

/// <summary>
/// WebIDL enum ColorGamut。定义于 Media Capabilities。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/media-capabilities/#enumdef-colorgamut">Media Capabilities: 2.1.6 ColorGamut</see>
/// </remarks>
[String]
[ESName("ColorGamut")]
public enum ColorGamut
{
    /// <summary>
    /// JavaScript 字符串取值 “srgb”；属于 ColorGamut 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-capabilities/#dom-colorgamut-srgb">Media Capabilities: 2.1.6 ColorGamut</see>
    /// </remarks>
    [ESName("srgb")]
    Srgb = 0,

    /// <summary>
    /// JavaScript 字符串取值 “p3”；属于 ColorGamut 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-capabilities/#dom-colorgamut-p3">Media Capabilities: 2.1.6 ColorGamut</see>
    /// </remarks>
    [ESName("p3")]
    P3 = 1,

    /// <summary>
    /// JavaScript 字符串取值 “rec2020”；属于 ColorGamut 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-capabilities/#dom-colorgamut-rec2020">Media Capabilities: 2.1.6 ColorGamut</see>
    /// </remarks>
    [ESName("rec2020")]
    Rec2020 = 2
}

/// <summary>
/// WebIDL enum ColorSpaceConversion。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#colorspaceconversion">HTML Standard: 8.11.2 The ImageBitmap interface</see>
/// </remarks>
[String]
[ESName("ColorSpaceConversion")]
public enum ColorSpaceConversion
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 ColorSpaceConversion 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#dom-colorspaceconversion-none">HTML Standard: 8.11.2 The ImageBitmap interface</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “default”；属于 ColorSpaceConversion 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#dom-colorspaceconversion-default">HTML Standard: 8.11.2 The ImageBitmap interface</see>
    /// </remarks>
    [ESName("default")]
    Default = 1
}

/// <summary>
/// WebIDL enum CompositeOperation。定义于 Web Animations Module Level 1。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/web-animations-1/#enumdef-compositeoperation">Web Animations Module Level 1: 6.7 The CompositeOperation and CompositeOperationOrAuto enumerations</see>
/// </remarks>
[String]
[ESName("CompositeOperation")]
public enum CompositeOperation
{
    /// <summary>
    /// JavaScript 字符串取值 “replace”；属于 CompositeOperation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-compositeoperation-replace">Web Animations Module Level 1: 6.7 The CompositeOperation and CompositeOperationOrAuto enumerations</see>
    /// </remarks>
    [ESName("replace")]
    Replace = 0,

    /// <summary>
    /// JavaScript 字符串取值 “add”；属于 CompositeOperation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-compositeoperation-add">Web Animations Module Level 1: 6.7 The CompositeOperation and CompositeOperationOrAuto enumerations</see>
    /// </remarks>
    [ESName("add")]
    Add = 1,

    /// <summary>
    /// JavaScript 字符串取值 “accumulate”；属于 CompositeOperation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-compositeoperation-accumulate">Web Animations Module Level 1: 6.7 The CompositeOperation and CompositeOperationOrAuto enumerations</see>
    /// </remarks>
    [ESName("accumulate")]
    Accumulate = 2
}

/// <summary>
/// WebIDL enum CompositeOperationOrAuto。定义于 Web Animations Module Level 1。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/web-animations-1/#enumdef-compositeoperationorauto">Web Animations Module Level 1: 6.7 The CompositeOperation and CompositeOperationOrAuto enumerations</see>
/// </remarks>
[String]
[ESName("CompositeOperationOrAuto")]
public enum CompositeOperationOrAuto
{
    /// <summary>
    /// JavaScript 字符串取值 “replace”；属于 CompositeOperationOrAuto 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-compositeoperation-replace">Web Animations Module Level 1: 6.7 The CompositeOperation and CompositeOperationOrAuto enumerations</see>
    /// </remarks>
    [ESName("replace")]
    Replace = 0,

    /// <summary>
    /// JavaScript 字符串取值 “add”；属于 CompositeOperationOrAuto 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-compositeoperation-add">Web Animations Module Level 1: 6.7 The CompositeOperation and CompositeOperationOrAuto enumerations</see>
    /// </remarks>
    [ESName("add")]
    Add = 1,

    /// <summary>
    /// JavaScript 字符串取值 “accumulate”；属于 CompositeOperationOrAuto 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-compositeoperation-accumulate">Web Animations Module Level 1: 6.7 The CompositeOperation and CompositeOperationOrAuto enumerations</see>
    /// </remarks>
    [ESName("accumulate")]
    Accumulate = 2,

    /// <summary>
    /// JavaScript 字符串取值 “auto”；属于 CompositeOperationOrAuto 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-compositeoperationorauto-auto">Web Animations Module Level 1: 6.7 The CompositeOperation and CompositeOperationOrAuto enumerations</see>
    /// </remarks>
    [ESName("auto")]
    Auto = 3
}

/// <summary>
/// WebIDL enum CompressionFormat。定义于 Compression Standard。
/// </summary>
/// <remarks>
/// <see href="https://compression.spec.whatwg.org/#enumdef-compressionformat">Compression Standard: 4 Interface CompressionStream</see>
/// </remarks>
[String]
[ESName("CompressionFormat")]
public enum CompressionFormat
{
    /// <summary>
    /// JavaScript 字符串取值 “brotli”；属于 CompressionFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://compression.spec.whatwg.org/#dom-compressionformat-brotli">Compression Standard: 4 Interface CompressionStream</see>
    /// </remarks>
    [ESName("brotli")]
    Brotli = 0,

    /// <summary>
    /// JavaScript 字符串取值 “deflate”；属于 CompressionFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://compression.spec.whatwg.org/#dom-compressionformat-deflate">Compression Standard: 4 Interface CompressionStream</see>
    /// </remarks>
    [ESName("deflate")]
    Deflate = 1,

    /// <summary>
    /// JavaScript 字符串取值 “deflate-raw”；属于 CompressionFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://compression.spec.whatwg.org/#dom-compressionformat-deflate-raw">Compression Standard: 4 Interface CompressionStream</see>
    /// </remarks>
    [ESName("deflate-raw")]
    DeflateRaw = 2,

    /// <summary>
    /// JavaScript 字符串取值 “gzip”；属于 CompressionFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://compression.spec.whatwg.org/#dom-compressionformat-gzip">Compression Standard: 4 Interface CompressionStream</see>
    /// </remarks>
    [ESName("gzip")]
    Gzip = 3
}

/// <summary>
/// WebIDL enum ConnectionAllowlistDisposition。定义于 Connection Allowlists。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/connection-allowlists/#enumdef-connectionallowlistdisposition">Connection Allowlists: 3.3 Reporting</see>
/// </remarks>
[String]
[ESName("ConnectionAllowlistDisposition")]
public enum ConnectionAllowlistDisposition
{
    /// <summary>
    /// JavaScript 字符串取值 “enforce”；属于 ConnectionAllowlistDisposition 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/connection-allowlists/#dom-connectionallowlistdisposition-enforce">Connection Allowlists: 3.3 Reporting</see>
    /// </remarks>
    [ESName("enforce")]
    Enforce = 0,

    /// <summary>
    /// JavaScript 字符串取值 “report”；属于 ConnectionAllowlistDisposition 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/connection-allowlists/#dom-connectionallowlistdisposition-report">Connection Allowlists: 3.3 Reporting</see>
    /// </remarks>
    [ESName("report")]
    Report = 1
}

/// <summary>
/// WebIDL enum ConnectionType。定义于 Network Information API。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/netinfo/#dom-connectiontype">Network Information API: 4.2 ConnectionType enum</see>
/// </remarks>
[String]
[ESName("ConnectionType")]
public enum ConnectionType
{
    /// <summary>
    /// JavaScript 字符串取值 “bluetooth”；属于 ConnectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/netinfo/#dom-connectiontype-bluetooth">Network Information API: 4.1 Underlying connection technology</see>
    /// </remarks>
    [ESName("bluetooth")]
    Bluetooth = 0,

    /// <summary>
    /// JavaScript 字符串取值 “cellular”；属于 ConnectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/netinfo/#dom-connectiontype-cellular">Network Information API: 4.1 Underlying connection technology</see>
    /// </remarks>
    [ESName("cellular")]
    Cellular = 1,

    /// <summary>
    /// JavaScript 字符串取值 “ethernet”；属于 ConnectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/netinfo/#dom-connectiontype-ethernet">Network Information API: 4.1 Underlying connection technology</see>
    /// </remarks>
    [ESName("ethernet")]
    Ethernet = 2,

    /// <summary>
    /// JavaScript 字符串取值 “mixed”；属于 ConnectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/netinfo/#dom-connectiontype-mixed">Network Information API: 4.1 Underlying connection technology</see>
    /// </remarks>
    [ESName("mixed")]
    Mixed = 3,

    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 ConnectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/netinfo/#dom-connectiontype-none">Network Information API: 4.1 Underlying connection technology</see>
    /// </remarks>
    [ESName("none")]
    None = 4,

    /// <summary>
    /// JavaScript 字符串取值 “other”；属于 ConnectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/netinfo/#dom-connectiontype-other">Network Information API: 4.1 Underlying connection technology</see>
    /// </remarks>
    [ESName("other")]
    Other = 5,

    /// <summary>
    /// JavaScript 字符串取值 “unknown”；属于 ConnectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/netinfo/#dom-connectiontype-unknown">Network Information API: 4.1 Underlying connection technology</see>
    /// </remarks>
    [ESName("unknown")]
    Unknown = 6,

    /// <summary>
    /// JavaScript 字符串取值 “wifi”；属于 ConnectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/netinfo/#dom-connectiontype-wifi">Network Information API: 4.1 Underlying connection technology</see>
    /// </remarks>
    [ESName("wifi")]
    Wifi = 7,

    /// <summary>
    /// JavaScript 字符串取值 “wimax”；属于 ConnectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/netinfo/#dom-connectiontype-wimax">Network Information API: 4.1 Underlying connection technology</see>
    /// </remarks>
    [ESName("wimax")]
    Wimax = 8
}

/// <summary>
/// WebIDL enum ContactProperty。定义于 Contact Picker API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/contact-picker/#enumdef-contactproperty">Contact Picker API: 6.2 ContactProperty</see>
/// </remarks>
[String]
[ESName("ContactProperty")]
public enum ContactProperty
{
    /// <summary>
    /// JavaScript 字符串取值 “address”；属于 ContactProperty 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/contact-picker/#dom-contactproperty-address">Contact Picker API: 6.2 ContactProperty</see>
    /// </remarks>
    [ESName("address")]
    Address = 0,

    /// <summary>
    /// JavaScript 字符串取值 “email”；属于 ContactProperty 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/contact-picker/#dom-contactproperty-email">Contact Picker API: 6.2 ContactProperty</see>
    /// </remarks>
    [ESName("email")]
    Email = 1,

    /// <summary>
    /// JavaScript 字符串取值 “icon”；属于 ContactProperty 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/contact-picker/#dom-contactproperty-icon">Contact Picker API: 6.2 ContactProperty</see>
    /// </remarks>
    [ESName("icon")]
    Icon = 2,

    /// <summary>
    /// JavaScript 字符串取值 “name”；属于 ContactProperty 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/contact-picker/#dom-contactproperty-name">Contact Picker API: 6.2 ContactProperty</see>
    /// </remarks>
    [ESName("name")]
    Name = 3,

    /// <summary>
    /// JavaScript 字符串取值 “tel”；属于 ContactProperty 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/contact-picker/#dom-contactproperty-tel">Contact Picker API: 6.2 ContactProperty</see>
    /// </remarks>
    [ESName("tel")]
    Tel = 4
}

/// <summary>
/// WebIDL enum ContentCategory。定义于 Content Index。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/content-index/spec/#enumdef-contentcategory">Content Index: 5.3 ContentIndex</see>
/// </remarks>
[String]
[ESName("ContentCategory")]
public enum ContentCategory
{
    /// <summary>
    /// JavaScript 字符串取值 “”；属于 ContentCategory 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/content-index/spec/">Content Index: ContentCategory.</see>
    /// </remarks>
    [ESName("")]
    Empty = 0,

    /// <summary>
    /// JavaScript 字符串取值 “homepage”；属于 ContentCategory 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/content-index/spec/#dom-contentcategory-homepage">Content Index: 5.3 ContentIndex</see>
    /// </remarks>
    [ESName("homepage")]
    Homepage = 1,

    /// <summary>
    /// JavaScript 字符串取值 “article”；属于 ContentCategory 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/content-index/spec/#dom-contentcategory-article">Content Index: 5.3 ContentIndex</see>
    /// </remarks>
    [ESName("article")]
    Article = 2,

    /// <summary>
    /// JavaScript 字符串取值 “video”；属于 ContentCategory 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/content-index/spec/#dom-contentcategory-video">Content Index: 5.3 ContentIndex</see>
    /// </remarks>
    [ESName("video")]
    Video = 3,

    /// <summary>
    /// JavaScript 字符串取值 “audio”；属于 ContentCategory 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/content-index/spec/#dom-contentcategory-audio">Content Index: 5.3 ContentIndex</see>
    /// </remarks>
    [ESName("audio")]
    Audio = 4
}

/// <summary>
/// WebIDL enum CookieSameSite。定义于 Cookie Store API Standard。
/// </summary>
/// <remarks>
/// <see href="https://cookiestore.spec.whatwg.org/#enumdef-cookiesamesite">Cookie Store API Standard: 3 The CookieStore interface</see>
/// </remarks>
[String]
[ESName("CookieSameSite")]
public enum CookieSameSite
{
    /// <summary>
    /// JavaScript 字符串取值 “strict”；属于 CookieSameSite 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://cookiestore.spec.whatwg.org/#dom-cookiesamesite-strict">Cookie Store API Standard: 3 The CookieStore interface</see>
    /// </remarks>
    [ESName("strict")]
    Strict = 0,

    /// <summary>
    /// JavaScript 字符串取值 “lax”；属于 CookieSameSite 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://cookiestore.spec.whatwg.org/#dom-cookiesamesite-lax">Cookie Store API Standard: 3 The CookieStore interface</see>
    /// </remarks>
    [ESName("lax")]
    Lax = 1,

    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 CookieSameSite 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://cookiestore.spec.whatwg.org/#dom-cookiesamesite-none">Cookie Store API Standard: 3 The CookieStore interface</see>
    /// </remarks>
    [ESName("none")]
    None = 2
}

/// <summary>
/// WebIDL enum CorrectionType。定义于 Proofreader API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/proofreader-api/#enumdef-correctiontype">Proofreader API: 3 The proofreader API</see>
/// </remarks>
[String]
[ESName("CorrectionType")]
public enum CorrectionType
{
    /// <summary>
    /// JavaScript 字符串取值 “spelling”；属于 CorrectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/proofreader-api/#dom-correctiontype-spelling">Proofreader API: 3 The proofreader API</see>
    /// </remarks>
    [ESName("spelling")]
    Spelling = 0,

    /// <summary>
    /// JavaScript 字符串取值 “punctuation”；属于 CorrectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/proofreader-api/#dom-correctiontype-punctuation">Proofreader API: 3 The proofreader API</see>
    /// </remarks>
    [ESName("punctuation")]
    Punctuation = 1,

    /// <summary>
    /// JavaScript 字符串取值 “capitalization”；属于 CorrectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/proofreader-api/#dom-correctiontype-capitalization">Proofreader API: 3 The proofreader API</see>
    /// </remarks>
    [ESName("capitalization")]
    Capitalization = 2,

    /// <summary>
    /// JavaScript 字符串取值 “grammar”；属于 CorrectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/proofreader-api/#dom-correctiontype-grammar">Proofreader API: 3 The proofreader API</see>
    /// </remarks>
    [ESName("grammar")]
    Grammar = 3
}

/// <summary>
/// WebIDL enum CredentialMediationRequirement。定义于 Credential Management Level 1。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webappsec-credential-management/#enumdef-credentialmediationrequirement">Credential Management Level 1: 2.3.2 Mediation Requirements</see>
/// </remarks>
[String]
[ESName("CredentialMediationRequirement")]
public enum CredentialMediationRequirement
{
    /// <summary>
    /// JavaScript 字符串取值 “silent”；属于 CredentialMediationRequirement 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webappsec-credential-management/#dom-credentialmediationrequirement-silent">Credential Management Level 1: 2.3.2 Mediation Requirements</see>
    /// </remarks>
    [ESName("silent")]
    Silent = 0,

    /// <summary>
    /// JavaScript 字符串取值 “optional”；属于 CredentialMediationRequirement 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webappsec-credential-management/#dom-credentialmediationrequirement-optional">Credential Management Level 1: 2.3.2 Mediation Requirements</see>
    /// </remarks>
    [ESName("optional")]
    Optional = 1,

    /// <summary>
    /// JavaScript 字符串取值 “conditional”；属于 CredentialMediationRequirement 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webappsec-credential-management/#dom-credentialmediationrequirement-conditional">Credential Management Level 1: 2.3.2 Mediation Requirements</see>
    /// </remarks>
    [ESName("conditional")]
    Conditional = 2,

    /// <summary>
    /// JavaScript 字符串取值 “required”；属于 CredentialMediationRequirement 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webappsec-credential-management/#dom-credentialmediationrequirement-required">Credential Management Level 1: 2.3.2 Mediation Requirements</see>
    /// </remarks>
    [ESName("required")]
    Required = 3
}

/// <summary>
/// WebIDL enum CredentialUiMode。定义于 Credential Management Level 1。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webappsec-credential-management/#enumdef-credentialuimode">Credential Management Level 1: 2.3.3 UI Mode</see>
/// </remarks>
[String]
[ESName("CredentialUiMode")]
public enum CredentialUiMode
{
    /// <summary>
    /// JavaScript 字符串取值 “immediate”；属于 CredentialUiMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webappsec-credential-management/#dom-credentialuimode-immediate">Credential Management Level 1: 2.3.3 UI Mode</see>
    /// </remarks>
    [ESName("immediate")]
    Immediate = 0
}

/// <summary>
/// WebIDL enum CursorCaptureConstraint。定义于 Screen Capture。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-screen-share/#dom-cursorcaptureconstraint">Screen Capture: 5.4.16 CursorCaptureConstraint</see>
/// </remarks>
[String]
[ESName("CursorCaptureConstraint")]
public enum CursorCaptureConstraint
{
    /// <summary>
    /// JavaScript 字符串取值 “never”；属于 CursorCaptureConstraint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-CursorCaptureConstraint.never">Screen Capture: 5.4.16 CursorCaptureConstraint</see>
    /// </remarks>
    [ESName("never")]
    Never = 0,

    /// <summary>
    /// JavaScript 字符串取值 “always”；属于 CursorCaptureConstraint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-CursorCaptureConstraint.always">Screen Capture: 5.4.16 CursorCaptureConstraint</see>
    /// </remarks>
    [ESName("always")]
    Always = 1,

    /// <summary>
    /// JavaScript 字符串取值 “motion”；属于 CursorCaptureConstraint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-CursorCaptureConstraint.motion">Screen Capture: 5.4.16 CursorCaptureConstraint</see>
    /// </remarks>
    [ESName("motion")]
    Motion = 2
}

/// <summary>
/// WebIDL enum DOMParserSupportedType。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/dynamic-markup-insertion.html#domparsersupportedtype">HTML Standard: 8.5.1 The DOMParser interface</see>
/// </remarks>
[String]
[ESName("DOMParserSupportedType")]
public enum DOMParserSupportedType
{
    /// <summary>
    /// JavaScript 字符串取值 “text/html”；属于 DOMParserSupportedType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/dynamic-markup-insertion.html#dom-domparsersupportedtype-texthtml">HTML Standard: 8.5.1 The DOMParser interface</see>
    /// </remarks>
    [ESName("text/html")]
    TextHtml = 0,

    /// <summary>
    /// JavaScript 字符串取值 “text/xml”；属于 DOMParserSupportedType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: DOMParserSupportedType.text/xml</see>
    /// </remarks>
    [ESName("text/xml")]
    TextXml = 1,

    /// <summary>
    /// JavaScript 字符串取值 “application/xml”；属于 DOMParserSupportedType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: DOMParserSupportedType.application/xml</see>
    /// </remarks>
    [ESName("application/xml")]
    ApplicationXml = 2,

    /// <summary>
    /// JavaScript 字符串取值 “application/xhtml+xml”；属于 DOMParserSupportedType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: DOMParserSupportedType.application/xhtml+xml</see>
    /// </remarks>
    [ESName("application/xhtml\u002Bxml")]
    ApplicationXhtmlXml = 3,

    /// <summary>
    /// JavaScript 字符串取值 “image/svg+xml”；属于 DOMParserSupportedType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: DOMParserSupportedType.image/svg+xml</see>
    /// </remarks>
    [ESName("image/svg\u002Bxml")]
    ImageSvgXml = 4
}

/// <summary>
/// WebIDL enum DevicePostureType。定义于 Device Posture API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/device-posture/#dom-deviceposturetype">Device Posture API: 4 The DevicePosture interface</see>
/// </remarks>
[String]
[ESName("DevicePostureType")]
public enum DevicePostureType
{
    /// <summary>
    /// JavaScript 字符串取值 “continuous”；属于 DevicePostureType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/device-posture/#dom-deviceposturetype-continuous">Device Posture API: 4 The DevicePosture interface</see>
    /// </remarks>
    [ESName("continuous")]
    Continuous = 0,

    /// <summary>
    /// JavaScript 字符串取值 “folded”；属于 DevicePostureType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/device-posture/#dom-deviceposturetype-folded">Device Posture API: 4 The DevicePosture interface</see>
    /// </remarks>
    [ESName("folded")]
    Folded = 1
}

/// <summary>
/// WebIDL enum DigitalCredentialIssuanceProtocol。定义于 Digital Credentials。
/// </summary>
/// <remarks>
/// <see href="https://w3c-fedid.github.io/digital-credentials/#dom-digitalcredentialissuanceprotocol">Digital Credentials: 7.8.3 The DigitalCredentialIssuanceProtocol enumeration</see>
/// </remarks>
[String]
[ESName("DigitalCredentialIssuanceProtocol")]
public enum DigitalCredentialIssuanceProtocol
{
    /// <summary>
    /// JavaScript 字符串取值 “openid4vci-v1”；属于 DigitalCredentialIssuanceProtocol 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c-fedid.github.io/digital-credentials/#dom-digitalcredentialissuanceprotocol-openid4vci-v1">Digital Credentials: 5 Protocols</see>
    /// </remarks>
    [ESName("openid4vci-v1")]
    Openid4vciV1 = 0
}

/// <summary>
/// WebIDL enum DigitalCredentialPresentationProtocol。定义于 Digital Credentials。
/// </summary>
/// <remarks>
/// <see href="https://w3c-fedid.github.io/digital-credentials/#dom-digitalcredentialpresentationprotocol">Digital Credentials: 7.8.2 The DigitalCredentialPresentationProtocol enumeration</see>
/// </remarks>
[String]
[ESName("DigitalCredentialPresentationProtocol")]
public enum DigitalCredentialPresentationProtocol
{
    /// <summary>
    /// JavaScript 字符串取值 “openid4vp-v1-unsigned”；属于 DigitalCredentialPresentationProtocol 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c-fedid.github.io/digital-credentials/#dom-digitalcredentialpresentationprotocol-openid4vp-v1-unsigned">Digital Credentials: 5 Protocols</see>
    /// </remarks>
    [ESName("openid4vp-v1-unsigned")]
    Openid4vpV1Unsigned = 0,

    /// <summary>
    /// JavaScript 字符串取值 “openid4vp-v1-signed”；属于 DigitalCredentialPresentationProtocol 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c-fedid.github.io/digital-credentials/#dom-digitalcredentialpresentationprotocol-openid4vp-v1-signed">Digital Credentials: 5 Protocols</see>
    /// </remarks>
    [ESName("openid4vp-v1-signed")]
    Openid4vpV1Signed = 1,

    /// <summary>
    /// JavaScript 字符串取值 “openid4vp-v1-multisigned”；属于 DigitalCredentialPresentationProtocol 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c-fedid.github.io/digital-credentials/#dom-digitalcredentialpresentationprotocol-openid4vp-v1-multisigned">Digital Credentials: 5 Protocols</see>
    /// </remarks>
    [ESName("openid4vp-v1-multisigned")]
    Openid4vpV1Multisigned = 2,

    /// <summary>
    /// JavaScript 字符串取值 “org-iso-mdoc”；属于 DigitalCredentialPresentationProtocol 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c-fedid.github.io/digital-credentials/#dom-digitalcredentialpresentationprotocol-org-iso-mdoc">Digital Credentials: 5 Protocols</see>
    /// </remarks>
    [ESName("org-iso-mdoc")]
    OrgIsoMdoc = 3
}

/// <summary>
/// WebIDL enum DirectionSetting。定义于 WebVTT: The Web Video Text Tracks Format。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webvtt/#enumdef-directionsetting">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
/// </remarks>
[String]
[ESName("DirectionSetting")]
public enum DirectionSetting
{
    /// <summary>
    /// JavaScript 字符串取值 “”；属于 DirectionSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/">WebVTT: The Web Video Text Tracks Format: DirectionSetting.</see>
    /// </remarks>
    [ESName("")]
    Empty = 0,

    /// <summary>
    /// JavaScript 字符串取值 “rl”；属于 DirectionSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/#dom-directionsetting-rl">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
    /// </remarks>
    [ESName("rl")]
    Rl = 1,

    /// <summary>
    /// JavaScript 字符串取值 “lr”；属于 DirectionSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/#dom-directionsetting-lr">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
    /// </remarks>
    [ESName("lr")]
    Lr = 2
}

/// <summary>
/// WebIDL enum DisplayCaptureSurfaceType。定义于 Screen Capture。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-screen-share/#dom-displaycapturesurfacetype">Screen Capture: 5.4.15 DisplayCaptureSurfaceType</see>
/// </remarks>
[String]
[ESName("DisplayCaptureSurfaceType")]
public enum DisplayCaptureSurfaceType
{
    /// <summary>
    /// JavaScript 字符串取值 “monitor”；属于 DisplayCaptureSurfaceType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-DisplayCaptureSurfaceType.monitor">Screen Capture: 5.4.15 DisplayCaptureSurfaceType</see>
    /// </remarks>
    [ESName("monitor")]
    Monitor = 0,

    /// <summary>
    /// JavaScript 字符串取值 “window”；属于 DisplayCaptureSurfaceType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-DisplayCaptureSurfaceType.window">Screen Capture: 5.4.15 DisplayCaptureSurfaceType</see>
    /// </remarks>
    [ESName("window")]
    Window = 1,

    /// <summary>
    /// JavaScript 字符串取值 “browser”；属于 DisplayCaptureSurfaceType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-DisplayCaptureSurfaceType.browser">Screen Capture: 5.4.15 DisplayCaptureSurfaceType</see>
    /// </remarks>
    [ESName("browser")]
    Browser = 2
}

/// <summary>
/// WebIDL enum DistanceModelType。定义于 Web Audio API 1.1。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-audio-api/#enumdef-distancemodeltype">Web Audio API 1.1: 1.27 The PannerNode Interface</see>
/// </remarks>
[String]
[ESName("DistanceModelType")]
public enum DistanceModelType
{
    /// <summary>
    /// JavaScript 字符串取值 “linear”；属于 DistanceModelType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-distancemodeltype-linear">Web Audio API 1.1: 1.27 The PannerNode Interface</see>
    /// </remarks>
    [ESName("linear")]
    Linear = 0,

    /// <summary>
    /// JavaScript 字符串取值 “inverse”；属于 DistanceModelType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-distancemodeltype-inverse">Web Audio API 1.1: 1.27 The PannerNode Interface</see>
    /// </remarks>
    [ESName("inverse")]
    Inverse = 1,

    /// <summary>
    /// JavaScript 字符串取值 “exponential”；属于 DistanceModelType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-distancemodeltype-exponential">Web Audio API 1.1: 1.27 The PannerNode Interface</see>
    /// </remarks>
    [ESName("exponential")]
    Exponential = 2
}

/// <summary>
/// WebIDL enum DocumentReadyState。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/dom.html#documentreadystate">HTML Standard: 3.1.1 The Document object</see>
/// </remarks>
[String]
[ESName("DocumentReadyState")]
public enum DocumentReadyState
{
    /// <summary>
    /// JavaScript 字符串取值 “loading”；属于 DocumentReadyState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: DocumentReadyState.loading</see>
    /// </remarks>
    [ESName("loading")]
    Loading = 0,

    /// <summary>
    /// JavaScript 字符串取值 “interactive”；属于 DocumentReadyState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: DocumentReadyState.interactive</see>
    /// </remarks>
    [ESName("interactive")]
    Interactive = 1,

    /// <summary>
    /// JavaScript 字符串取值 “complete”；属于 DocumentReadyState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: DocumentReadyState.complete</see>
    /// </remarks>
    [ESName("complete")]
    Complete = 2
}

/// <summary>
/// WebIDL enum DocumentVisibilityState。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/dom.html#documentvisibilitystate">HTML Standard: 3.1.1 The Document object</see>
/// </remarks>
[String]
[ESName("DocumentVisibilityState")]
public enum DocumentVisibilityState
{
    /// <summary>
    /// JavaScript 字符串取值 “visible”；属于 DocumentVisibilityState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: DocumentVisibilityState.visible</see>
    /// </remarks>
    [ESName("visible")]
    Visible = 0,

    /// <summary>
    /// JavaScript 字符串取值 “hidden”；属于 DocumentVisibilityState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: DocumentVisibilityState.hidden</see>
    /// </remarks>
    [ESName("hidden")]
    Hidden = 1
}

/// <summary>
/// WebIDL enum EchoCancellationModeEnum。定义于 Media Capture and Streams。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-main/#dom-echocancellationmodeenum">Media Capture and Streams: 4.3.9 Constrainable Properties</see>
/// </remarks>
[String]
[ESName("EchoCancellationModeEnum")]
public enum EchoCancellationModeEnum
{
    /// <summary>
    /// JavaScript 字符串取值 “all”；属于 EchoCancellationModeEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-main/#dom-echocancellationmodeenum-all">Media Capture and Streams: 4.3.9 Constrainable Properties</see>
    /// </remarks>
    [ESName("all")]
    All = 0,

    /// <summary>
    /// JavaScript 字符串取值 “remote-only”；属于 EchoCancellationModeEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-main/#dom-echocancellationmodeenum-remote-only">Media Capture and Streams: 4.3.9 Constrainable Properties</see>
    /// </remarks>
    [ESName("remote-only")]
    RemoteOnly = 1
}

/// <summary>
/// WebIDL enum EffectiveConnectionType。定义于 Network Information API。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/netinfo/#dom-effectiveconnectiontype">Network Information API: 4.4 EffectiveConnectionType enum</see>
/// </remarks>
[String]
[ESName("EffectiveConnectionType")]
public enum EffectiveConnectionType
{
    /// <summary>
    /// JavaScript 字符串取值 “2g”；属于 EffectiveConnectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/netinfo/#dom-effectiveconnectiontype-2g">Network Information API: 4.3 Effective connection types</see>
    /// </remarks>
    [ESName("2g")]
    _2g = 0,

    /// <summary>
    /// JavaScript 字符串取值 “3g”；属于 EffectiveConnectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/netinfo/#dom-effectiveconnectiontype-3g">Network Information API: 4.3 Effective connection types</see>
    /// </remarks>
    [ESName("3g")]
    _3g = 1,

    /// <summary>
    /// JavaScript 字符串取值 “4g”；属于 EffectiveConnectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/netinfo/#dom-effectiveconnectiontype-4g">Network Information API: 4.3 Effective connection types</see>
    /// </remarks>
    [ESName("4g")]
    _4g = 2,

    /// <summary>
    /// JavaScript 字符串取值 “slow-2g”；属于 EffectiveConnectionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/netinfo/#dom-effectiveconnectiontype-slow-2g">Network Information API: 4.3 Effective connection types</see>
    /// </remarks>
    [ESName("slow-2g")]
    Slow2g = 3
}

/// <summary>
/// WebIDL enum EncodedAudioChunkType。定义于 WebCodecs。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/#enumdef-encodedaudiochunktype">WebCodecs: 8.1 EncodedAudioChunk Interface</see>
/// </remarks>
[String]
[ESName("EncodedAudioChunkType")]
public enum EncodedAudioChunkType
{
    /// <summary>
    /// JavaScript 字符串取值 “key”；属于 EncodedAudioChunkType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-encodedaudiochunktype-key">WebCodecs: 8.1 EncodedAudioChunk Interface</see>
    /// </remarks>
    [ESName("key")]
    Key = 0,

    /// <summary>
    /// JavaScript 字符串取值 “delta”；属于 EncodedAudioChunkType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-encodedaudiochunktype-delta">WebCodecs: 8.1 EncodedAudioChunk Interface</see>
    /// </remarks>
    [ESName("delta")]
    Delta = 1
}

/// <summary>
/// WebIDL enum EncodedVideoChunkType。定义于 WebCodecs。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/#enumdef-encodedvideochunktype">WebCodecs: 8.2 EncodedVideoChunk Interface</see>
/// </remarks>
[String]
[ESName("EncodedVideoChunkType")]
public enum EncodedVideoChunkType
{
    /// <summary>
    /// JavaScript 字符串取值 “key”；属于 EncodedVideoChunkType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-encodedvideochunktype-key">WebCodecs: 8.2 EncodedVideoChunk Interface</see>
    /// </remarks>
    [ESName("key")]
    Key = 0,

    /// <summary>
    /// JavaScript 字符串取值 “delta”；属于 EncodedVideoChunkType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-encodedvideochunktype-delta">WebCodecs: 8.2 EncodedVideoChunk Interface</see>
    /// </remarks>
    [ESName("delta")]
    Delta = 1
}

/// <summary>
/// WebIDL enum EndOfStreamError。定义于 Media Source Extensions™。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/media-source/#dom-endofstreamerror">Media Source Extensions™: 3 MediaSource interface</see>
/// </remarks>
[String]
[ESName("EndOfStreamError")]
public enum EndOfStreamError
{
    /// <summary>
    /// JavaScript 字符串取值 “network”；属于 EndOfStreamError 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-source/#dom-endofstreamerror-network">Media Source Extensions™: 3 MediaSource interface</see>
    /// </remarks>
    [ESName("network")]
    Network = 0,

    /// <summary>
    /// JavaScript 字符串取值 “decode”；属于 EndOfStreamError 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-source/#dom-endofstreamerror-decode">Media Source Extensions™: 3 MediaSource interface</see>
    /// </remarks>
    [ESName("decode")]
    Decode = 1
}

/// <summary>
/// WebIDL enum EndingType。定义于 File API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/FileAPI/#enumdef-endingtype">File API: 3 The Blob Interface and Binary Data</see>
/// </remarks>
[String]
[ESName("EndingType")]
public enum EndingType
{
    /// <summary>
    /// JavaScript 字符串取值 “transparent”；属于 EndingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/FileAPI/#dom-endingtype-transparent">File API: 3 The Blob Interface and Binary Data</see>
    /// </remarks>
    [ESName("transparent")]
    Transparent = 0,

    /// <summary>
    /// JavaScript 字符串取值 “native”；属于 EndingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/FileAPI/#dom-endingtype-native">File API: 3 The Blob Interface and Binary Data</see>
    /// </remarks>
    [ESName("native")]
    Native = 1
}

/// <summary>
/// WebIDL enum ExecutionWorld。定义于 Web Extensions。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webextensions/specification/#enumdef-executionworld">Web Extensions: 13.2.13 ExecutionWorld enum</see>
/// </remarks>
[String]
[ESName("ExecutionWorld")]
public enum ExecutionWorld
{
    /// <summary>
    /// JavaScript 字符串取值 “ISOLATED”；属于 ExecutionWorld 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webextensions/specification/#dom-executionworld-isolated">Web Extensions: 13.2.13 ExecutionWorld enum</see>
    /// </remarks>
    [ESName("ISOLATED")]
    ISOLATED = 0,

    /// <summary>
    /// JavaScript 字符串取值 “MAIN”；属于 ExecutionWorld 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webextensions/specification/#dom-executionworld-main">Web Extensions: 13.2.13 ExecutionWorld enum</see>
    /// </remarks>
    [ESName("MAIN")]
    MAIN = 1
}

/// <summary>
/// WebIDL enum FenceReportingDestination。定义于 Fenced Frame。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/fenced-frame/#enumdef-fencereportingdestination">Fenced Frame: 2.4 The Fence interface</see>
/// </remarks>
[String]
[ESName("FenceReportingDestination")]
public enum FenceReportingDestination
{
    /// <summary>
    /// JavaScript 字符串取值 “buyer”；属于 FenceReportingDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/fenced-frame/#dom-fencereportingdestination-buyer">Fenced Frame: 2.4 The Fence interface</see>
    /// </remarks>
    [ESName("buyer")]
    Buyer = 0,

    /// <summary>
    /// JavaScript 字符串取值 “seller”；属于 FenceReportingDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/fenced-frame/#dom-fencereportingdestination-seller">Fenced Frame: 2.4 The Fence interface</see>
    /// </remarks>
    [ESName("seller")]
    Seller = 1,

    /// <summary>
    /// JavaScript 字符串取值 “component-seller”；属于 FenceReportingDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/fenced-frame/#dom-fencereportingdestination-component-seller">Fenced Frame: 2.4 The Fence interface</see>
    /// </remarks>
    [ESName("component-seller")]
    ComponentSeller = 2,

    /// <summary>
    /// JavaScript 字符串取值 “direct-seller”；属于 FenceReportingDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/fenced-frame/#dom-fencereportingdestination-direct-seller">Fenced Frame: 2.4 The Fence interface</see>
    /// </remarks>
    [ESName("direct-seller")]
    DirectSeller = 3,

    /// <summary>
    /// JavaScript 字符串取值 “shared-storage-select-url”；属于 FenceReportingDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/fenced-frame/#dom-fencereportingdestination-shared-storage-select-url">Fenced Frame: 2.4 The Fence interface</see>
    /// </remarks>
    [ESName("shared-storage-select-url")]
    SharedStorageSelectUrl = 4
}

/// <summary>
/// WebIDL enum FileSystemHandleKind。定义于 File System Standard。
/// </summary>
/// <remarks>
/// <see href="https://fs.spec.whatwg.org/#enumdef-filesystemhandlekind">File System Standard: 2.2 The FileSystemHandle interface</see>
/// </remarks>
[String]
[ESName("FileSystemHandleKind")]
public enum FileSystemHandleKind
{
    /// <summary>
    /// JavaScript 字符串取值 “file”；属于 FileSystemHandleKind 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fs.spec.whatwg.org/#dom-filesystemhandlekind-file">File System Standard: 2.2 The FileSystemHandle interface</see>
    /// </remarks>
    [ESName("file")]
    File = 0,

    /// <summary>
    /// JavaScript 字符串取值 “directory”；属于 FileSystemHandleKind 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fs.spec.whatwg.org/#dom-filesystemhandlekind-directory">File System Standard: 2.2 The FileSystemHandle interface</see>
    /// </remarks>
    [ESName("directory")]
    Directory = 1
}

/// <summary>
/// WebIDL enum FileSystemPermissionMode。定义于 File System Access。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/file-system-access/#enumdef-filesystempermissionmode">File System Access: 2.2 Permissions</see>
/// </remarks>
[String]
[ESName("FileSystemPermissionMode")]
public enum FileSystemPermissionMode
{
    /// <summary>
    /// JavaScript 字符串取值 “read”；属于 FileSystemPermissionMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/file-system-access/#dom-filesystempermissionmode-read">File System Access: 2.2 Permissions</see>
    /// </remarks>
    /// <example>
    /// <code>status = await handle.queryPermission({ mode : &quot;read&quot; })</code>
    /// </example>
    [ESName("read")]
    Read = 0,

    /// <summary>
    /// JavaScript 字符串取值 “readwrite”；属于 FileSystemPermissionMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/file-system-access/#dom-filesystempermissionmode-readwrite">File System Access: 2.2 Permissions</see>
    /// </remarks>
    /// <example>
    /// <code>status = await handle.queryPermission({ mode : &quot;readwrite&quot; })</code>
    /// </example>
    [ESName("readwrite")]
    Readwrite = 1
}

/// <summary>
/// WebIDL enum FillLightMode。定义于 MediaStream Image Capture。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-image/#enumdef-filllightmode">MediaStream Image Capture: 8 FillLightMode</see>
/// </remarks>
[String]
[ESName("FillLightMode")]
public enum FillLightMode
{
    /// <summary>
    /// JavaScript 字符串取值 “auto”；属于 FillLightMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-image/#dom-filllightmode-auto">MediaStream Image Capture: 8.1 Values</see>
    /// </remarks>
    [ESName("auto")]
    Auto = 0,

    /// <summary>
    /// JavaScript 字符串取值 “off”；属于 FillLightMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-image/#dom-filllightmode-off">MediaStream Image Capture: 8.1 Values</see>
    /// </remarks>
    [ESName("off")]
    Off = 1,

    /// <summary>
    /// JavaScript 字符串取值 “flash”；属于 FillLightMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-image/#dom-filllightmode-flash">MediaStream Image Capture: 8.1 Values</see>
    /// </remarks>
    [ESName("flash")]
    Flash = 2
}

/// <summary>
/// WebIDL enum FillMode。定义于 Web Animations Module Level 1。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/web-animations-1/#enumdef-fillmode">Web Animations Module Level 1: 6.5.2 The FillMode enumeration</see>
/// </remarks>
[String]
[ESName("FillMode")]
public enum FillMode
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 FillMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-fillmode-none">Web Animations Module Level 1: 6.5.2 The FillMode enumeration</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “forwards”；属于 FillMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-fillmode-forwards">Web Animations Module Level 1: 6.5.2 The FillMode enumeration</see>
    /// </remarks>
    [ESName("forwards")]
    Forwards = 1,

    /// <summary>
    /// JavaScript 字符串取值 “backwards”；属于 FillMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-fillmode-backwards">Web Animations Module Level 1: 6.5.2 The FillMode enumeration</see>
    /// </remarks>
    [ESName("backwards")]
    Backwards = 2,

    /// <summary>
    /// JavaScript 字符串取值 “both”；属于 FillMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-fillmode-both">Web Animations Module Level 1: 6.5.2 The FillMode enumeration</see>
    /// </remarks>
    [ESName("both")]
    Both = 3,

    /// <summary>
    /// JavaScript 字符串取值 “auto”；属于 FillMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-fillmode-auto">Web Animations Module Level 1: 6.5.2 The FillMode enumeration</see>
    /// </remarks>
    [ESName("auto")]
    Auto = 4
}

/// <summary>
/// WebIDL enum FlowControlType。定义于 WebSerial Standard。
/// </summary>
/// <remarks>
/// <see href="https://serial.spec.whatwg.org/#enumdef-flowcontroltype">WebSerial Standard: 4.4.1.2 FlowControlType enum</see>
/// </remarks>
[String]
[ESName("FlowControlType")]
public enum FlowControlType
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 FlowControlType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://serial.spec.whatwg.org/#dom-flowcontroltype-none">WebSerial Standard: 4.4.1.2 FlowControlType enum</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “hardware”；属于 FlowControlType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://serial.spec.whatwg.org/#dom-flowcontroltype-hardware">WebSerial Standard: 4.4.1.2 FlowControlType enum</see>
    /// </remarks>
    [ESName("hardware")]
    Hardware = 1
}

/// <summary>
/// WebIDL enum FocusableAreaSearchMode。定义于 CSS Spatial Navigation Module Level 1。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/css-spatial-nav-1/#enumdef-focusableareasearchmode">CSS Spatial Navigation Module Level 1: 5.2 Low level APIs</see>
/// </remarks>
[String]
[ESName("FocusableAreaSearchMode")]
public enum FocusableAreaSearchMode
{
    /// <summary>
    /// JavaScript 字符串取值 “visible”；属于 FocusableAreaSearchMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/css-spatial-nav-1/#dom-focusableareasearchmode-visible">CSS Spatial Navigation Module Level 1: 5.2 Low level APIs</see>
    /// </remarks>
    [ESName("visible")]
    Visible = 0,

    /// <summary>
    /// JavaScript 字符串取值 “all”；属于 FocusableAreaSearchMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/css-spatial-nav-1/#dom-focusableareasearchmode-all">CSS Spatial Navigation Module Level 1: 5.2 Low level APIs</see>
    /// </remarks>
    [ESName("all")]
    All = 1
}

/// <summary>
/// WebIDL enum FontFaceLoadStatus。定义于 CSS Font Loading Module Level 3。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/css-font-loading-3/#enumdef-fontfaceloadstatus">CSS Font Loading Module Level 3: 2 The FontFace Interface</see>
/// </remarks>
[String]
[ESName("FontFaceLoadStatus")]
public enum FontFaceLoadStatus
{
    /// <summary>
    /// JavaScript 字符串取值 “unloaded”；属于 FontFaceLoadStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/css-font-loading-3/#dom-fontfaceloadstatus-unloaded">CSS Font Loading Module Level 3: 2 The FontFace Interface</see>
    /// </remarks>
    [ESName("unloaded")]
    Unloaded = 0,

    /// <summary>
    /// JavaScript 字符串取值 “loading”；属于 FontFaceLoadStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/css-font-loading-3/#dom-fontfaceloadstatus-loading">CSS Font Loading Module Level 3: 2 The FontFace Interface</see>
    /// </remarks>
    [ESName("loading")]
    Loading = 1,

    /// <summary>
    /// JavaScript 字符串取值 “loaded”；属于 FontFaceLoadStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/css-font-loading-3/#dom-fontfaceloadstatus-loaded">CSS Font Loading Module Level 3: 2 The FontFace Interface</see>
    /// </remarks>
    [ESName("loaded")]
    Loaded = 2,

    /// <summary>
    /// JavaScript 字符串取值 “error”；属于 FontFaceLoadStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/css-font-loading-3/#dom-fontfaceloadstatus-error">CSS Font Loading Module Level 3: 2 The FontFace Interface</see>
    /// </remarks>
    [ESName("error")]
    Error = 3
}

/// <summary>
/// WebIDL enum FontFaceSetLoadStatus。定义于 CSS Font Loading Module Level 3。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/css-font-loading-3/#enumdef-fontfacesetloadstatus">CSS Font Loading Module Level 3: 3 The FontFaceSet Interface</see>
/// </remarks>
[String]
[ESName("FontFaceSetLoadStatus")]
public enum FontFaceSetLoadStatus
{
    /// <summary>
    /// JavaScript 字符串取值 “loading”；属于 FontFaceSetLoadStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/css-font-loading-3/#dom-fontfacesetloadstatus-loading">CSS Font Loading Module Level 3: 3 The FontFaceSet Interface</see>
    /// </remarks>
    [ESName("loading")]
    Loading = 0,

    /// <summary>
    /// JavaScript 字符串取值 “loaded”；属于 FontFaceSetLoadStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/css-font-loading-3/#dom-fontfacesetloadstatus-loaded">CSS Font Loading Module Level 3: 3 The FontFaceSet Interface</see>
    /// </remarks>
    [ESName("loaded")]
    Loaded = 1
}

/// <summary>
/// WebIDL enum FrameType。定义于 Service Workers Nightly。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/ServiceWorker/#enumdef-frametype">Service Workers Nightly: 4.2 Client</see>
/// </remarks>
[String]
[ESName("FrameType")]
public enum FrameType
{
    /// <summary>
    /// JavaScript 字符串取值 “auxiliary”；属于 FrameType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-frametype-auxiliary">Service Workers Nightly: 4.2 Client</see>
    /// </remarks>
    [ESName("auxiliary")]
    Auxiliary = 0,

    /// <summary>
    /// JavaScript 字符串取值 “top-level”；属于 FrameType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-frametype-top-level">Service Workers Nightly: 4.2 Client</see>
    /// </remarks>
    [ESName("top-level")]
    TopLevel = 1,

    /// <summary>
    /// JavaScript 字符串取值 “nested”；属于 FrameType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-frametype-nested">Service Workers Nightly: 4.2 Client</see>
    /// </remarks>
    [ESName("nested")]
    Nested = 2,

    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 FrameType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-frametype-none">Service Workers Nightly: 4.2 Client</see>
    /// </remarks>
    [ESName("none")]
    None = 3
}

/// <summary>
/// WebIDL enum FullscreenKeyboardLock。定义于 Fullscreen API Standard。
/// </summary>
/// <remarks>
/// <see href="https://fullscreen.spec.whatwg.org/#enumdef-fullscreenkeyboardlock">Fullscreen API Standard: 3 API</see>
/// </remarks>
[String]
[ESName("FullscreenKeyboardLock")]
public enum FullscreenKeyboardLock
{
    /// <summary>
    /// JavaScript 字符串取值 “browser”；属于 FullscreenKeyboardLock 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fullscreen.spec.whatwg.org/#dom-fullscreenkeyboardlock-browser">Fullscreen API Standard: 3 API</see>
    /// </remarks>
    [ESName("browser")]
    Browser = 0,

    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 FullscreenKeyboardLock 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fullscreen.spec.whatwg.org/#dom-fullscreenkeyboardlock-none">Fullscreen API Standard: 3 API</see>
    /// </remarks>
    [ESName("none")]
    None = 1
}

/// <summary>
/// WebIDL enum FullscreenNavigationUI。定义于 Fullscreen API Standard。
/// </summary>
/// <remarks>
/// <see href="https://fullscreen.spec.whatwg.org/#enumdef-fullscreennavigationui">Fullscreen API Standard: 3 API</see>
/// </remarks>
[String]
[ESName("FullscreenNavigationUI")]
public enum FullscreenNavigationUI
{
    /// <summary>
    /// JavaScript 字符串取值 “auto”；属于 FullscreenNavigationUI 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fullscreen.spec.whatwg.org/#dom-fullscreennavigationui-auto">Fullscreen API Standard: 3 API</see>
    /// </remarks>
    [ESName("auto")]
    Auto = 0,

    /// <summary>
    /// JavaScript 字符串取值 “show”；属于 FullscreenNavigationUI 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fullscreen.spec.whatwg.org/#dom-fullscreennavigationui-show">Fullscreen API Standard: 3 API</see>
    /// </remarks>
    [ESName("show")]
    Show = 1,

    /// <summary>
    /// JavaScript 字符串取值 “hide”；属于 FullscreenNavigationUI 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fullscreen.spec.whatwg.org/#dom-fullscreennavigationui-hide">Fullscreen API Standard: 3 API</see>
    /// </remarks>
    [ESName("hide")]
    Hide = 2
}

/// <summary>
/// WebIDL enum GamepadHapticEffectType。定义于 Gamepad。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/gamepad/#dom-gamepadhapticeffecttype">Gamepad: 10. GamepadHapticEffectType Enum</see>
/// </remarks>
[String]
[ESName("GamepadHapticEffectType")]
public enum GamepadHapticEffectType
{
    /// <summary>
    /// JavaScript 字符串取值 “dual-rumble”；属于 GamepadHapticEffectType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/gamepad/#dom-gamepadhapticeffecttype-dual-rumble">Gamepad: 10. GamepadHapticEffectType Enum</see>
    /// </remarks>
    [ESName("dual-rumble")]
    DualRumble = 0,

    /// <summary>
    /// JavaScript 字符串取值 “trigger-rumble”；属于 GamepadHapticEffectType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/gamepad/#dom-gamepadhapticeffecttype-trigger-rumble">Gamepad: 10. GamepadHapticEffectType Enum</see>
    /// </remarks>
    [ESName("trigger-rumble")]
    TriggerRumble = 1
}

/// <summary>
/// WebIDL enum GamepadHapticsResult。定义于 Gamepad。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/gamepad/#dom-gamepadhapticsresult">Gamepad: 9 GamepadHapticsResult Enum</see>
/// </remarks>
[String]
[ESName("GamepadHapticsResult")]
public enum GamepadHapticsResult
{
    /// <summary>
    /// JavaScript 字符串取值 “complete”；属于 GamepadHapticsResult 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/gamepad/#dom-gamepadhapticsresult-complete">Gamepad: 9 GamepadHapticsResult Enum</see>
    /// </remarks>
    [ESName("complete")]
    Complete = 0,

    /// <summary>
    /// JavaScript 字符串取值 “preempted”；属于 GamepadHapticsResult 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/gamepad/#dom-gamepadhapticsresult-preempted">Gamepad: 9 GamepadHapticsResult Enum</see>
    /// </remarks>
    [ESName("preempted")]
    Preempted = 1
}

/// <summary>
/// WebIDL enum GamepadMappingType。定义于 Gamepad。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/gamepad/#dom-gamepadmappingtype">Gamepad: 7 GamepadMappingType Enum</see>
/// </remarks>
[String]
[ESName("GamepadMappingType")]
public enum GamepadMappingType
{
    /// <summary>
    /// JavaScript 字符串取值 “”；属于 GamepadMappingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/gamepad/">Gamepad: GamepadMappingType.</see>
    /// </remarks>
    [ESName("")]
    Empty = 0,

    /// <summary>
    /// JavaScript 字符串取值 “standard”；属于 GamepadMappingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/gamepad/#dom-gamepadmappingtype-standard">Gamepad: 7 GamepadMappingType Enum</see>
    /// </remarks>
    [ESName("standard")]
    Standard = 1,

    /// <summary>
    /// JavaScript 字符串取值 “xr-standard”；属于 GamepadMappingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/gamepad/#dom-gamepadmappingtype-xr-standard">Gamepad: 7 GamepadMappingType Enum</see>
    /// </remarks>
    [ESName("xr-standard")]
    XrStandard = 2
}

/// <summary>
/// WebIDL enum GetUserMediaSemantics。定义于 Media Capture and Streams Extensions。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-extensions/#dom-getusermediasemantics">Media Capture and Streams Extensions: 4.5 GetUserMediaSemantics enum</see>
/// </remarks>
[String]
[ESName("GetUserMediaSemantics")]
public enum GetUserMediaSemantics
{
    /// <summary>
    /// JavaScript 字符串取值 “browser-chooses”；属于 GetUserMediaSemantics 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-extensions/#dom-getusermediasemantics-browser-chooses">Media Capture and Streams Extensions: 4.5 GetUserMediaSemantics enum</see>
    /// </remarks>
    [ESName("browser-chooses")]
    BrowserChooses = 0,

    /// <summary>
    /// JavaScript 字符串取值 “user-chooses”；属于 GetUserMediaSemantics 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-extensions/#dom-getusermediasemantics-user-chooses">Media Capture and Streams Extensions: 4.5 GetUserMediaSemantics enum</see>
    /// </remarks>
    [ESName("user-chooses")]
    UserChooses = 1
}

/// <summary>
/// WebIDL enum GyroscopeLocalCoordinateSystem。定义于 Gyroscope。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/gyroscope/#enumdef-gyroscopelocalcoordinatesystem">Gyroscope: 7.1 The Gyroscope Interface</see>
/// </remarks>
[String]
[ESName("GyroscopeLocalCoordinateSystem")]
public enum GyroscopeLocalCoordinateSystem
{
    /// <summary>
    /// JavaScript 字符串取值 “device”；属于 GyroscopeLocalCoordinateSystem 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/gyroscope/#dom-gyroscopelocalcoordinatesystem-device">Gyroscope: 7.1 The Gyroscope Interface</see>
    /// </remarks>
    [ESName("device")]
    Device = 0,

    /// <summary>
    /// JavaScript 字符串取值 “screen”；属于 GyroscopeLocalCoordinateSystem 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/gyroscope/#dom-gyroscopelocalcoordinatesystem-screen">Gyroscope: 7.1 The Gyroscope Interface</see>
    /// </remarks>
    [ESName("screen")]
    Screen = 1
}

/// <summary>
/// WebIDL enum HIDUnitSystem。定义于 WebHID Standard。
/// </summary>
/// <remarks>
/// <see href="https://hid.spec.whatwg.org/#dom-hidunitsystem">WebHID Standard: 13. HIDUnitSystem enum</see>
/// </remarks>
[String]
[ESName("HIDUnitSystem")]
public enum HIDUnitSystem
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 HIDUnitSystem 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://hid.spec.whatwg.org/#dom-hidunitsystem-none">WebHID Standard: 13. HIDUnitSystem enum</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “si-linear”；属于 HIDUnitSystem 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://hid.spec.whatwg.org/#dom-hidunitsystem-si-linear">WebHID Standard: 13. HIDUnitSystem enum</see>
    /// </remarks>
    [ESName("si-linear")]
    SiLinear = 1,

    /// <summary>
    /// JavaScript 字符串取值 “si-rotation”；属于 HIDUnitSystem 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://hid.spec.whatwg.org/#dom-hidunitsystem-si-rotation">WebHID Standard: 13. HIDUnitSystem enum</see>
    /// </remarks>
    [ESName("si-rotation")]
    SiRotation = 2,

    /// <summary>
    /// JavaScript 字符串取值 “english-linear”；属于 HIDUnitSystem 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://hid.spec.whatwg.org/#dom-hidunitsystem-english-linear">WebHID Standard: 13. HIDUnitSystem enum</see>
    /// </remarks>
    [ESName("english-linear")]
    EnglishLinear = 3,

    /// <summary>
    /// JavaScript 字符串取值 “english-rotation”；属于 HIDUnitSystem 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://hid.spec.whatwg.org/#dom-hidunitsystem-english-rotation">WebHID Standard: 13. HIDUnitSystem enum</see>
    /// </remarks>
    [ESName("english-rotation")]
    EnglishRotation = 4,

    /// <summary>
    /// JavaScript 字符串取值 “vendor-defined”；属于 HIDUnitSystem 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://hid.spec.whatwg.org/#dom-hidunitsystem-vendor-defined">WebHID Standard: 13. HIDUnitSystem enum</see>
    /// </remarks>
    [ESName("vendor-defined")]
    VendorDefined = 5,

    /// <summary>
    /// JavaScript 字符串取值 “reserved”；属于 HIDUnitSystem 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://hid.spec.whatwg.org/#dom-hidunitsystem-reserved">WebHID Standard: 13. HIDUnitSystem enum</see>
    /// </remarks>
    [ESName("reserved")]
    Reserved = 6
}

/// <summary>
/// WebIDL enum HandwritingInputType。定义于 Handwriting Recognition API。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/handwriting-recognition/#enumdef-handwritinginputtype">Handwriting Recognition API: 3 Feature Query</see>
/// </remarks>
[String]
[ESName("HandwritingInputType")]
public enum HandwritingInputType
{
    /// <summary>
    /// JavaScript 字符串取值 “mouse”；属于 HandwritingInputType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/handwriting-recognition/#dom-handwritinginputtype-mouse">Handwriting Recognition API: 3 Feature Query</see>
    /// </remarks>
    [ESName("mouse")]
    Mouse = 0,

    /// <summary>
    /// JavaScript 字符串取值 “stylus”；属于 HandwritingInputType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/handwriting-recognition/#dom-handwritinginputtype-stylus">Handwriting Recognition API: 3 Feature Query</see>
    /// </remarks>
    [ESName("stylus")]
    Stylus = 1,

    /// <summary>
    /// JavaScript 字符串取值 “touch”；属于 HandwritingInputType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/handwriting-recognition/#dom-handwritinginputtype-touch">Handwriting Recognition API: 3 Feature Query</see>
    /// </remarks>
    [ESName("touch")]
    Touch = 2
}

/// <summary>
/// WebIDL enum HandwritingRecognitionType。定义于 Handwriting Recognition API。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/handwriting-recognition/#enumdef-handwritingrecognitiontype">Handwriting Recognition API: 3 Feature Query</see>
/// </remarks>
[String]
[ESName("HandwritingRecognitionType")]
public enum HandwritingRecognitionType
{
    /// <summary>
    /// JavaScript 字符串取值 “text”；属于 HandwritingRecognitionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/handwriting-recognition/#dom-handwritingrecognitiontype-text">Handwriting Recognition API: 3 Feature Query</see>
    /// </remarks>
    [ESName("text")]
    Text = 0,

    /// <summary>
    /// JavaScript 字符串取值 “per-character”；属于 HandwritingRecognitionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/handwriting-recognition/#dom-handwritingrecognitiontype-per-character">Handwriting Recognition API: 3 Feature Query</see>
    /// </remarks>
    [ESName("per-character")]
    PerCharacter = 1
}

/// <summary>
/// WebIDL enum HardwareAcceleration。定义于 WebCodecs。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/#enumdef-hardwareacceleration">WebCodecs: 7.9 Hardware Acceleration</see>
/// </remarks>
[String]
[ESName("HardwareAcceleration")]
public enum HardwareAcceleration
{
    /// <summary>
    /// JavaScript 字符串取值 “no-preference”；属于 HardwareAcceleration 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-hardwareacceleration-no-preference">WebCodecs: 7.9 Hardware Acceleration</see>
    /// </remarks>
    [ESName("no-preference")]
    NoPreference = 0,

    /// <summary>
    /// JavaScript 字符串取值 “prefer-hardware”；属于 HardwareAcceleration 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-hardwareacceleration-prefer-hardware">WebCodecs: 7.9 Hardware Acceleration</see>
    /// </remarks>
    [ESName("prefer-hardware")]
    PreferHardware = 1,

    /// <summary>
    /// JavaScript 字符串取值 “prefer-software”；属于 HardwareAcceleration 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-hardwareacceleration-prefer-software">WebCodecs: 7.9 Hardware Acceleration</see>
    /// </remarks>
    [ESName("prefer-software")]
    PreferSoftware = 2
}

/// <summary>
/// WebIDL enum HdrMetadataType。定义于 Media Capabilities。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/media-capabilities/#enumdef-hdrmetadatatype">Media Capabilities: 2.1.5 HdrMetadataType</see>
/// </remarks>
[String]
[ESName("HdrMetadataType")]
public enum HdrMetadataType
{
    /// <summary>
    /// JavaScript 字符串取值 “smpteSt2086”；属于 HdrMetadataType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-capabilities/#dom-hdrmetadatatype-smptest2086">Media Capabilities: 2.1.5 HdrMetadataType</see>
    /// </remarks>
    [ESName("smpteSt2086")]
    SmpteSt2086 = 0,

    /// <summary>
    /// JavaScript 字符串取值 “smpteSt2094-10”；属于 HdrMetadataType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-capabilities/#dom-hdrmetadatatype-smptest2094-10">Media Capabilities: 2.1.5 HdrMetadataType</see>
    /// </remarks>
    [ESName("smpteSt2094-10")]
    SmpteSt209410 = 1,

    /// <summary>
    /// JavaScript 字符串取值 “smpteSt2094-40”；属于 HdrMetadataType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-capabilities/#dom-hdrmetadatatype-smptest2094-40">Media Capabilities: 2.1.5 HdrMetadataType</see>
    /// </remarks>
    [ESName("smpteSt2094-40")]
    SmpteSt209440 = 2
}

/// <summary>
/// WebIDL enum HevcBitstreamFormat。定义于 HEVC (H.265) WebCodecs Registration。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/hevc_codec_registration.html#enumdef-hevcbitstreamformat">HEVC (H.265) WebCodecs Registration: 5.2 HevcBitstreamFormat</see>
/// </remarks>
[String]
[ESName("HevcBitstreamFormat")]
public enum HevcBitstreamFormat
{
    /// <summary>
    /// JavaScript 字符串取值 “annexb”；属于 HevcBitstreamFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/hevc_codec_registration.html#dom-hevcbitstreamformat-annexb">HEVC (H.265) WebCodecs Registration: 5.2 HevcBitstreamFormat</see>
    /// </remarks>
    [ESName("annexb")]
    Annexb = 0,

    /// <summary>
    /// JavaScript 字符串取值 “hevc”；属于 HevcBitstreamFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/hevc_codec_registration.html#dom-hevcbitstreamformat-hevc">HEVC (H.265) WebCodecs Registration: 5.2 HevcBitstreamFormat</see>
    /// </remarks>
    [ESName("hevc")]
    Hevc = 1
}

/// <summary>
/// WebIDL enum HumanFaceDetectionModeEnum。定义于 Media Capture and Streams Extensions。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-extensions/#dom-humanfacedetectionmodeenum">Media Capture and Streams Extensions: 17.7 HumanFaceDetectionModeEnum</see>
/// </remarks>
[String]
[ESName("HumanFaceDetectionModeEnum")]
public enum HumanFaceDetectionModeEnum
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 HumanFaceDetectionModeEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-extensions/#dom-humanfacedetectionmodeenum-none">Media Capture and Streams Extensions: HumanFaceDetectionModeEnum Enumeration Description</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “bounding-box”；属于 HumanFaceDetectionModeEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-extensions/#dom-humanfacedetectionmodeenum-bounding-box">Media Capture and Streams Extensions: HumanFaceDetectionModeEnum Enumeration Description</see>
    /// </remarks>
    [ESName("bounding-box")]
    BoundingBox = 1,

    /// <summary>
    /// JavaScript 字符串取值 “bounding-box-with-landmark-center-point”；属于 HumanFaceDetectionModeEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-extensions/#dom-humanfacedetectionmodeenum-bounding-box-with-landmark-center-point">Media Capture and Streams Extensions: HumanFaceDetectionModeEnum Enumeration Description</see>
    /// </remarks>
    [ESName("bounding-box-with-landmark-center-point")]
    BoundingBoxWithLandmarkCenterPoint = 2
}

/// <summary>
/// WebIDL enum IDBCursorDirection。定义于 Indexed Database API 3.0。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/IndexedDB/#enumdef-idbcursordirection">Indexed Database API 3.0: 4.9 The IDBCursor interface</see>
/// </remarks>
[String]
[ESName("IDBCursorDirection")]
public enum IDBCursorDirection
{
    /// <summary>
    /// JavaScript 字符串取值 “next”；属于 IDBCursorDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/IndexedDB/#dom-idbcursordirection-next">Indexed Database API 3.0: 4.9 The IDBCursor interface</see>
    /// </remarks>
    [ESName("next")]
    Next = 0,

    /// <summary>
    /// JavaScript 字符串取值 “nextunique”；属于 IDBCursorDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/IndexedDB/#dom-idbcursordirection-nextunique">Indexed Database API 3.0: 4.9 The IDBCursor interface</see>
    /// </remarks>
    [ESName("nextunique")]
    Nextunique = 1,

    /// <summary>
    /// JavaScript 字符串取值 “prev”；属于 IDBCursorDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/IndexedDB/#dom-idbcursordirection-prev">Indexed Database API 3.0: 4.9 The IDBCursor interface</see>
    /// </remarks>
    [ESName("prev")]
    Prev = 2,

    /// <summary>
    /// JavaScript 字符串取值 “prevunique”；属于 IDBCursorDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/IndexedDB/#dom-idbcursordirection-prevunique">Indexed Database API 3.0: 4.9 The IDBCursor interface</see>
    /// </remarks>
    [ESName("prevunique")]
    Prevunique = 3
}

/// <summary>
/// WebIDL enum IDBRequestReadyState。定义于 Indexed Database API 3.0。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/IndexedDB/#enumdef-idbrequestreadystate">Indexed Database API 3.0: 4.1 The IDBRequest interface</see>
/// </remarks>
[String]
[ESName("IDBRequestReadyState")]
public enum IDBRequestReadyState
{
    /// <summary>
    /// JavaScript 字符串取值 “pending”；属于 IDBRequestReadyState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/IndexedDB/#dom-idbrequestreadystate-pending">Indexed Database API 3.0: 4.1 The IDBRequest interface</see>
    /// </remarks>
    [ESName("pending")]
    Pending = 0,

    /// <summary>
    /// JavaScript 字符串取值 “done”；属于 IDBRequestReadyState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/IndexedDB/#dom-idbrequestreadystate-done">Indexed Database API 3.0: 4.1 The IDBRequest interface</see>
    /// </remarks>
    [ESName("done")]
    Done = 1
}

/// <summary>
/// WebIDL enum IDBTransactionDurability。定义于 Indexed Database API 3.0。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/IndexedDB/#enumdef-idbtransactiondurability">Indexed Database API 3.0: 4.4 The IDBDatabase interface</see>
/// </remarks>
[String]
[ESName("IDBTransactionDurability")]
public enum IDBTransactionDurability
{
    /// <summary>
    /// JavaScript 字符串取值 “default”；属于 IDBTransactionDurability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/IndexedDB/#dom-idbtransactiondurability-default">Indexed Database API 3.0: 4.4 The IDBDatabase interface</see>
    /// </remarks>
    [ESName("default")]
    Default = 0,

    /// <summary>
    /// JavaScript 字符串取值 “strict”；属于 IDBTransactionDurability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/IndexedDB/#dom-idbtransactiondurability-strict">Indexed Database API 3.0: 4.4 The IDBDatabase interface</see>
    /// </remarks>
    [ESName("strict")]
    Strict = 1,

    /// <summary>
    /// JavaScript 字符串取值 “relaxed”；属于 IDBTransactionDurability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/IndexedDB/#dom-idbtransactiondurability-relaxed">Indexed Database API 3.0: 4.4 The IDBDatabase interface</see>
    /// </remarks>
    [ESName("relaxed")]
    Relaxed = 2
}

/// <summary>
/// WebIDL enum IDBTransactionMode。定义于 Indexed Database API 3.0。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/IndexedDB/#enumdef-idbtransactionmode">Indexed Database API 3.0: 4.10 The IDBTransaction interface</see>
/// </remarks>
[String]
[ESName("IDBTransactionMode")]
public enum IDBTransactionMode
{
    /// <summary>
    /// JavaScript 字符串取值 “readonly”；属于 IDBTransactionMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/IndexedDB/#dom-idbtransactionmode-readonly">Indexed Database API 3.0: 4.10 The IDBTransaction interface</see>
    /// </remarks>
    [ESName("readonly")]
    Readonly = 0,

    /// <summary>
    /// JavaScript 字符串取值 “readwrite”；属于 IDBTransactionMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/IndexedDB/#dom-idbtransactionmode-readwrite">Indexed Database API 3.0: 4.10 The IDBTransaction interface</see>
    /// </remarks>
    [ESName("readwrite")]
    Readwrite = 1,

    /// <summary>
    /// JavaScript 字符串取值 “versionchange”；属于 IDBTransactionMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/IndexedDB/#dom-idbtransactionmode-versionchange">Indexed Database API 3.0: 4.10 The IDBTransaction interface</see>
    /// </remarks>
    [ESName("versionchange")]
    Versionchange = 2
}

/// <summary>
/// WebIDL enum IPAddressSpace。定义于 Local Network Access。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/local-network-access/#enumdef-ipaddressspace">Local Network Access: 2.1 IP Address Space</see>
/// </remarks>
[String]
[ESName("IPAddressSpace")]
public enum IPAddressSpace
{
    /// <summary>
    /// JavaScript 字符串取值 “public”；属于 IPAddressSpace 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/local-network-access/#dom-ipaddressspace-public">Local Network Access: 2.1 IP Address Space</see>
    /// </remarks>
    [ESName("public")]
    Public = 0,

    /// <summary>
    /// JavaScript 字符串取值 “local”；属于 IPAddressSpace 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/local-network-access/#dom-ipaddressspace-local">Local Network Access: 2.1 IP Address Space</see>
    /// </remarks>
    [ESName("local")]
    Local = 1,

    /// <summary>
    /// JavaScript 字符串取值 “loopback”；属于 IPAddressSpace 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/local-network-access/#dom-ipaddressspace-loopback">Local Network Access: 2.1 IP Address Space</see>
    /// </remarks>
    [ESName("loopback")]
    Loopback = 2
}

/// <summary>
/// WebIDL enum IdentityCredentialRequestOptionsContext。定义于 Federated Credential Management API。
/// </summary>
/// <remarks>
/// <see href="https://w3c-fedid.github.io/FedCM/#enumdef-identitycredentialrequestoptionscontext">Federated Credential Management API: 2.4 The CredentialRequestOptions</see>
/// </remarks>
[String]
[ESName("IdentityCredentialRequestOptionsContext")]
public enum IdentityCredentialRequestOptionsContext
{
    /// <summary>
    /// JavaScript 字符串取值 “signin”；属于 IdentityCredentialRequestOptionsContext 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c-fedid.github.io/FedCM/#dom-identitycredentialrequestoptionscontext-signin">Federated Credential Management API: 2.4 The CredentialRequestOptions</see>
    /// </remarks>
    [ESName("signin")]
    Signin = 0,

    /// <summary>
    /// JavaScript 字符串取值 “signup”；属于 IdentityCredentialRequestOptionsContext 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c-fedid.github.io/FedCM/#dom-identitycredentialrequestoptionscontext-signup">Federated Credential Management API: 2.4 The CredentialRequestOptions</see>
    /// </remarks>
    [ESName("signup")]
    Signup = 1,

    /// <summary>
    /// JavaScript 字符串取值 “use”；属于 IdentityCredentialRequestOptionsContext 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c-fedid.github.io/FedCM/#dom-identitycredentialrequestoptionscontext-use">Federated Credential Management API: 2.4 The CredentialRequestOptions</see>
    /// </remarks>
    [ESName("use")]
    Use = 2,

    /// <summary>
    /// JavaScript 字符串取值 “continue”；属于 IdentityCredentialRequestOptionsContext 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c-fedid.github.io/FedCM/#dom-identitycredentialrequestoptionscontext-continue">Federated Credential Management API: 2.4 The CredentialRequestOptions</see>
    /// </remarks>
    [ESName("continue")]
    Continue = 3
}

/// <summary>
/// WebIDL enum IdentityCredentialRequestOptionsMode。定义于 Federated Credential Management API。
/// </summary>
/// <remarks>
/// <see href="https://w3c-fedid.github.io/FedCM/#enumdef-identitycredentialrequestoptionsmode">Federated Credential Management API: 2.4 The CredentialRequestOptions</see>
/// </remarks>
[String]
[ESName("IdentityCredentialRequestOptionsMode")]
public enum IdentityCredentialRequestOptionsMode
{
    /// <summary>
    /// JavaScript 字符串取值 “active”；属于 IdentityCredentialRequestOptionsMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c-fedid.github.io/FedCM/#dom-identitycredentialrequestoptionsmode-active">Federated Credential Management API: 2.4 The CredentialRequestOptions</see>
    /// </remarks>
    [ESName("active")]
    Active = 0,

    /// <summary>
    /// JavaScript 字符串取值 “passive”；属于 IdentityCredentialRequestOptionsMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c-fedid.github.io/FedCM/#dom-identitycredentialrequestoptionsmode-passive">Federated Credential Management API: 2.4 The CredentialRequestOptions</see>
    /// </remarks>
    [ESName("passive")]
    Passive = 1
}

/// <summary>
/// WebIDL enum ImageDataPixelFormat。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#imagedatapixelformat">HTML Standard: 8.11.1 The ImageData interface</see>
/// </remarks>
[String]
[ESName("ImageDataPixelFormat")]
public enum ImageDataPixelFormat
{
    /// <summary>
    /// JavaScript 字符串取值 “rgba-unorm8”；属于 ImageDataPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#dom-imagedatapixelformat-rgba-unorm8">HTML Standard: 8.11.1 The ImageData interface</see>
    /// </remarks>
    [ESName("rgba-unorm8")]
    RgbaUnorm8 = 0,

    /// <summary>
    /// JavaScript 字符串取值 “rgba-float16”；属于 ImageDataPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#dom-imagedatapixelformat-rgba-float16">HTML Standard: 8.11.1 The ImageData interface</see>
    /// </remarks>
    [ESName("rgba-float16")]
    RgbaFloat16 = 1
}

/// <summary>
/// WebIDL enum ImageOrientation。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#imageorientation">HTML Standard: 8.11.2 The ImageBitmap interface</see>
/// </remarks>
[String]
[ESName("ImageOrientation")]
public enum ImageOrientation
{
    /// <summary>
    /// JavaScript 字符串取值 “from-image”；属于 ImageOrientation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#dom-imageorientation-from-image">HTML Standard: 8.11.2 The ImageBitmap interface</see>
    /// </remarks>
    [ESName("from-image")]
    FromImage = 0,

    /// <summary>
    /// JavaScript 字符串取值 “flipY”；属于 ImageOrientation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#dom-imageorientation-flipy">HTML Standard: 8.11.2 The ImageBitmap interface</see>
    /// </remarks>
    [ESName("flipY")]
    FlipY = 1
}

/// <summary>
/// WebIDL enum ImageSmoothingQuality。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/canvas.html#imagesmoothingquality">HTML Standard: 4.12.5.1 The 2D rendering context</see>
/// </remarks>
[String]
[ESName("ImageSmoothingQuality")]
public enum ImageSmoothingQuality
{
    /// <summary>
    /// JavaScript 字符串取值 “low”；属于 ImageSmoothingQuality 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-imagesmoothingquality-low">HTML Standard: 4.12.5.1 The 2D rendering context</see>
    /// </remarks>
    [ESName("low")]
    Low = 0,

    /// <summary>
    /// JavaScript 字符串取值 “medium”；属于 ImageSmoothingQuality 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-imagesmoothingquality-medium">HTML Standard: 4.12.5.1 The 2D rendering context</see>
    /// </remarks>
    [ESName("medium")]
    Medium = 1,

    /// <summary>
    /// JavaScript 字符串取值 “high”；属于 ImageSmoothingQuality 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-context-2d-imagesmoothingquality-high">HTML Standard: 4.12.5.1 The 2D rendering context</see>
    /// </remarks>
    [ESName("high")]
    High = 2
}

/// <summary>
/// WebIDL enum InstallResult。定义于 Web Install。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/install-element/#dom-installresult">Web Install: 13. The &lt;install&gt; element</see>
/// </remarks>
[String]
[ESName("InstallResult")]
public enum InstallResult
{
    /// <summary>
    /// JavaScript 字符串取值 “success”；属于 InstallResult 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/install-element/#dom-installresult-success">Web Install: 13. The &lt;install&gt; element</see>
    /// </remarks>
    [ESName("success")]
    Success = 0,

    /// <summary>
    /// JavaScript 字符串取值 “aborted”；属于 InstallResult 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/install-element/#dom-installresult-aborted">Web Install: 13. The &lt;install&gt; element</see>
    /// </remarks>
    [ESName("aborted")]
    Aborted = 1,

    /// <summary>
    /// JavaScript 字符串取值 “invalid-data”；属于 InstallResult 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/install-element/#dom-installresult-invalid-data">Web Install: 13. The &lt;install&gt; element</see>
    /// </remarks>
    [ESName("invalid-data")]
    InvalidData = 2
}

/// <summary>
/// WebIDL enum ItemType。定义于 Digital Goods API。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/digital-goods/#enumdef-itemtype">Digital Goods API: 2.2 DigitalGoodsService interface</see>
/// </remarks>
[String]
[ESName("ItemType")]
public enum ItemType
{
    /// <summary>
    /// JavaScript 字符串取值 “product”；属于 ItemType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/digital-goods/#dom-itemtype-product">Digital Goods API: 2.2 DigitalGoodsService interface</see>
    /// </remarks>
    [ESName("product")]
    Product = 0,

    /// <summary>
    /// JavaScript 字符串取值 “subscription”；属于 ItemType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/digital-goods/#dom-itemtype-subscription">Digital Goods API: 2.2 DigitalGoodsService interface</see>
    /// </remarks>
    [ESName("subscription")]
    Subscription = 1
}

/// <summary>
/// WebIDL enum IterationCompositeOperation。定义于 Web Animations Module Level 2。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/web-animations-2/#enumdef-iterationcompositeoperation">Web Animations Module Level 2: 4.11 The IterationCompositeOperation enumeration</see>
/// </remarks>
[String]
[ESName("IterationCompositeOperation")]
public enum IterationCompositeOperation
{
    /// <summary>
    /// JavaScript 字符串取值 “replace”；属于 IterationCompositeOperation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-2/#dom-iterationcompositeoperation-replace">Web Animations Module Level 2: 4.11 The IterationCompositeOperation enumeration</see>
    /// </remarks>
    [ESName("replace")]
    Replace = 0,

    /// <summary>
    /// JavaScript 字符串取值 “accumulate”；属于 IterationCompositeOperation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-2/#dom-iterationcompositeoperation-accumulate">Web Animations Module Level 2: 4.11 The IterationCompositeOperation enumeration</see>
    /// </remarks>
    [ESName("accumulate")]
    Accumulate = 1
}

/// <summary>
/// WebIDL enum KeyFormat。定义于 Modern Algorithms in the Web Cryptography API。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyformat">Modern Algorithms in the Web Cryptography API: 3.1.1 Key Formats</see>
/// </remarks>
[String]
[ESName("KeyFormat")]
public enum KeyFormat
{
    /// <summary>
    /// JavaScript 字符串取值 “raw-public”；属于 KeyFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyformat-raw-public">Modern Algorithms in the Web Cryptography API: 3.1.1 Key Formats</see>
    /// </remarks>
    [ESName("raw-public")]
    RawPublic = 0,

    /// <summary>
    /// JavaScript 字符串取值 “raw-private”；属于 KeyFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyformat-raw-private">Modern Algorithms in the Web Cryptography API: 3.1.1 Key Formats</see>
    /// </remarks>
    [ESName("raw-private")]
    RawPrivate = 1,

    /// <summary>
    /// JavaScript 字符串取值 “raw-seed”；属于 KeyFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyformat-raw-seed">Modern Algorithms in the Web Cryptography API: 3.1.1 Key Formats</see>
    /// </remarks>
    [ESName("raw-seed")]
    RawSeed = 2,

    /// <summary>
    /// JavaScript 字符串取值 “raw-secret”；属于 KeyFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyformat-raw-secret">Modern Algorithms in the Web Cryptography API: 3.1.1 Key Formats</see>
    /// </remarks>
    [ESName("raw-secret")]
    RawSecret = 3,

    /// <summary>
    /// JavaScript 字符串取值 “raw”；属于 KeyFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyformat-raw">Modern Algorithms in the Web Cryptography API: 3.1.1 Key Formats</see>
    /// </remarks>
    [ESName("raw")]
    Raw = 4,

    /// <summary>
    /// JavaScript 字符串取值 “spki”；属于 KeyFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyformat-spki">Modern Algorithms in the Web Cryptography API: 3.1.1 Key Formats</see>
    /// </remarks>
    [ESName("spki")]
    Spki = 5,

    /// <summary>
    /// JavaScript 字符串取值 “pkcs8”；属于 KeyFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyformat-pkcs8">Modern Algorithms in the Web Cryptography API: 3.1.1 Key Formats</see>
    /// </remarks>
    [ESName("pkcs8")]
    Pkcs8 = 6,

    /// <summary>
    /// JavaScript 字符串取值 “jwk”；属于 KeyFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyformat-jwk">Modern Algorithms in the Web Cryptography API: 3.1.1 Key Formats</see>
    /// </remarks>
    [ESName("jwk")]
    Jwk = 7
}

/// <summary>
/// WebIDL enum KeyType。定义于 Web Cryptography API Level 2。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcrypto/#dom-keytype">Web Cryptography API Level 2: 13.2 Key interface data types</see>
/// </remarks>
[String]
[ESName("KeyType")]
public enum KeyType
{
    /// <summary>
    /// JavaScript 字符串取值 “public”；属于 KeyType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcrypto/#dom-keytype-public">Web Cryptography API Level 2: 13.2 Key interface data types</see>
    /// </remarks>
    [ESName("public")]
    Public = 0,

    /// <summary>
    /// JavaScript 字符串取值 “private”；属于 KeyType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcrypto/#dom-keytype-private">Web Cryptography API Level 2: 13.2 Key interface data types</see>
    /// </remarks>
    [ESName("private")]
    Private = 1,

    /// <summary>
    /// JavaScript 字符串取值 “secret”；属于 KeyType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcrypto/#dom-keytype-secret">Web Cryptography API Level 2: 13.2 Key interface data types</see>
    /// </remarks>
    [ESName("secret")]
    Secret = 2
}

/// <summary>
/// WebIDL enum KeyUsage。定义于 Modern Algorithms in the Web Cryptography API。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyusage">Modern Algorithms in the Web Cryptography API: 3.1.2 Key Usages</see>
/// </remarks>
[String]
[ESName("KeyUsage")]
public enum KeyUsage
{
    /// <summary>
    /// JavaScript 字符串取值 “encrypt”；属于 KeyUsage 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyusage-encrypt">Modern Algorithms in the Web Cryptography API: 3.1.2 Key Usages</see>
    /// </remarks>
    [ESName("encrypt")]
    Encrypt = 0,

    /// <summary>
    /// JavaScript 字符串取值 “decrypt”；属于 KeyUsage 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyusage-decrypt">Modern Algorithms in the Web Cryptography API: 3.1.2 Key Usages</see>
    /// </remarks>
    [ESName("decrypt")]
    Decrypt = 1,

    /// <summary>
    /// JavaScript 字符串取值 “sign”；属于 KeyUsage 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyusage-sign">Modern Algorithms in the Web Cryptography API: 3.1.2 Key Usages</see>
    /// </remarks>
    [ESName("sign")]
    Sign = 2,

    /// <summary>
    /// JavaScript 字符串取值 “verify”；属于 KeyUsage 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyusage-verify">Modern Algorithms in the Web Cryptography API: 3.1.2 Key Usages</see>
    /// </remarks>
    [ESName("verify")]
    Verify = 3,

    /// <summary>
    /// JavaScript 字符串取值 “deriveKey”；属于 KeyUsage 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyusage-derivekey">Modern Algorithms in the Web Cryptography API: 3.1.2 Key Usages</see>
    /// </remarks>
    [ESName("deriveKey")]
    DeriveKey = 4,

    /// <summary>
    /// JavaScript 字符串取值 “deriveBits”；属于 KeyUsage 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyusage-derivebits">Modern Algorithms in the Web Cryptography API: 3.1.2 Key Usages</see>
    /// </remarks>
    [ESName("deriveBits")]
    DeriveBits = 5,

    /// <summary>
    /// JavaScript 字符串取值 “wrapKey”；属于 KeyUsage 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyusage-wrapkey">Modern Algorithms in the Web Cryptography API: 3.1.2 Key Usages</see>
    /// </remarks>
    [ESName("wrapKey")]
    WrapKey = 6,

    /// <summary>
    /// JavaScript 字符串取值 “unwrapKey”；属于 KeyUsage 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyusage-unwrapkey">Modern Algorithms in the Web Cryptography API: 3.1.2 Key Usages</see>
    /// </remarks>
    [ESName("unwrapKey")]
    UnwrapKey = 7,

    /// <summary>
    /// JavaScript 字符串取值 “encapsulateKey”；属于 KeyUsage 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyusage-encapsulatekey">Modern Algorithms in the Web Cryptography API: 3.1.2 Key Usages</see>
    /// </remarks>
    [ESName("encapsulateKey")]
    EncapsulateKey = 8,

    /// <summary>
    /// JavaScript 字符串取值 “encapsulateBits”；属于 KeyUsage 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyusage-encapsulatebits">Modern Algorithms in the Web Cryptography API: 3.1.2 Key Usages</see>
    /// </remarks>
    [ESName("encapsulateBits")]
    EncapsulateBits = 9,

    /// <summary>
    /// JavaScript 字符串取值 “decapsulateKey”；属于 KeyUsage 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyusage-decapsulatekey">Modern Algorithms in the Web Cryptography API: 3.1.2 Key Usages</see>
    /// </remarks>
    [ESName("decapsulateKey")]
    DecapsulateKey = 10,

    /// <summary>
    /// JavaScript 字符串取值 “decapsulateBits”；属于 KeyUsage 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/webcrypto-modern-algos/#dom-keyusage-decapsulatebits">Modern Algorithms in the Web Cryptography API: 3.1.2 Key Usages</see>
    /// </remarks>
    [ESName("decapsulateBits")]
    DecapsulateBits = 11
}

/// <summary>
/// WebIDL enum LandmarkType。定义于 Accelerated Shape Detection in Images。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/shape-detection-api/#enumdef-landmarktype">Accelerated Shape Detection in Images: 2.2.2 DetectedFace</see>
/// </remarks>
[String]
[ESName("LandmarkType")]
public enum LandmarkType
{
    /// <summary>
    /// JavaScript 字符串取值 “mouth”；属于 LandmarkType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-landmarktype-mouth">Accelerated Shape Detection in Images: 2.2.2 DetectedFace</see>
    /// </remarks>
    [ESName("mouth")]
    Mouth = 0,

    /// <summary>
    /// JavaScript 字符串取值 “eye”；属于 LandmarkType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-landmarktype-eye">Accelerated Shape Detection in Images: 2.2.2 DetectedFace</see>
    /// </remarks>
    [ESName("eye")]
    Eye = 1,

    /// <summary>
    /// JavaScript 字符串取值 “nose”；属于 LandmarkType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/shape-detection-api/#dom-landmarktype-nose">Accelerated Shape Detection in Images: 2.2.2 DetectedFace</see>
    /// </remarks>
    [ESName("nose")]
    Nose = 2
}

/// <summary>
/// WebIDL enum LanguageModelMessageRole。定义于 Prompt API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/prompt-api/#enumdef-languagemodelmessagerole">Prompt API: 3 The API</see>
/// </remarks>
[String]
[ESName("LanguageModelMessageRole")]
public enum LanguageModelMessageRole
{
    /// <summary>
    /// JavaScript 字符串取值 “system”；属于 LanguageModelMessageRole 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodelmessagerole-system">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("system")]
    System = 0,

    /// <summary>
    /// JavaScript 字符串取值 “user”；属于 LanguageModelMessageRole 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodelmessagerole-user">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("user")]
    User = 1,

    /// <summary>
    /// JavaScript 字符串取值 “assistant”；属于 LanguageModelMessageRole 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodelmessagerole-assistant">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("assistant")]
    Assistant = 2
}

/// <summary>
/// WebIDL enum LanguageModelMessageType。定义于 Prompt API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/prompt-api/#enumdef-languagemodelmessagetype">Prompt API: 3 The API</see>
/// </remarks>
[String]
[ESName("LanguageModelMessageType")]
public enum LanguageModelMessageType
{
    /// <summary>
    /// JavaScript 字符串取值 “text”；属于 LanguageModelMessageType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodelmessagetype-text">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("text")]
    Text = 0,

    /// <summary>
    /// JavaScript 字符串取值 “image”；属于 LanguageModelMessageType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodelmessagetype-image">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("image")]
    Image = 1,

    /// <summary>
    /// JavaScript 字符串取值 “audio”；属于 LanguageModelMessageType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodelmessagetype-audio">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("audio")]
    Audio = 2,

    /// <summary>
    /// JavaScript 字符串取值 “tool-call”；属于 LanguageModelMessageType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodelmessagetype-tool-call">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("tool-call")]
    ToolCall = 3,

    /// <summary>
    /// JavaScript 字符串取值 “tool-response”；属于 LanguageModelMessageType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodelmessagetype-tool-response">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("tool-response")]
    ToolResponse = 4
}

/// <summary>
/// WebIDL enum LanguageModelSamplingMode。定义于 Prompt API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/prompt-api/#enumdef-languagemodelsamplingmode">Prompt API: 3 The API</see>
/// </remarks>
[String]
[ESName("LanguageModelSamplingMode")]
public enum LanguageModelSamplingMode
{
    /// <summary>
    /// JavaScript 字符串取值 “most-predictable”；属于 LanguageModelSamplingMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodelsamplingmode-most-predictable">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("most-predictable")]
    MostPredictable = 0,

    /// <summary>
    /// JavaScript 字符串取值 “predictable”；属于 LanguageModelSamplingMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodelsamplingmode-predictable">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("predictable")]
    Predictable = 1,

    /// <summary>
    /// JavaScript 字符串取值 “slightly-predictable”；属于 LanguageModelSamplingMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodelsamplingmode-slightly-predictable">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("slightly-predictable")]
    SlightlyPredictable = 2,

    /// <summary>
    /// JavaScript 字符串取值 “balanced”；属于 LanguageModelSamplingMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodelsamplingmode-balanced">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("balanced")]
    Balanced = 3,

    /// <summary>
    /// JavaScript 字符串取值 “slightly-creative”；属于 LanguageModelSamplingMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodelsamplingmode-slightly-creative">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("slightly-creative")]
    SlightlyCreative = 4,

    /// <summary>
    /// JavaScript 字符串取值 “creative”；属于 LanguageModelSamplingMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodelsamplingmode-creative">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("creative")]
    Creative = 5,

    /// <summary>
    /// JavaScript 字符串取值 “most-creative”；属于 LanguageModelSamplingMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodelsamplingmode-most-creative">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("most-creative")]
    MostCreative = 6
}

/// <summary>
/// WebIDL enum LanguageModelToolResultType。定义于 Prompt API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/prompt-api/#enumdef-languagemodeltoolresulttype">Prompt API: 3 The API</see>
/// </remarks>
[String]
[ESName("LanguageModelToolResultType")]
public enum LanguageModelToolResultType
{
    /// <summary>
    /// JavaScript 字符串取值 “text”；属于 LanguageModelToolResultType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodeltoolresulttype-text">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("text")]
    Text = 0,

    /// <summary>
    /// JavaScript 字符串取值 “image”；属于 LanguageModelToolResultType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodeltoolresulttype-image">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("image")]
    Image = 1,

    /// <summary>
    /// JavaScript 字符串取值 “audio”；属于 LanguageModelToolResultType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodeltoolresulttype-audio">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("audio")]
    Audio = 2,

    /// <summary>
    /// JavaScript 字符串取值 “object”；属于 LanguageModelToolResultType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/prompt-api/#dom-languagemodeltoolresulttype-object">Prompt API: 3 The API</see>
    /// </remarks>
    [ESName("object")]
    Object = 3
}

/// <summary>
/// WebIDL enum LargeBlobSupport。定义于 Web Authentication: An API for accessing Public Key Credentials - Level 3。
/// </summary>
/// <remarks>
/// <see href="https://www.w3.org/TR/webauthn-3/#enumdef-largeblobsupport">Web Authentication: An API for accessing Public Key Credentials - Level 3: 10.1.5 Large blob storage extension (largeBlob)</see>
/// </remarks>
[String]
[ESName("LargeBlobSupport")]
public enum LargeBlobSupport
{
    /// <summary>
    /// JavaScript 字符串取值 “required”；属于 LargeBlobSupport 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-largeblobsupport-required">Web Authentication: An API for accessing Public Key Credentials - Level 3: 10.1.5 Large blob storage extension (largeBlob)</see>
    /// </remarks>
    [ESName("required")]
    Required = 0,

    /// <summary>
    /// JavaScript 字符串取值 “preferred”；属于 LargeBlobSupport 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-largeblobsupport-preferred">Web Authentication: An API for accessing Public Key Credentials - Level 3: 10.1.5 Large blob storage extension (largeBlob)</see>
    /// </remarks>
    [ESName("preferred")]
    Preferred = 1
}

/// <summary>
/// WebIDL enum LatencyMode。定义于 WebCodecs。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/#enumdef-latencymode">WebCodecs: 7.11 Latency Mode</see>
/// </remarks>
[String]
[ESName("LatencyMode")]
public enum LatencyMode
{
    /// <summary>
    /// JavaScript 字符串取值 “quality”；属于 LatencyMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-latencymode-quality">WebCodecs: 7.11 Latency Mode</see>
    /// </remarks>
    [ESName("quality")]
    Quality = 0,

    /// <summary>
    /// JavaScript 字符串取值 “realtime”；属于 LatencyMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-latencymode-realtime">WebCodecs: 7.11 Latency Mode</see>
    /// </remarks>
    [ESName("realtime")]
    Realtime = 1
}

/// <summary>
/// WebIDL enum LineAlignSetting。定义于 WebVTT: The Web Video Text Tracks Format。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webvtt/#enumdef-linealignsetting">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
/// </remarks>
[String]
[ESName("LineAlignSetting")]
public enum LineAlignSetting
{
    /// <summary>
    /// JavaScript 字符串取值 “start”；属于 LineAlignSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/#dom-linealignsetting-start">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
    /// </remarks>
    [ESName("start")]
    Start = 0,

    /// <summary>
    /// JavaScript 字符串取值 “center”；属于 LineAlignSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/#dom-linealignsetting-center">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
    /// </remarks>
    [ESName("center")]
    Center = 1,

    /// <summary>
    /// JavaScript 字符串取值 “end”；属于 LineAlignSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/#dom-linealignsetting-end">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
    /// </remarks>
    [ESName("end")]
    End = 2
}

/// <summary>
/// WebIDL enum LockMode。定义于 Web Locks API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/web-locks/#enumdef-lockmode">Web Locks API: 3.2 LockManager class</see>
/// </remarks>
[String]
[ESName("LockMode")]
public enum LockMode
{
    /// <summary>
    /// JavaScript 字符串取值 “shared”；属于 LockMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/web-locks/#dom-lockmode-shared">Web Locks API: 3.2 LockManager class</see>
    /// </remarks>
    [ESName("shared")]
    Shared = 0,

    /// <summary>
    /// JavaScript 字符串取值 “exclusive”；属于 LockMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/web-locks/#dom-lockmode-exclusive">Web Locks API: 3.2 LockManager class</see>
    /// </remarks>
    [ESName("exclusive")]
    Exclusive = 1
}

/// <summary>
/// WebIDL enum LoginStatus。定义于 Login Status API。
/// </summary>
/// <remarks>
/// <see href="https://w3c-fedid.github.io/login-status/#enumdef-loginstatus">Login Status API: 5 JavaScript API</see>
/// </remarks>
[String]
[ESName("LoginStatus")]
public enum LoginStatus
{
    /// <summary>
    /// JavaScript 字符串取值 “logged-in”；属于 LoginStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c-fedid.github.io/login-status/#dom-loginstatus-logged-in">Login Status API: Login Status API</see>
    /// </remarks>
    [ESName("logged-in")]
    LoggedIn = 0,

    /// <summary>
    /// JavaScript 字符串取值 “logged-out”；属于 LoginStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c-fedid.github.io/login-status/#dom-loginstatus-logged-out">Login Status API: Login Status API</see>
    /// </remarks>
    [ESName("logged-out")]
    LoggedOut = 1
}

/// <summary>
/// WebIDL enum MIDIPortConnectionState。定义于 Web MIDI API。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-midi-api/#dom-midiportconnectionstate">Web MIDI API: 5.4.5 MIDIPortConnectionState Enum</see>
/// </remarks>
[String]
[ESName("MIDIPortConnectionState")]
public enum MIDIPortConnectionState
{
    /// <summary>
    /// JavaScript 字符串取值 “open”；属于 MIDIPortConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-midi-api/#dom-midiportconnectionstate-open">Web MIDI API: 5.4.5 MIDIPortConnectionState Enum</see>
    /// </remarks>
    [ESName("open")]
    Open = 0,

    /// <summary>
    /// JavaScript 字符串取值 “closed”；属于 MIDIPortConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-midi-api/#dom-midiportconnectionstate-closed">Web MIDI API: 5.4.5 MIDIPortConnectionState Enum</see>
    /// </remarks>
    [ESName("closed")]
    Closed = 1,

    /// <summary>
    /// JavaScript 字符串取值 “pending”；属于 MIDIPortConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-midi-api/#dom-midiportconnectionstate-pending">Web MIDI API: 5.4.5 MIDIPortConnectionState Enum</see>
    /// </remarks>
    [ESName("pending")]
    Pending = 2
}

/// <summary>
/// WebIDL enum MIDIPortDeviceState。定义于 Web MIDI API。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-midi-api/#dom-midiportdevicestate">Web MIDI API: 5.4.4 MIDIPortDeviceState Enum</see>
/// </remarks>
[String]
[ESName("MIDIPortDeviceState")]
public enum MIDIPortDeviceState
{
    /// <summary>
    /// JavaScript 字符串取值 “disconnected”；属于 MIDIPortDeviceState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-midi-api/#dom-midiportdevicestate-disconnected">Web MIDI API: 5.4.4 MIDIPortDeviceState Enum</see>
    /// </remarks>
    [ESName("disconnected")]
    Disconnected = 0,

    /// <summary>
    /// JavaScript 字符串取值 “connected”；属于 MIDIPortDeviceState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-midi-api/#dom-midiportdevicestate-connected">Web MIDI API: 5.4.4 MIDIPortDeviceState Enum</see>
    /// </remarks>
    [ESName("connected")]
    Connected = 1
}

/// <summary>
/// WebIDL enum MIDIPortType。定义于 Web MIDI API。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-midi-api/#dom-midiporttype">Web MIDI API: 5.4.3 MIDIPortType Enum</see>
/// </remarks>
[String]
[ESName("MIDIPortType")]
public enum MIDIPortType
{
    /// <summary>
    /// JavaScript 字符串取值 “input”；属于 MIDIPortType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-midi-api/#dom-midiporttype-input">Web MIDI API: 5.4.3 MIDIPortType Enum</see>
    /// </remarks>
    [ESName("input")]
    Input = 0,

    /// <summary>
    /// JavaScript 字符串取值 “output”；属于 MIDIPortType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-midi-api/#dom-midiporttype-output">Web MIDI API: 5.4.3 MIDIPortType Enum</see>
    /// </remarks>
    [ESName("output")]
    Output = 1
}

/// <summary>
/// WebIDL enum MLConv2dFilterOperandLayout。定义于 Web Neural Network API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/webnn/#enumdef-mlconv2dfilteroperandlayout">Web Neural Network API: 8.9.10 conv2d</see>
/// </remarks>
[String]
[ESName("MLConv2dFilterOperandLayout")]
public enum MLConv2dFilterOperandLayout
{
    /// <summary>
    /// JavaScript 字符串取值 “oihw”；属于 MLConv2dFilterOperandLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlconv2dfilteroperandlayout-oihw">Web Neural Network API: 8.9.10 conv2d</see>
    /// </remarks>
    [ESName("oihw")]
    Oihw = 0,

    /// <summary>
    /// JavaScript 字符串取值 “hwio”；属于 MLConv2dFilterOperandLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlconv2dfilteroperandlayout-hwio">Web Neural Network API: 8.9.10 conv2d</see>
    /// </remarks>
    [ESName("hwio")]
    Hwio = 1,

    /// <summary>
    /// JavaScript 字符串取值 “ohwi”；属于 MLConv2dFilterOperandLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlconv2dfilteroperandlayout-ohwi">Web Neural Network API: 8.9.10 conv2d</see>
    /// </remarks>
    [ESName("ohwi")]
    Ohwi = 2,

    /// <summary>
    /// JavaScript 字符串取值 “ihwo”；属于 MLConv2dFilterOperandLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlconv2dfilteroperandlayout-ihwo">Web Neural Network API: 8.9.10 conv2d</see>
    /// </remarks>
    [ESName("ihwo")]
    Ihwo = 3
}

/// <summary>
/// WebIDL enum MLConvTranspose2dFilterOperandLayout。定义于 Web Neural Network API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/webnn/#enumdef-mlconvtranspose2dfilteroperandlayout">Web Neural Network API: 8.9.11 convTranspose2d</see>
/// </remarks>
[String]
[ESName("MLConvTranspose2dFilterOperandLayout")]
public enum MLConvTranspose2dFilterOperandLayout
{
    /// <summary>
    /// JavaScript 字符串取值 “iohw”；属于 MLConvTranspose2dFilterOperandLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlconvtranspose2dfilteroperandlayout-iohw">Web Neural Network API: 8.9.11 convTranspose2d</see>
    /// </remarks>
    [ESName("iohw")]
    Iohw = 0,

    /// <summary>
    /// JavaScript 字符串取值 “hwoi”；属于 MLConvTranspose2dFilterOperandLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlconvtranspose2dfilteroperandlayout-hwoi">Web Neural Network API: 8.9.11 convTranspose2d</see>
    /// </remarks>
    [ESName("hwoi")]
    Hwoi = 1,

    /// <summary>
    /// JavaScript 字符串取值 “ohwi”；属于 MLConvTranspose2dFilterOperandLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlconvtranspose2dfilteroperandlayout-ohwi">Web Neural Network API: 8.9.11 convTranspose2d</see>
    /// </remarks>
    [ESName("ohwi")]
    Ohwi = 2
}

/// <summary>
/// WebIDL enum MLGruWeightLayout。定义于 Web Neural Network API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/webnn/#enumdef-mlgruweightlayout">Web Neural Network API: 8.9.25 gru</see>
/// </remarks>
[String]
[ESName("MLGruWeightLayout")]
public enum MLGruWeightLayout
{
    /// <summary>
    /// JavaScript 字符串取值 “zrn”；属于 MLGruWeightLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlgruweightlayout-zrn">Web Neural Network API: 8.9.25 gru</see>
    /// </remarks>
    [ESName("zrn")]
    Zrn = 0,

    /// <summary>
    /// JavaScript 字符串取值 “rzn”；属于 MLGruWeightLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlgruweightlayout-rzn">Web Neural Network API: 8.9.25 gru</see>
    /// </remarks>
    [ESName("rzn")]
    Rzn = 1
}

/// <summary>
/// WebIDL enum MLInputOperandLayout。定义于 Web Neural Network API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/webnn/#enumdef-mlinputoperandlayout">Web Neural Network API: 8.5 MLOperandDescriptor dictionary</see>
/// </remarks>
[String]
[ESName("MLInputOperandLayout")]
public enum MLInputOperandLayout
{
    /// <summary>
    /// JavaScript 字符串取值 “nchw”；属于 MLInputOperandLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlinputoperandlayout-nchw">Web Neural Network API: 8.5 MLOperandDescriptor dictionary</see>
    /// </remarks>
    [ESName("nchw")]
    Nchw = 0,

    /// <summary>
    /// JavaScript 字符串取值 “nhwc”；属于 MLInputOperandLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlinputoperandlayout-nhwc">Web Neural Network API: 8.5 MLOperandDescriptor dictionary</see>
    /// </remarks>
    [ESName("nhwc")]
    Nhwc = 1
}

/// <summary>
/// WebIDL enum MLInterpolationMode。定义于 Web Neural Network API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/webnn/#enumdef-mlinterpolationmode">Web Neural Network API: 8.9.41 resample2d</see>
/// </remarks>
[String]
[ESName("MLInterpolationMode")]
public enum MLInterpolationMode
{
    /// <summary>
    /// JavaScript 字符串取值 “nearest-neighbor”；属于 MLInterpolationMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlinterpolationmode-nearest-neighbor">Web Neural Network API: 8.9.41 resample2d</see>
    /// </remarks>
    [ESName("nearest-neighbor")]
    NearestNeighbor = 0,

    /// <summary>
    /// JavaScript 字符串取值 “linear”；属于 MLInterpolationMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlinterpolationmode-linear">Web Neural Network API: 8.9.41 resample2d</see>
    /// </remarks>
    [ESName("linear")]
    Linear = 1
}

/// <summary>
/// WebIDL enum MLLstmWeightLayout。定义于 Web Neural Network API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/webnn/#enumdef-mllstmweightlayout">Web Neural Network API: 8.9.33 lstm</see>
/// </remarks>
[String]
[ESName("MLLstmWeightLayout")]
public enum MLLstmWeightLayout
{
    /// <summary>
    /// JavaScript 字符串取值 “iofg”；属于 MLLstmWeightLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mllstmweightlayout-iofg">Web Neural Network API: 8.9.33 lstm</see>
    /// </remarks>
    [ESName("iofg")]
    Iofg = 0,

    /// <summary>
    /// JavaScript 字符串取值 “ifgo”；属于 MLLstmWeightLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mllstmweightlayout-ifgo">Web Neural Network API: 8.9.33 lstm</see>
    /// </remarks>
    [ESName("ifgo")]
    Ifgo = 1
}

/// <summary>
/// WebIDL enum MLOperandDataType。定义于 Web Neural Network API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/webnn/#enumdef-mloperanddatatype">Web Neural Network API: 8.5 MLOperandDescriptor dictionary</see>
/// </remarks>
[String]
[ESName("MLOperandDataType")]
public enum MLOperandDataType
{
    /// <summary>
    /// JavaScript 字符串取值 “float32”；属于 MLOperandDataType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mloperanddatatype-float32">Web Neural Network API: 8.5 MLOperandDescriptor dictionary</see>
    /// </remarks>
    [ESName("float32")]
    Float32 = 0,

    /// <summary>
    /// JavaScript 字符串取值 “float16”；属于 MLOperandDataType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mloperanddatatype-float16">Web Neural Network API: 8.5 MLOperandDescriptor dictionary</see>
    /// </remarks>
    [ESName("float16")]
    Float16 = 1,

    /// <summary>
    /// JavaScript 字符串取值 “int32”；属于 MLOperandDataType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mloperanddatatype-int32">Web Neural Network API: 8.5 MLOperandDescriptor dictionary</see>
    /// </remarks>
    [ESName("int32")]
    Int32 = 2,

    /// <summary>
    /// JavaScript 字符串取值 “uint32”；属于 MLOperandDataType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mloperanddatatype-uint32">Web Neural Network API: 8.5 MLOperandDescriptor dictionary</see>
    /// </remarks>
    [ESName("uint32")]
    Uint32 = 3,

    /// <summary>
    /// JavaScript 字符串取值 “int64”；属于 MLOperandDataType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mloperanddatatype-int64">Web Neural Network API: 8.5 MLOperandDescriptor dictionary</see>
    /// </remarks>
    [ESName("int64")]
    Int64 = 4,

    /// <summary>
    /// JavaScript 字符串取值 “uint64”；属于 MLOperandDataType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mloperanddatatype-uint64">Web Neural Network API: 8.5 MLOperandDescriptor dictionary</see>
    /// </remarks>
    [ESName("uint64")]
    Uint64 = 5,

    /// <summary>
    /// JavaScript 字符串取值 “int8”；属于 MLOperandDataType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mloperanddatatype-int8">Web Neural Network API: 8.5 MLOperandDescriptor dictionary</see>
    /// </remarks>
    [ESName("int8")]
    Int8 = 6,

    /// <summary>
    /// JavaScript 字符串取值 “uint8”；属于 MLOperandDataType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mloperanddatatype-uint8">Web Neural Network API: 8.5 MLOperandDescriptor dictionary</see>
    /// </remarks>
    [ESName("uint8")]
    Uint8 = 7,

    /// <summary>
    /// JavaScript 字符串取值 “bfloat16”；属于 MLOperandDataType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mloperanddatatype-bfloat16">Web Neural Network API: 8.5 MLOperandDescriptor dictionary</see>
    /// </remarks>
    [ESName("bfloat16")]
    Bfloat16 = 8,

    /// <summary>
    /// JavaScript 字符串取值 “float8e4m3”；属于 MLOperandDataType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mloperanddatatype-float8e4m3">Web Neural Network API: 8.5 MLOperandDescriptor dictionary</see>
    /// </remarks>
    [ESName("float8e4m3")]
    Float8e4m3 = 9
}

/// <summary>
/// WebIDL enum MLPaddingMode。定义于 Web Neural Network API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/webnn/#enumdef-mlpaddingmode">Web Neural Network API: 8.9.36 pad</see>
/// </remarks>
[String]
[ESName("MLPaddingMode")]
public enum MLPaddingMode
{
    /// <summary>
    /// JavaScript 字符串取值 “constant”；属于 MLPaddingMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlpaddingmode-constant">Web Neural Network API: 8.9.36 pad</see>
    /// </remarks>
    [ESName("constant")]
    Constant = 0,

    /// <summary>
    /// JavaScript 字符串取值 “edge”；属于 MLPaddingMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlpaddingmode-edge">Web Neural Network API: 8.9.36 pad</see>
    /// </remarks>
    [ESName("edge")]
    Edge = 1,

    /// <summary>
    /// JavaScript 字符串取值 “reflection”；属于 MLPaddingMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlpaddingmode-reflection">Web Neural Network API: 8.9.36 pad</see>
    /// </remarks>
    [ESName("reflection")]
    Reflection = 2
}

/// <summary>
/// WebIDL enum MLPowerPreference。定义于 Web Neural Network API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/webnn/#enumdef-mlpowerpreference">Web Neural Network API: 8.2.1 MLContextOptions</see>
/// </remarks>
[String]
[ESName("MLPowerPreference")]
public enum MLPowerPreference
{
    /// <summary>
    /// JavaScript 字符串取值 “default”；属于 MLPowerPreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlpowerpreference-default">Web Neural Network API: 8.2.1 MLContextOptions</see>
    /// </remarks>
    [ESName("default")]
    Default = 0,

    /// <summary>
    /// JavaScript 字符串取值 “high-performance”；属于 MLPowerPreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlpowerpreference-high-performance">Web Neural Network API: 8.2.1 MLContextOptions</see>
    /// </remarks>
    [ESName("high-performance")]
    HighPerformance = 1,

    /// <summary>
    /// JavaScript 字符串取值 “low-power”；属于 MLPowerPreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlpowerpreference-low-power">Web Neural Network API: 8.2.1 MLContextOptions</see>
    /// </remarks>
    [ESName("low-power")]
    LowPower = 2
}

/// <summary>
/// WebIDL enum MLRecurrentNetworkActivation。定义于 Web Neural Network API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/webnn/#enumdef-mlrecurrentnetworkactivation">Web Neural Network API: 8.9.25 gru</see>
/// </remarks>
[String]
[ESName("MLRecurrentNetworkActivation")]
public enum MLRecurrentNetworkActivation
{
    /// <summary>
    /// JavaScript 字符串取值 “relu”；属于 MLRecurrentNetworkActivation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlrecurrentnetworkactivation-relu">Web Neural Network API: 8.9.25 gru</see>
    /// </remarks>
    [ESName("relu")]
    Relu = 0,

    /// <summary>
    /// JavaScript 字符串取值 “sigmoid”；属于 MLRecurrentNetworkActivation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlrecurrentnetworkactivation-sigmoid">Web Neural Network API: 8.9.25 gru</see>
    /// </remarks>
    [ESName("sigmoid")]
    Sigmoid = 1,

    /// <summary>
    /// JavaScript 字符串取值 “tanh”；属于 MLRecurrentNetworkActivation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlrecurrentnetworkactivation-tanh">Web Neural Network API: 8.9.25 gru</see>
    /// </remarks>
    [ESName("tanh")]
    Tanh = 2
}

/// <summary>
/// WebIDL enum MLRecurrentNetworkDirection。定义于 Web Neural Network API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/webnn/#enumdef-mlrecurrentnetworkdirection">Web Neural Network API: 8.9.25 gru</see>
/// </remarks>
[String]
[ESName("MLRecurrentNetworkDirection")]
public enum MLRecurrentNetworkDirection
{
    /// <summary>
    /// JavaScript 字符串取值 “forward”；属于 MLRecurrentNetworkDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlrecurrentnetworkdirection-forward">Web Neural Network API: 8.9.25 gru</see>
    /// </remarks>
    [ESName("forward")]
    Forward = 0,

    /// <summary>
    /// JavaScript 字符串取值 “backward”；属于 MLRecurrentNetworkDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlrecurrentnetworkdirection-backward">Web Neural Network API: 8.9.25 gru</see>
    /// </remarks>
    [ESName("backward")]
    Backward = 1,

    /// <summary>
    /// JavaScript 字符串取值 “both”；属于 MLRecurrentNetworkDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlrecurrentnetworkdirection-both">Web Neural Network API: 8.9.25 gru</see>
    /// </remarks>
    [ESName("both")]
    Both = 2
}

/// <summary>
/// WebIDL enum MLRoundingType。定义于 Web Neural Network API。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/webnn/#enumdef-mlroundingtype">Web Neural Network API: 8.9.37 Pooling operations</see>
/// </remarks>
[String]
[ESName("MLRoundingType")]
public enum MLRoundingType
{
    /// <summary>
    /// JavaScript 字符串取值 “floor”；属于 MLRoundingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlroundingtype-floor">Web Neural Network API: 8.9.37 Pooling operations</see>
    /// </remarks>
    [ESName("floor")]
    Floor = 0,

    /// <summary>
    /// JavaScript 字符串取值 “ceil”；属于 MLRoundingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/webnn/#dom-mlroundingtype-ceil">Web Neural Network API: 8.9.37 Pooling operations</see>
    /// </remarks>
    [ESName("ceil")]
    Ceil = 1
}

/// <summary>
/// WebIDL enum MagnetometerLocalCoordinateSystem。定义于 Magnetometer。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/magnetometer/#enumdef-magnetometerlocalcoordinatesystem">Magnetometer: 6.1 The Magnetometer Interface</see>
/// </remarks>
[String]
[ESName("MagnetometerLocalCoordinateSystem")]
public enum MagnetometerLocalCoordinateSystem
{
    /// <summary>
    /// JavaScript 字符串取值 “device”；属于 MagnetometerLocalCoordinateSystem 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/magnetometer/#dom-magnetometerlocalcoordinatesystem-device">Magnetometer: 6.1 The Magnetometer Interface</see>
    /// </remarks>
    [ESName("device")]
    Device = 0,

    /// <summary>
    /// JavaScript 字符串取值 “screen”；属于 MagnetometerLocalCoordinateSystem 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/magnetometer/#dom-magnetometerlocalcoordinatesystem-screen">Magnetometer: 6.1 The Magnetometer Interface</see>
    /// </remarks>
    [ESName("screen")]
    Screen = 1
}

/// <summary>
/// WebIDL enum MakeupGainOptions。定义于 Web Audio API 1.1。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-audio-api/#enumdef-makeupgainoptions">Web Audio API 1.1: 1.19 The DynamicsCompressorNode Interface</see>
/// </remarks>
[String]
[ESName("MakeupGainOptions")]
public enum MakeupGainOptions
{
    /// <summary>
    /// JavaScript 字符串取值 “automatic”；属于 MakeupGainOptions 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-makeupgainoptions-automatic">Web Audio API 1.1: 1.19 The DynamicsCompressorNode Interface</see>
    /// </remarks>
    [ESName("automatic")]
    Automatic = 0
}

/// <summary>
/// WebIDL enum MediaDecodingType。定义于 Media Capabilities。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/media-capabilities/#enumdef-mediadecodingtype">Media Capabilities: 2.1.2 MediaDecodingType</see>
/// </remarks>
[String]
[ESName("MediaDecodingType")]
public enum MediaDecodingType
{
    /// <summary>
    /// JavaScript 字符串取值 “file”；属于 MediaDecodingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-capabilities/#dom-mediadecodingtype-file">Media Capabilities: 2.1.2 MediaDecodingType</see>
    /// </remarks>
    [ESName("file")]
    File = 0,

    /// <summary>
    /// JavaScript 字符串取值 “media-source”；属于 MediaDecodingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-capabilities/#dom-mediadecodingtype-media-source">Media Capabilities: 2.1.2 MediaDecodingType</see>
    /// </remarks>
    [ESName("media-source")]
    MediaSource = 1,

    /// <summary>
    /// JavaScript 字符串取值 “webrtc”；属于 MediaDecodingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-capabilities/#dom-mediadecodingtype-webrtc">Media Capabilities: 2.1.2 MediaDecodingType</see>
    /// </remarks>
    [ESName("webrtc")]
    Webrtc = 2
}

/// <summary>
/// WebIDL enum MediaDeviceKind。定义于 Media Capture and Streams。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-main/#dom-mediadevicekind">Media Capture and Streams: 9.3 Device Info</see>
/// </remarks>
[String]
[ESName("MediaDeviceKind")]
public enum MediaDeviceKind
{
    /// <summary>
    /// JavaScript 字符串取值 “audioinput”；属于 MediaDeviceKind 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-main/#idl-def-MediaDeviceKind.audioinput">Media Capture and Streams: 9.3 Device Info</see>
    /// </remarks>
    [ESName("audioinput")]
    Audioinput = 0,

    /// <summary>
    /// JavaScript 字符串取值 “audiooutput”；属于 MediaDeviceKind 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-main/#idl-def-MediaDeviceKind.audiooutput">Media Capture and Streams: 9.3 Device Info</see>
    /// </remarks>
    [ESName("audiooutput")]
    Audiooutput = 1,

    /// <summary>
    /// JavaScript 字符串取值 “videoinput”；属于 MediaDeviceKind 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-main/#idl-def-MediaDeviceKind.videoinput">Media Capture and Streams: 9.3 Device Info</see>
    /// </remarks>
    [ESName("videoinput")]
    Videoinput = 2
}

/// <summary>
/// WebIDL enum MediaEncodingType。定义于 Media Capabilities。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/media-capabilities/#enumdef-mediaencodingtype">Media Capabilities: 2.1.3 MediaEncodingType</see>
/// </remarks>
[String]
[ESName("MediaEncodingType")]
public enum MediaEncodingType
{
    /// <summary>
    /// JavaScript 字符串取值 “record”；属于 MediaEncodingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-capabilities/#dom-mediaencodingtype-record">Media Capabilities: 2.1.3 MediaEncodingType</see>
    /// </remarks>
    [ESName("record")]
    Record = 0,

    /// <summary>
    /// JavaScript 字符串取值 “webrtc”；属于 MediaEncodingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-capabilities/#dom-mediaencodingtype-webrtc">Media Capabilities: 2.1.3 MediaEncodingType</see>
    /// </remarks>
    [ESName("webrtc")]
    Webrtc = 1
}

/// <summary>
/// WebIDL enum MediaKeyMessageType。定义于 Encrypted Media Extensions。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeymessagetype">Encrypted Media Extensions: 6.4 MediaKeyMessageEvent</see>
/// </remarks>
[String]
[ESName("MediaKeyMessageType")]
public enum MediaKeyMessageType
{
    /// <summary>
    /// JavaScript 字符串取值 “license-request”；属于 MediaKeyMessageType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeymessagetype-license-request">Encrypted Media Extensions: 6.4 MediaKeyMessageEvent</see>
    /// </remarks>
    [ESName("license-request")]
    LicenseRequest = 0,

    /// <summary>
    /// JavaScript 字符串取值 “license-renewal”；属于 MediaKeyMessageType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeymessagetype-license-renewal">Encrypted Media Extensions: 6.4 MediaKeyMessageEvent</see>
    /// </remarks>
    [ESName("license-renewal")]
    LicenseRenewal = 1,

    /// <summary>
    /// JavaScript 字符串取值 “license-release”；属于 MediaKeyMessageType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeymessagetype-license-release">Encrypted Media Extensions: 6.4 MediaKeyMessageEvent</see>
    /// </remarks>
    [ESName("license-release")]
    LicenseRelease = 2,

    /// <summary>
    /// JavaScript 字符串取值 “individualization-request”；属于 MediaKeyMessageType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeymessagetype-individualization-request">Encrypted Media Extensions: 6.4 MediaKeyMessageEvent</see>
    /// </remarks>
    [ESName("individualization-request")]
    IndividualizationRequest = 3
}

/// <summary>
/// WebIDL enum MediaKeySessionClosedReason。定义于 Encrypted Media Extensions。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeysessionclosedreason">Encrypted Media Extensions: 6 MediaKeySession Interface</see>
/// </remarks>
[String]
[ESName("MediaKeySessionClosedReason")]
public enum MediaKeySessionClosedReason
{
    /// <summary>
    /// JavaScript 字符串取值 “internal-error”；属于 MediaKeySessionClosedReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeysessionclosedreason-internal-error">Encrypted Media Extensions: 6 MediaKeySession Interface</see>
    /// </remarks>
    [ESName("internal-error")]
    InternalError = 0,

    /// <summary>
    /// JavaScript 字符串取值 “closed-by-application”；属于 MediaKeySessionClosedReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeysessionclosedreason-closed-by-application">Encrypted Media Extensions: 6 MediaKeySession Interface</see>
    /// </remarks>
    [ESName("closed-by-application")]
    ClosedByApplication = 1,

    /// <summary>
    /// JavaScript 字符串取值 “release-acknowledged”；属于 MediaKeySessionClosedReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeysessionclosedreason-release-acknowledged">Encrypted Media Extensions: 6 MediaKeySession Interface</see>
    /// </remarks>
    [ESName("release-acknowledged")]
    ReleaseAcknowledged = 2,

    /// <summary>
    /// JavaScript 字符串取值 “hardware-context-reset”；属于 MediaKeySessionClosedReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeysessionclosedreason-hardware-context-reset">Encrypted Media Extensions: 6 MediaKeySession Interface</see>
    /// </remarks>
    [ESName("hardware-context-reset")]
    HardwareContextReset = 3,

    /// <summary>
    /// JavaScript 字符串取值 “resource-evicted”；属于 MediaKeySessionClosedReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeysessionclosedreason-resource-evicted">Encrypted Media Extensions: 6 MediaKeySession Interface</see>
    /// </remarks>
    [ESName("resource-evicted")]
    ResourceEvicted = 4
}

/// <summary>
/// WebIDL enum MediaKeySessionType。定义于 Encrypted Media Extensions。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeysessiontype">Encrypted Media Extensions: 5 MediaKeys Interface</see>
/// </remarks>
[String]
[ESName("MediaKeySessionType")]
public enum MediaKeySessionType
{
    /// <summary>
    /// JavaScript 字符串取值 “temporary”；属于 MediaKeySessionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeysessiontype-temporary">Encrypted Media Extensions: 5 MediaKeys Interface</see>
    /// </remarks>
    [ESName("temporary")]
    Temporary = 0,

    /// <summary>
    /// JavaScript 字符串取值 “persistent-license”；属于 MediaKeySessionType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeysessiontype-persistent-license">Encrypted Media Extensions: 5 MediaKeys Interface</see>
    /// </remarks>
    [ESName("persistent-license")]
    PersistentLicense = 1
}

/// <summary>
/// WebIDL enum MediaKeyStatus。定义于 Encrypted Media Extensions。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeystatus">Encrypted Media Extensions: 6.3 MediaKeyStatusMap Interface</see>
/// </remarks>
[String]
[ESName("MediaKeyStatus")]
public enum MediaKeyStatus
{
    /// <summary>
    /// JavaScript 字符串取值 “usable”；属于 MediaKeyStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeystatus-usable">Encrypted Media Extensions: 6.3 MediaKeyStatusMap Interface</see>
    /// </remarks>
    [ESName("usable")]
    Usable = 0,

    /// <summary>
    /// JavaScript 字符串取值 “expired”；属于 MediaKeyStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeystatus-expired">Encrypted Media Extensions: 6.3 MediaKeyStatusMap Interface</see>
    /// </remarks>
    [ESName("expired")]
    Expired = 1,

    /// <summary>
    /// JavaScript 字符串取值 “released”；属于 MediaKeyStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeystatus-released">Encrypted Media Extensions: 6.3 MediaKeyStatusMap Interface</see>
    /// </remarks>
    [ESName("released")]
    Released = 2,

    /// <summary>
    /// JavaScript 字符串取值 “output-restricted”；属于 MediaKeyStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeystatus-output-restricted">Encrypted Media Extensions: 6.3 MediaKeyStatusMap Interface</see>
    /// </remarks>
    [ESName("output-restricted")]
    OutputRestricted = 3,

    /// <summary>
    /// JavaScript 字符串取值 “output-downscaled”；属于 MediaKeyStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeystatus-output-downscaled">Encrypted Media Extensions: 6.3 MediaKeyStatusMap Interface</see>
    /// </remarks>
    [ESName("output-downscaled")]
    OutputDownscaled = 4,

    /// <summary>
    /// JavaScript 字符串取值 “usable-in-future”；属于 MediaKeyStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeystatus-usable-in-future">Encrypted Media Extensions: 6.3 MediaKeyStatusMap Interface</see>
    /// </remarks>
    [ESName("usable-in-future")]
    UsableInFuture = 5,

    /// <summary>
    /// JavaScript 字符串取值 “status-pending”；属于 MediaKeyStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeystatus-status-pending">Encrypted Media Extensions: 6.3 MediaKeyStatusMap Interface</see>
    /// </remarks>
    [ESName("status-pending")]
    StatusPending = 6,

    /// <summary>
    /// JavaScript 字符串取值 “internal-error”；属于 MediaKeyStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeystatus-internal-error">Encrypted Media Extensions: 6.3 MediaKeyStatusMap Interface</see>
    /// </remarks>
    [ESName("internal-error")]
    InternalError = 7
}

/// <summary>
/// WebIDL enum MediaKeysRequirement。定义于 Encrypted Media Extensions。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeysrequirement">Encrypted Media Extensions: 3.3 MediaKeySystemConfiguration dictionary</see>
/// </remarks>
[String]
[ESName("MediaKeysRequirement")]
public enum MediaKeysRequirement
{
    /// <summary>
    /// JavaScript 字符串取值 “required”；属于 MediaKeysRequirement 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeysrequirement-required">Encrypted Media Extensions: 3.3 MediaKeySystemConfiguration dictionary</see>
    /// </remarks>
    [ESName("required")]
    Required = 0,

    /// <summary>
    /// JavaScript 字符串取值 “optional”；属于 MediaKeysRequirement 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeysrequirement-optional">Encrypted Media Extensions: 3.3 MediaKeySystemConfiguration dictionary</see>
    /// </remarks>
    [ESName("optional")]
    Optional = 1,

    /// <summary>
    /// JavaScript 字符串取值 “not-allowed”；属于 MediaKeysRequirement 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/encrypted-media/#dom-mediakeysrequirement-not-allowed">Encrypted Media Extensions: 3.3 MediaKeySystemConfiguration dictionary</see>
    /// </remarks>
    [ESName("not-allowed")]
    NotAllowed = 2
}

/// <summary>
/// The setActionHandler() method of the MediaSession interface sets a handler for a media session action. These actions let a web app receive notifications when the user engages a device&apos;s built-in physical or onscreen media controls, such as play, stop, or seek buttons.
/// </summary>
/// <remarks>
/// <see href="https://developer.mozilla.org/en-US/docs/Web/API/MediaSession/setActionHandler">MDN Web Docs: MediaSessionAction</see>
/// </remarks>
[String]
[ESName("MediaSessionAction")]
public enum MediaSessionAction
{
    /// <summary>
    /// JavaScript 字符串取值 “play”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-play">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("play")]
    Play = 0,

    /// <summary>
    /// JavaScript 字符串取值 “pause”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-pause">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("pause")]
    Pause = 1,

    /// <summary>
    /// JavaScript 字符串取值 “seekbackward”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-seekbackward">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("seekbackward")]
    Seekbackward = 2,

    /// <summary>
    /// JavaScript 字符串取值 “seekforward”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-seekforward">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("seekforward")]
    Seekforward = 3,

    /// <summary>
    /// JavaScript 字符串取值 “previoustrack”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-previoustrack">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("previoustrack")]
    Previoustrack = 4,

    /// <summary>
    /// JavaScript 字符串取值 “nexttrack”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-nexttrack">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("nexttrack")]
    Nexttrack = 5,

    /// <summary>
    /// JavaScript 字符串取值 “skipad”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-skipad">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("skipad")]
    Skipad = 6,

    /// <summary>
    /// JavaScript 字符串取值 “stop”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-stop">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("stop")]
    Stop = 7,

    /// <summary>
    /// JavaScript 字符串取值 “seekto”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-seekto">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("seekto")]
    Seekto = 8,

    /// <summary>
    /// JavaScript 字符串取值 “togglemicrophone”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-togglemicrophone">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("togglemicrophone")]
    Togglemicrophone = 9,

    /// <summary>
    /// JavaScript 字符串取值 “togglecamera”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-togglecamera">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("togglecamera")]
    Togglecamera = 10,

    /// <summary>
    /// JavaScript 字符串取值 “togglescreenshare”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-togglescreenshare">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("togglescreenshare")]
    Togglescreenshare = 11,

    /// <summary>
    /// JavaScript 字符串取值 “hangup”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-hangup">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("hangup")]
    Hangup = 12,

    /// <summary>
    /// JavaScript 字符串取值 “previousslide”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-previousslide">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("previousslide")]
    Previousslide = 13,

    /// <summary>
    /// JavaScript 字符串取值 “nextslide”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-nextslide">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("nextslide")]
    Nextslide = 14,

    /// <summary>
    /// JavaScript 字符串取值 “enterpictureinpicture”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-enterpictureinpicture">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("enterpictureinpicture")]
    Enterpictureinpicture = 15,

    /// <summary>
    /// JavaScript 字符串取值 “voiceactivity”；属于 MediaSessionAction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionaction-voiceactivity">Media Session: 4.4 Actions</see>
    /// </remarks>
    [ESName("voiceactivity")]
    Voiceactivity = 16
}

/// <summary>
/// WebIDL enum MediaSessionEnterPictureInPictureReason。定义于 Media Session。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediasession/#enumdef-mediasessionenterpictureinpicturereason">Media Session: 5 The MediaSession interface</see>
/// </remarks>
[String]
[ESName("MediaSessionEnterPictureInPictureReason")]
public enum MediaSessionEnterPictureInPictureReason
{
    /// <summary>
    /// JavaScript 字符串取值 “other”；属于 MediaSessionEnterPictureInPictureReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionenterpictureinpicturereason-other">Media Session: 10. The MediaSessionActionDetails dictionary</see>
    /// </remarks>
    [ESName("other")]
    Other = 0,

    /// <summary>
    /// JavaScript 字符串取值 “useraction”；属于 MediaSessionEnterPictureInPictureReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionenterpictureinpicturereason-useraction">Media Session: 10. The MediaSessionActionDetails dictionary</see>
    /// </remarks>
    [ESName("useraction")]
    Useraction = 1,

    /// <summary>
    /// JavaScript 字符串取值 “contentoccluded”；属于 MediaSessionEnterPictureInPictureReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionenterpictureinpicturereason-contentoccluded">Media Session: 10. The MediaSessionActionDetails dictionary</see>
    /// </remarks>
    [ESName("contentoccluded")]
    Contentoccluded = 2
}

/// <summary>
/// WebIDL enum MediaSessionPlaybackState。定义于 Media Session。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediasession/#enumdef-mediasessionplaybackstate">Media Session: 5 The MediaSession interface</see>
/// </remarks>
[String]
[ESName("MediaSessionPlaybackState")]
public enum MediaSessionPlaybackState
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 MediaSessionPlaybackState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionplaybackstate-none">Media Session: 5 The MediaSession interface</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “paused”；属于 MediaSessionPlaybackState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionplaybackstate-paused">Media Session: 5 The MediaSession interface</see>
    /// </remarks>
    [ESName("paused")]
    Paused = 1,

    /// <summary>
    /// JavaScript 字符串取值 “playing”；属于 MediaSessionPlaybackState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediasession/#dom-mediasessionplaybackstate-playing">Media Session: 5 The MediaSession interface</see>
    /// </remarks>
    [ESName("playing")]
    Playing = 2
}

/// <summary>
/// WebIDL enum MediaStreamTrackState。定义于 Media Capture and Streams。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-main/#dom-mediastreamtrackstate">Media Capture and Streams: 4.3.3 Interface Definition</see>
/// </remarks>
[String]
[ESName("MediaStreamTrackState")]
public enum MediaStreamTrackState
{
    /// <summary>
    /// JavaScript 字符串取值 “live”；属于 MediaStreamTrackState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-main/#idl-def-MediaStreamTrackState.live">Media Capture and Streams: 4.3.3 Interface Definition</see>
    /// </remarks>
    [ESName("live")]
    Live = 0,

    /// <summary>
    /// JavaScript 字符串取值 “ended”；属于 MediaStreamTrackState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-main/#idl-def-MediaStreamTrackState.ended">Media Capture and Streams: 4.3.3 Interface Definition</see>
    /// </remarks>
    [ESName("ended")]
    Ended = 1
}

/// <summary>
/// WebIDL enum MeteringMode。定义于 MediaStream Image Capture。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-image/#enumdef-meteringmode">MediaStream Image Capture: 11. MeteringMode</see>
/// </remarks>
[String]
[ESName("MeteringMode")]
public enum MeteringMode
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 MeteringMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-image/#dom-meteringmode-none">MediaStream Image Capture: 11.1 Values</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “manual”；属于 MeteringMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-image/#dom-meteringmode-manual">MediaStream Image Capture: 11.1 Values</see>
    /// </remarks>
    [ESName("manual")]
    Manual = 1,

    /// <summary>
    /// JavaScript 字符串取值 “single-shot”；属于 MeteringMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-image/#dom-meteringmode-single-shot">MediaStream Image Capture: 11.1 Values</see>
    /// </remarks>
    [ESName("single-shot")]
    SingleShot = 2,

    /// <summary>
    /// JavaScript 字符串取值 “continuous”；属于 MeteringMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-image/#dom-meteringmode-continuous">MediaStream Image Capture: 11.1 Values</see>
    /// </remarks>
    [ESName("continuous")]
    Continuous = 3
}

/// <summary>
/// WebIDL enum MockCapturePromptResult。定义于 Media Capture Automation。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-automation/#dom-mockcapturepromptresult">Media Capture Automation: 3.1.1 Set capture prompt result</see>
/// </remarks>
[String]
[ESName("MockCapturePromptResult")]
public enum MockCapturePromptResult
{
    /// <summary>
    /// JavaScript 字符串取值 “granted”；属于 MockCapturePromptResult 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-automation/#dom-mockcapturepromptresult-granted">Media Capture Automation: 3.1.1 Set capture prompt result</see>
    /// </remarks>
    [ESName("granted")]
    Granted = 0,

    /// <summary>
    /// JavaScript 字符串取值 “denied”；属于 MockCapturePromptResult 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-automation/#dom-mockcapturepromptresult-denied">Media Capture Automation: 3.1.1 Set capture prompt result</see>
    /// </remarks>
    [ESName("denied")]
    Denied = 1
}

/// <summary>
/// WebIDL enum MonitorTypeSurfacesEnum。定义于 Screen Capture。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-screen-share/#dom-monitortypesurfacesenum">Screen Capture: 5.4.8 MonitorTypeSurfacesEnum</see>
/// </remarks>
[String]
[ESName("MonitorTypeSurfacesEnum")]
public enum MonitorTypeSurfacesEnum
{
    /// <summary>
    /// JavaScript 字符串取值 “include”；属于 MonitorTypeSurfacesEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-MonitorTypeSurfacesEnum.include">Screen Capture: 5.4.8 MonitorTypeSurfacesEnum</see>
    /// </remarks>
    [ESName("include")]
    Include = 0,

    /// <summary>
    /// JavaScript 字符串取值 “exclude”；属于 MonitorTypeSurfacesEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-MonitorTypeSurfacesEnum.exclude">Screen Capture: 5.4.8 MonitorTypeSurfacesEnum</see>
    /// </remarks>
    [ESName("exclude")]
    Exclude = 1
}

/// <summary>
/// WebIDL enum NavigationFocusReset。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/nav-history-apis.html#navigationfocusreset">HTML Standard: 7.2.6.10.1 The NavigateEvent interface</see>
/// </remarks>
[String]
[ESName("NavigationFocusReset")]
public enum NavigationFocusReset
{
    /// <summary>
    /// JavaScript 字符串取值 “after-transition”；属于 NavigationFocusReset 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/nav-history-apis.html#dom-navigationfocusreset-after-transition">HTML Standard: 7.2.6.10.1 The NavigateEvent interface</see>
    /// </remarks>
    [ESName("after-transition")]
    AfterTransition = 0,

    /// <summary>
    /// JavaScript 字符串取值 “manual”；属于 NavigationFocusReset 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/nav-history-apis.html#dom-navigationfocusreset-manual">HTML Standard: 7.2.6.10.1 The NavigateEvent interface</see>
    /// </remarks>
    [ESName("manual")]
    Manual = 1
}

/// <summary>
/// WebIDL enum NavigationHistoryBehavior。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/nav-history-apis.html#navigationhistorybehavior">HTML Standard: 7.2.6.2 The Navigation interface</see>
/// </remarks>
[String]
[ESName("NavigationHistoryBehavior")]
public enum NavigationHistoryBehavior
{
    /// <summary>
    /// JavaScript 字符串取值 “auto”；属于 NavigationHistoryBehavior 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/browsing-the-web.html#navigationhistorybehavior-auto">HTML Standard: 7.4.2.1 Supporting concepts</see>
    /// </remarks>
    [ESName("auto")]
    Auto = 0,

    /// <summary>
    /// JavaScript 字符串取值 “push”；属于 NavigationHistoryBehavior 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/browsing-the-web.html#navigationhistorybehavior-push">HTML Standard: 7.4.2.1 Supporting concepts</see>
    /// </remarks>
    [ESName("push")]
    Push = 1,

    /// <summary>
    /// JavaScript 字符串取值 “replace”；属于 NavigationHistoryBehavior 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/browsing-the-web.html#navigationhistorybehavior-replace">HTML Standard: 7.4.2.1 Supporting concepts</see>
    /// </remarks>
    [ESName("replace")]
    Replace = 2
}

/// <summary>
/// WebIDL enum NavigationScrollBehavior。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/nav-history-apis.html#navigationscrollbehavior">HTML Standard: 7.2.6.10.1 The NavigateEvent interface</see>
/// </remarks>
[String]
[ESName("NavigationScrollBehavior")]
public enum NavigationScrollBehavior
{
    /// <summary>
    /// JavaScript 字符串取值 “after-transition”；属于 NavigationScrollBehavior 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/nav-history-apis.html#dom-navigationscrollbehavior-after-transition">HTML Standard: 7.2.6.10.1 The NavigateEvent interface</see>
    /// </remarks>
    [ESName("after-transition")]
    AfterTransition = 0,

    /// <summary>
    /// JavaScript 字符串取值 “manual”；属于 NavigationScrollBehavior 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/nav-history-apis.html#dom-navigationscrollbehavior-manual">HTML Standard: 7.2.6.10.1 The NavigateEvent interface</see>
    /// </remarks>
    [ESName("manual")]
    Manual = 1
}

/// <summary>
/// WebIDL enum NavigationTimingType。定义于 Navigation Timing Level 2。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/navigation-timing/#enumdef-navigationtimingtype">Navigation Timing Level 2: 3.3.1 The NavigationTimingType enum</see>
/// </remarks>
[String]
[ESName("NavigationTimingType")]
public enum NavigationTimingType
{
    /// <summary>
    /// JavaScript 字符串取值 “navigate”；属于 NavigationTimingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/navigation-timing/#dom-navigationtimingtype-navigate">Navigation Timing Level 2: 3.3.1 The NavigationTimingType enum</see>
    /// </remarks>
    [ESName("navigate")]
    Navigate = 0,

    /// <summary>
    /// JavaScript 字符串取值 “reload”；属于 NavigationTimingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/navigation-timing/#dom-navigationtimingtype-reload">Navigation Timing Level 2: 3.3.1 The NavigationTimingType enum</see>
    /// </remarks>
    [ESName("reload")]
    Reload = 1,

    /// <summary>
    /// JavaScript 字符串取值 “back_forward”；属于 NavigationTimingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/navigation-timing/#dom-navigationtimingtype-back_forward">Navigation Timing Level 2: 3.3.1 The NavigationTimingType enum</see>
    /// </remarks>
    [ESName("back_forward")]
    BackForward = 2
}

/// <summary>
/// WebIDL enum NavigationType。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/nav-history-apis.html#navigationtype">HTML Standard: 7.2.6.3 Core infrastructure</see>
/// </remarks>
[String]
[ESName("NavigationType")]
public enum NavigationType
{
    /// <summary>
    /// JavaScript 字符串取值 “push”；属于 NavigationType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/nav-history-apis.html#dom-navigationtype-push">HTML Standard: 7.2.6.3 Core infrastructure</see>
    /// </remarks>
    [ESName("push")]
    Push = 0,

    /// <summary>
    /// JavaScript 字符串取值 “replace”；属于 NavigationType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/nav-history-apis.html#dom-navigationtype-replace">HTML Standard: 7.2.6.3 Core infrastructure</see>
    /// </remarks>
    [ESName("replace")]
    Replace = 1,

    /// <summary>
    /// JavaScript 字符串取值 “reload”；属于 NavigationType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/nav-history-apis.html#dom-navigationtype-reload">HTML Standard: 7.2.6.3 Core infrastructure</see>
    /// </remarks>
    [ESName("reload")]
    Reload = 2,

    /// <summary>
    /// JavaScript 字符串取值 “traverse”；属于 NavigationType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/nav-history-apis.html#dom-navigationtype-traverse">HTML Standard: 7.2.6.3 Core infrastructure</see>
    /// </remarks>
    [ESName("traverse")]
    Traverse = 3
}

/// <summary>
/// WebIDL enum NotificationDirection。定义于 Notifications API Standard。
/// </summary>
/// <remarks>
/// <see href="https://notifications.spec.whatwg.org/#enumdef-notificationdirection">Notifications API Standard: 3 API</see>
/// </remarks>
[String]
[ESName("NotificationDirection")]
public enum NotificationDirection
{
    /// <summary>
    /// JavaScript 字符串取值 “auto”；属于 NotificationDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://notifications.spec.whatwg.org/#dom-notificationdirection-auto">Notifications API Standard: 3 API</see>
    /// </remarks>
    [ESName("auto")]
    Auto = 0,

    /// <summary>
    /// JavaScript 字符串取值 “ltr”；属于 NotificationDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://notifications.spec.whatwg.org/#dom-notificationdirection-ltr">Notifications API Standard: 3 API</see>
    /// </remarks>
    [ESName("ltr")]
    Ltr = 1,

    /// <summary>
    /// JavaScript 字符串取值 “rtl”；属于 NotificationDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://notifications.spec.whatwg.org/#dom-notificationdirection-rtl">Notifications API Standard: 3 API</see>
    /// </remarks>
    [ESName("rtl")]
    Rtl = 2
}

/// <summary>
/// WebIDL enum NotificationPermission。定义于 Notifications API Standard。
/// </summary>
/// <remarks>
/// <see href="https://notifications.spec.whatwg.org/#enumdef-notificationpermission">Notifications API Standard: 3 API</see>
/// </remarks>
[String]
[ESName("NotificationPermission")]
public enum NotificationPermission
{
    /// <summary>
    /// JavaScript 字符串取值 “default”；属于 NotificationPermission 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://notifications.spec.whatwg.org/#dom-notificationpermission-default">Notifications API Standard: 3 API</see>
    /// </remarks>
    [ESName("default")]
    Default = 0,

    /// <summary>
    /// JavaScript 字符串取值 “denied”；属于 NotificationPermission 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://notifications.spec.whatwg.org/#dom-notificationpermission-denied">Notifications API Standard: 3 API</see>
    /// </remarks>
    [ESName("denied")]
    Denied = 1,

    /// <summary>
    /// JavaScript 字符串取值 “granted”；属于 NotificationPermission 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://notifications.spec.whatwg.org/#dom-notificationpermission-granted">Notifications API Standard: 3 API</see>
    /// </remarks>
    [ESName("granted")]
    Granted = 2
}

/// <summary>
/// WebIDL enum OTPCredentialTransportType。定义于 WebOTP API。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/web-otp/#enumdef-otpcredentialtransporttype">WebOTP API: 2.4 OTPCredentialTransportType</see>
/// </remarks>
[String]
[ESName("OTPCredentialTransportType")]
public enum OTPCredentialTransportType
{
    /// <summary>
    /// JavaScript 字符串取值 “sms”；属于 OTPCredentialTransportType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/web-otp/#dom-otpcredentialtransporttype-sms">WebOTP API: 2.4 OTPCredentialTransportType</see>
    /// </remarks>
    [ESName("sms")]
    Sms = 0
}

/// <summary>
/// WebIDL enum OffscreenRenderingContextId。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/canvas.html#offscreenrenderingcontextid">HTML Standard: 4.12.5.3 The OffscreenCanvas interface</see>
/// </remarks>
[String]
[ESName("OffscreenRenderingContextId")]
public enum OffscreenRenderingContextId
{
    /// <summary>
    /// JavaScript 字符串取值 “2d”；属于 OffscreenRenderingContextId 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: OffscreenRenderingContextId.2d</see>
    /// </remarks>
    [ESName("2d")]
    _2d = 0,

    /// <summary>
    /// JavaScript 字符串取值 “bitmaprenderer”；属于 OffscreenRenderingContextId 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: OffscreenRenderingContextId.bitmaprenderer</see>
    /// </remarks>
    [ESName("bitmaprenderer")]
    Bitmaprenderer = 1,

    /// <summary>
    /// JavaScript 字符串取值 “webgl”；属于 OffscreenRenderingContextId 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: OffscreenRenderingContextId.webgl</see>
    /// </remarks>
    [ESName("webgl")]
    Webgl = 2,

    /// <summary>
    /// JavaScript 字符串取值 “webgl2”；属于 OffscreenRenderingContextId 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: OffscreenRenderingContextId.webgl2</see>
    /// </remarks>
    [ESName("webgl2")]
    Webgl2 = 3,

    /// <summary>
    /// JavaScript 字符串取值 “webgpu”；属于 OffscreenRenderingContextId 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: OffscreenRenderingContextId.webgpu</see>
    /// </remarks>
    [ESName("webgpu")]
    Webgpu = 4
}

/// <summary>
/// WebIDL enum OpaqueProperty。定义于 Fenced Frame。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/fenced-frame/#enumdef-opaqueproperty">Fenced Frame: 2.3.5 The FencedFrameConfig interface</see>
/// </remarks>
[String]
[ESName("OpaqueProperty")]
public enum OpaqueProperty
{
    /// <summary>
    /// JavaScript 字符串取值 “opaque”；属于 OpaqueProperty 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/fenced-frame/#dom-opaqueproperty-opaque">Fenced Frame: 2.3.5 The FencedFrameConfig interface</see>
    /// </remarks>
    [ESName("opaque")]
    Opaque = 0
}

/// <summary>
/// WebIDL enum OperationType。定义于 Private State Token API。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/trust-token-api/#enumdef-operationtype">Private State Token API: Private State Token API</see>
/// </remarks>
[String]
[ESName("OperationType")]
public enum OperationType
{
    /// <summary>
    /// JavaScript 字符串取值 “token-request”；属于 OperationType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/trust-token-api/#dom-operationtype-token-request">Private State Token API: Private State Token API</see>
    /// </remarks>
    [ESName("token-request")]
    TokenRequest = 0,

    /// <summary>
    /// JavaScript 字符串取值 “send-redemption-record”；属于 OperationType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/trust-token-api/#dom-operationtype-send-redemption-record">Private State Token API: Private State Token API</see>
    /// </remarks>
    [ESName("send-redemption-record")]
    SendRedemptionRecord = 1,

    /// <summary>
    /// JavaScript 字符串取值 “token-redemption”；属于 OperationType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/trust-token-api/#dom-operationtype-token-redemption">Private State Token API: Private State Token API</see>
    /// </remarks>
    [ESName("token-redemption")]
    TokenRedemption = 2
}

/// <summary>
/// WebIDL enum OpusApplication。定义于 Opus WebCodecs Registration。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/opus_codec_registration.html#enumdef-opusapplication">Opus WebCodecs Registration: 6.4 OpusApplication</see>
/// </remarks>
[String]
[ESName("OpusApplication")]
public enum OpusApplication
{
    /// <summary>
    /// JavaScript 字符串取值 “voip”；属于 OpusApplication 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/opus_codec_registration.html#dom-opusapplication-voip">Opus WebCodecs Registration: 6.4 OpusApplication</see>
    /// </remarks>
    [ESName("voip")]
    Voip = 0,

    /// <summary>
    /// JavaScript 字符串取值 “audio”；属于 OpusApplication 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/opus_codec_registration.html#dom-opusapplication-audio">Opus WebCodecs Registration: 6.4 OpusApplication</see>
    /// </remarks>
    [ESName("audio")]
    Audio = 1,

    /// <summary>
    /// JavaScript 字符串取值 “lowdelay”；属于 OpusApplication 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/opus_codec_registration.html#dom-opusapplication-lowdelay">Opus WebCodecs Registration: 6.4 OpusApplication</see>
    /// </remarks>
    [ESName("lowdelay")]
    Lowdelay = 2
}

/// <summary>
/// WebIDL enum OpusBitstreamFormat。定义于 Opus WebCodecs Registration。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/opus_codec_registration.html#enumdef-opusbitstreamformat">Opus WebCodecs Registration: 6.2 OpusBitstreamFormat</see>
/// </remarks>
[String]
[ESName("OpusBitstreamFormat")]
public enum OpusBitstreamFormat
{
    /// <summary>
    /// JavaScript 字符串取值 “opus”；属于 OpusBitstreamFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/opus_codec_registration.html#dom-opusbitstreamformat-opus">Opus WebCodecs Registration: 6.2 OpusBitstreamFormat</see>
    /// </remarks>
    [ESName("opus")]
    Opus = 0,

    /// <summary>
    /// JavaScript 字符串取值 “ogg”；属于 OpusBitstreamFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/opus_codec_registration.html#dom-opusbitstreamformat-ogg">Opus WebCodecs Registration: 6.2 OpusBitstreamFormat</see>
    /// </remarks>
    [ESName("ogg")]
    Ogg = 1
}

/// <summary>
/// WebIDL enum OpusSignal。定义于 Opus WebCodecs Registration。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/opus_codec_registration.html#enumdef-opussignal">Opus WebCodecs Registration: 6.3 OpusSignal</see>
/// </remarks>
[String]
[ESName("OpusSignal")]
public enum OpusSignal
{
    /// <summary>
    /// JavaScript 字符串取值 “auto”；属于 OpusSignal 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/opus_codec_registration.html#dom-opussignal-auto">Opus WebCodecs Registration: 6.3 OpusSignal</see>
    /// </remarks>
    [ESName("auto")]
    Auto = 0,

    /// <summary>
    /// JavaScript 字符串取值 “music”；属于 OpusSignal 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/opus_codec_registration.html#dom-opussignal-music">Opus WebCodecs Registration: 6.3 OpusSignal</see>
    /// </remarks>
    [ESName("music")]
    Music = 1,

    /// <summary>
    /// JavaScript 字符串取值 “voice”；属于 OpusSignal 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/opus_codec_registration.html#dom-opussignal-voice">Opus WebCodecs Registration: 6.3 OpusSignal</see>
    /// </remarks>
    [ESName("voice")]
    Voice = 2
}

/// <summary>
/// WebIDL enum OrientationLockType。定义于 Screen Orientation。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/screen-orientation/#dom-orientationlocktype">Screen Orientation: 6 OrientationLockType enum</see>
/// </remarks>
[String]
[ESName("OrientationLockType")]
public enum OrientationLockType
{
    /// <summary>
    /// JavaScript 字符串取值 “any”；属于 OrientationLockType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/screen-orientation/#dom-orientationlocktype-any">Screen Orientation: 6 OrientationLockType enum</see>
    /// </remarks>
    [ESName("any")]
    Any = 0,

    /// <summary>
    /// JavaScript 字符串取值 “natural”；属于 OrientationLockType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/screen-orientation/#dom-orientationlocktype-natural">Screen Orientation: 6 OrientationLockType enum</see>
    /// </remarks>
    [ESName("natural")]
    Natural = 1,

    /// <summary>
    /// JavaScript 字符串取值 “landscape”；属于 OrientationLockType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/screen-orientation/#dom-orientationlocktype-landscape">Screen Orientation: 6 OrientationLockType enum</see>
    /// </remarks>
    [ESName("landscape")]
    Landscape = 2,

    /// <summary>
    /// JavaScript 字符串取值 “portrait”；属于 OrientationLockType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/screen-orientation/#dom-orientationlocktype-portrait">Screen Orientation: 6 OrientationLockType enum</see>
    /// </remarks>
    [ESName("portrait")]
    Portrait = 3,

    /// <summary>
    /// JavaScript 字符串取值 “portrait-primary”；属于 OrientationLockType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/screen-orientation/#dom-orientationlocktype-portrait-primary">Screen Orientation: 6 OrientationLockType enum</see>
    /// </remarks>
    [ESName("portrait-primary")]
    PortraitPrimary = 4,

    /// <summary>
    /// JavaScript 字符串取值 “portrait-secondary”；属于 OrientationLockType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/screen-orientation/#dom-orientationlocktype-portrait-secondary">Screen Orientation: 6 OrientationLockType enum</see>
    /// </remarks>
    [ESName("portrait-secondary")]
    PortraitSecondary = 5,

    /// <summary>
    /// JavaScript 字符串取值 “landscape-primary”；属于 OrientationLockType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/screen-orientation/#dom-orientationlocktype-landscape-primary">Screen Orientation: 6 OrientationLockType enum</see>
    /// </remarks>
    [ESName("landscape-primary")]
    LandscapePrimary = 6,

    /// <summary>
    /// JavaScript 字符串取值 “landscape-secondary”；属于 OrientationLockType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/screen-orientation/#dom-orientationlocktype-landscape-secondary">Screen Orientation: 6 OrientationLockType enum</see>
    /// </remarks>
    [ESName("landscape-secondary")]
    LandscapeSecondary = 7
}

/// <summary>
/// WebIDL enum OrientationSensorLocalCoordinateSystem。定义于 Orientation Sensor。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/orientation-sensor/#enumdef-orientationsensorlocalcoordinatesystem">Orientation Sensor: 6.1 The OrientationSensor Interface</see>
/// </remarks>
[String]
[ESName("OrientationSensorLocalCoordinateSystem")]
public enum OrientationSensorLocalCoordinateSystem
{
    /// <summary>
    /// JavaScript 字符串取值 “device”；属于 OrientationSensorLocalCoordinateSystem 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/orientation-sensor/#dom-orientationsensorlocalcoordinatesystem-device">Orientation Sensor: 6.1 The OrientationSensor Interface</see>
    /// </remarks>
    [ESName("device")]
    Device = 0,

    /// <summary>
    /// JavaScript 字符串取值 “screen”；属于 OrientationSensorLocalCoordinateSystem 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/orientation-sensor/#dom-orientationsensorlocalcoordinatesystem-screen">Orientation Sensor: 6.1 The OrientationSensor Interface</see>
    /// </remarks>
    [ESName("screen")]
    Screen = 1
}

/// <summary>
/// WebIDL enum OrientationType。定义于 Screen Orientation。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/screen-orientation/#dom-orientationtype">Screen Orientation: 7 OrientationType enum</see>
/// </remarks>
[String]
[ESName("OrientationType")]
public enum OrientationType
{
    /// <summary>
    /// JavaScript 字符串取值 “portrait-primary”；属于 OrientationType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/screen-orientation/#dom-orientationtype-portrait-primary">Screen Orientation: 7 OrientationType enum</see>
    /// </remarks>
    [ESName("portrait-primary")]
    PortraitPrimary = 0,

    /// <summary>
    /// JavaScript 字符串取值 “portrait-secondary”；属于 OrientationType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/screen-orientation/#dom-orientationtype-portrait-secondary">Screen Orientation: 7 OrientationType enum</see>
    /// </remarks>
    [ESName("portrait-secondary")]
    PortraitSecondary = 1,

    /// <summary>
    /// JavaScript 字符串取值 “landscape-primary”；属于 OrientationType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/screen-orientation/#dom-orientationtype-landscape-primary">Screen Orientation: 7 OrientationType enum</see>
    /// </remarks>
    [ESName("landscape-primary")]
    LandscapePrimary = 2,

    /// <summary>
    /// JavaScript 字符串取值 “landscape-secondary”；属于 OrientationType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/screen-orientation/#dom-orientationtype-landscape-secondary">Screen Orientation: 7 OrientationType enum</see>
    /// </remarks>
    [ESName("landscape-secondary")]
    LandscapeSecondary = 3
}

/// <summary>
/// WebIDL enum OscillatorType。定义于 Web Audio API 1.1。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-audio-api/#enumdef-oscillatortype">Web Audio API 1.1: 1.26 The OscillatorNode Interface</see>
/// </remarks>
[String]
[ESName("OscillatorType")]
public enum OscillatorType
{
    /// <summary>
    /// JavaScript 字符串取值 “sine”；属于 OscillatorType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-oscillatortype-sine">Web Audio API 1.1: 1.26 The OscillatorNode Interface</see>
    /// </remarks>
    [ESName("sine")]
    Sine = 0,

    /// <summary>
    /// JavaScript 字符串取值 “square”；属于 OscillatorType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-oscillatortype-square">Web Audio API 1.1: 1.26 The OscillatorNode Interface</see>
    /// </remarks>
    [ESName("square")]
    Square = 1,

    /// <summary>
    /// JavaScript 字符串取值 “sawtooth”；属于 OscillatorType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-oscillatortype-sawtooth">Web Audio API 1.1: 1.26 The OscillatorNode Interface</see>
    /// </remarks>
    [ESName("sawtooth")]
    Sawtooth = 2,

    /// <summary>
    /// JavaScript 字符串取值 “triangle”；属于 OscillatorType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-oscillatortype-triangle">Web Audio API 1.1: 1.26 The OscillatorNode Interface</see>
    /// </remarks>
    [ESName("triangle")]
    Triangle = 3,

    /// <summary>
    /// JavaScript 字符串取值 “custom”；属于 OscillatorType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-oscillatortype-custom">Web Audio API 1.1: 1.26 The OscillatorNode Interface</see>
    /// </remarks>
    [ESName("custom")]
    Custom = 4
}

/// <summary>
/// WebIDL enum OverSampleType。定义于 Web Audio API 1.1。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-audio-api/#enumdef-oversampletype">Web Audio API 1.1: 1.31 The WaveShaperNode Interface</see>
/// </remarks>
[String]
[ESName("OverSampleType")]
public enum OverSampleType
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 OverSampleType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-oversampletype-none">Web Audio API 1.1: 1.31 The WaveShaperNode Interface</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “2x”；属于 OverSampleType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-oversampletype-2x">Web Audio API 1.1: 1.31 The WaveShaperNode Interface</see>
    /// </remarks>
    [ESName("2x")]
    _2x = 1,

    /// <summary>
    /// JavaScript 字符串取值 “4x”；属于 OverSampleType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-oversampletype-4x">Web Audio API 1.1: 1.31 The WaveShaperNode Interface</see>
    /// </remarks>
    [ESName("4x")]
    _4x = 2
}

/// <summary>
/// WebIDL enum PanningModelType。定义于 Web Audio API 1.1。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-audio-api/#enumdef-panningmodeltype">Web Audio API 1.1: 1.27 The PannerNode Interface</see>
/// </remarks>
[String]
[ESName("PanningModelType")]
public enum PanningModelType
{
    /// <summary>
    /// JavaScript 字符串取值 “equalpower”；属于 PanningModelType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-panningmodeltype-equalpower">Web Audio API 1.1: 1.27 The PannerNode Interface</see>
    /// </remarks>
    [ESName("equalpower")]
    Equalpower = 0,

    /// <summary>
    /// JavaScript 字符串取值 “HRTF”；属于 PanningModelType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-audio-api/#dom-panningmodeltype-hrtf">Web Audio API 1.1: 1.27 The PannerNode Interface</see>
    /// </remarks>
    [ESName("HRTF")]
    HRTF = 1
}

/// <summary>
/// WebIDL enum ParityType。定义于 WebSerial Standard。
/// </summary>
/// <remarks>
/// <see href="https://serial.spec.whatwg.org/#enumdef-paritytype">WebSerial Standard: 4.4.1.1 ParityType enum</see>
/// </remarks>
[String]
[ESName("ParityType")]
public enum ParityType
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 ParityType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://serial.spec.whatwg.org/#dom-paritytype-none">WebSerial Standard: 4.4.1.1 ParityType enum</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “even”；属于 ParityType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://serial.spec.whatwg.org/#dom-paritytype-even">WebSerial Standard: 4.4.1.1 ParityType enum</see>
    /// </remarks>
    [ESName("even")]
    Even = 1,

    /// <summary>
    /// JavaScript 字符串取值 “odd”；属于 ParityType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://serial.spec.whatwg.org/#dom-paritytype-odd">WebSerial Standard: 4.4.1.1 ParityType enum</see>
    /// </remarks>
    [ESName("odd")]
    Odd = 2
}

/// <summary>
/// WebIDL enum PaymentComplete。定义于 Payment Request API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/payment-request/#dom-paymentcomplete">Payment Request API: 12. PaymentComplete enum</see>
/// </remarks>
[String]
[ESName("PaymentComplete")]
public enum PaymentComplete
{
    /// <summary>
    /// JavaScript 字符串取值 “fail”；属于 PaymentComplete 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/payment-request/#dom-paymentcomplete-fail">Payment Request API: 12. PaymentComplete enum</see>
    /// </remarks>
    [ESName("fail")]
    Fail = 0,

    /// <summary>
    /// JavaScript 字符串取值 “success”；属于 PaymentComplete 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/payment-request/#dom-paymentcomplete-success">Payment Request API: 12. PaymentComplete enum</see>
    /// </remarks>
    [ESName("success")]
    Success = 1,

    /// <summary>
    /// JavaScript 字符串取值 “unknown”；属于 PaymentComplete 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/payment-request/#dom-paymentcomplete-unknown">Payment Request API: 12. PaymentComplete enum</see>
    /// </remarks>
    [ESName("unknown")]
    Unknown = 2
}

/// <summary>
/// WebIDL enum PaymentDelegation。定义于 Web-based Payment Handler API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/web-based-payment-handler/#dom-paymentdelegation">Web-based Payment Handler API: 4.3 PaymentDelegation enum</see>
/// </remarks>
[String]
[ESName("PaymentDelegation")]
public enum PaymentDelegation
{
    /// <summary>
    /// JavaScript 字符串取值 “shippingAddress”；属于 PaymentDelegation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/web-based-payment-handler/#dom-paymentdelegation-shippingaddress">Web-based Payment Handler API: 4.3 PaymentDelegation enum</see>
    /// </remarks>
    [ESName("shippingAddress")]
    ShippingAddress = 0,

    /// <summary>
    /// JavaScript 字符串取值 “payerName”；属于 PaymentDelegation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/web-based-payment-handler/#dom-paymentdelegation-payername">Web-based Payment Handler API: 4.3 PaymentDelegation enum</see>
    /// </remarks>
    [ESName("payerName")]
    PayerName = 1,

    /// <summary>
    /// JavaScript 字符串取值 “payerPhone”；属于 PaymentDelegation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/web-based-payment-handler/#dom-paymentdelegation-payerphone">Web-based Payment Handler API: 4.3 PaymentDelegation enum</see>
    /// </remarks>
    [ESName("payerPhone")]
    PayerPhone = 2,

    /// <summary>
    /// JavaScript 字符串取值 “payerEmail”；属于 PaymentDelegation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/web-based-payment-handler/#dom-paymentdelegation-payeremail">Web-based Payment Handler API: 4.3 PaymentDelegation enum</see>
    /// </remarks>
    [ESName("payerEmail")]
    PayerEmail = 3
}

/// <summary>
/// WebIDL enum PaymentShippingType。定义于 Payment Request API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/payment-request/#dom-paymentshippingtype">Payment Request API: 8 PaymentShippingType enum</see>
/// </remarks>
[String]
[ESName("PaymentShippingType")]
public enum PaymentShippingType
{
    /// <summary>
    /// JavaScript 字符串取值 “shipping”；属于 PaymentShippingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/payment-request/#dom-paymentshippingtype-shipping">Payment Request API: 8 PaymentShippingType enum</see>
    /// </remarks>
    [ESName("shipping")]
    Shipping = 0,

    /// <summary>
    /// JavaScript 字符串取值 “delivery”；属于 PaymentShippingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/payment-request/#dom-paymentshippingtype-delivery">Payment Request API: 8 PaymentShippingType enum</see>
    /// </remarks>
    [ESName("delivery")]
    Delivery = 1,

    /// <summary>
    /// JavaScript 字符串取值 “pickup”；属于 PaymentShippingType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/payment-request/#dom-paymentshippingtype-pickup">Payment Request API: 8 PaymentShippingType enum</see>
    /// </remarks>
    [ESName("pickup")]
    Pickup = 2
}

/// <summary>
/// WebIDL enum PerformancePreference。定义于 Writing Assistance APIs。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#enumdef-performancepreference">Writing Assistance APIs: 2 The summarizer API</see>
/// </remarks>
[String]
[ESName("PerformancePreference")]
public enum PerformancePreference
{
    /// <summary>
    /// JavaScript 字符串取值 “auto”；属于 PerformancePreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-performancepreference-auto">Writing Assistance APIs: 2.4.3 Options</see>
    /// </remarks>
    [ESName("auto")]
    Auto = 0,

    /// <summary>
    /// JavaScript 字符串取值 “speed”；属于 PerformancePreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-performancepreference-speed">Writing Assistance APIs: 2.4.3 Options</see>
    /// </remarks>
    [ESName("speed")]
    Speed = 1,

    /// <summary>
    /// JavaScript 字符串取值 “capability”；属于 PerformancePreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-performancepreference-capability">Writing Assistance APIs: 2.4.3 Options</see>
    /// </remarks>
    [ESName("capability")]
    Capability = 2
}

/// <summary>
/// WebIDL enum PerformanceTimingConfidenceValue。定义于 Navigation Timing Level 2。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/navigation-timing/#enumdef-performancetimingconfidencevalue">Navigation Timing Level 2: 3.3.3 The PerformanceTimingConfidenceValue enum</see>
/// </remarks>
[String]
[ESName("PerformanceTimingConfidenceValue")]
public enum PerformanceTimingConfidenceValue
{
    /// <summary>
    /// JavaScript 字符串取值 “high”；属于 PerformanceTimingConfidenceValue 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/navigation-timing/#dom-performancetimingconfidencevalue-high">Navigation Timing Level 2: 3.3.3 The PerformanceTimingConfidenceValue enum</see>
    /// </remarks>
    [ESName("high")]
    High = 0,

    /// <summary>
    /// JavaScript 字符串取值 “low”；属于 PerformanceTimingConfidenceValue 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/navigation-timing/#dom-performancetimingconfidencevalue-low">Navigation Timing Level 2: 3.3.3 The PerformanceTimingConfidenceValue enum</see>
    /// </remarks>
    [ESName("low")]
    Low = 1
}

/// <summary>
/// WebIDL enum PermissionState。定义于 Permissions。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/permissions/#dom-permissionstate">Permissions: 6.3 PermissionStatus interface</see>
/// </remarks>
[String]
[ESName("PermissionState")]
public enum PermissionState
{
    /// <summary>
    /// JavaScript 字符串取值 “granted”；属于 PermissionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/permissions/#dom-permissionstate-granted">Permissions: 6.3 PermissionStatus interface</see>
    /// </remarks>
    [ESName("granted")]
    Granted = 0,

    /// <summary>
    /// JavaScript 字符串取值 “denied”；属于 PermissionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/permissions/#dom-permissionstate-denied">Permissions: 6.3 PermissionStatus interface</see>
    /// </remarks>
    [ESName("denied")]
    Denied = 1,

    /// <summary>
    /// JavaScript 字符串取值 “prompt”；属于 PermissionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/permissions/#dom-permissionstate-prompt">Permissions: 6.3 PermissionStatus interface</see>
    /// </remarks>
    [ESName("prompt")]
    Prompt = 2
}

/// <summary>
/// WebIDL enum PlaybackDirection。定义于 Web Animations Module Level 1。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/web-animations-1/#enumdef-playbackdirection">Web Animations Module Level 1: 6.5.3 The PlaybackDirection enumeration</see>
/// </remarks>
[String]
[ESName("PlaybackDirection")]
public enum PlaybackDirection
{
    /// <summary>
    /// JavaScript 字符串取值 “normal”；属于 PlaybackDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-playbackdirection-normal">Web Animations Module Level 1: 6.5.3 The PlaybackDirection enumeration</see>
    /// </remarks>
    [ESName("normal")]
    Normal = 0,

    /// <summary>
    /// JavaScript 字符串取值 “reverse”；属于 PlaybackDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-playbackdirection-reverse">Web Animations Module Level 1: 6.5.3 The PlaybackDirection enumeration</see>
    /// </remarks>
    [ESName("reverse")]
    Reverse = 1,

    /// <summary>
    /// JavaScript 字符串取值 “alternate”；属于 PlaybackDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-playbackdirection-alternate">Web Animations Module Level 1: 6.5.3 The PlaybackDirection enumeration</see>
    /// </remarks>
    [ESName("alternate")]
    Alternate = 2,

    /// <summary>
    /// JavaScript 字符串取值 “alternate-reverse”；属于 PlaybackDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/web-animations-1/#dom-playbackdirection-alternate-reverse">Web Animations Module Level 1: 6.5.3 The PlaybackDirection enumeration</see>
    /// </remarks>
    [ESName("alternate-reverse")]
    AlternateReverse = 3
}

/// <summary>
/// WebIDL enum PointerAxis。定义于 Pointer-driven Animations Module Level 1。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/pointer-animations-1/#enumdef-pointeraxis">Pointer-driven Animations Module Level 1: 2.3.2 The PointerTimeline Interface</see>
/// </remarks>
[String]
[ESName("PointerAxis")]
public enum PointerAxis
{
    /// <summary>
    /// JavaScript 字符串取值 “block”；属于 PointerAxis 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/pointer-animations-1/#dom-pointeraxis-block">Pointer-driven Animations Module Level 1: 2.3.2 The PointerTimeline Interface</see>
    /// </remarks>
    [ESName("block")]
    Block = 0,

    /// <summary>
    /// JavaScript 字符串取值 “inline”；属于 PointerAxis 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/pointer-animations-1/#dom-pointeraxis-inline">Pointer-driven Animations Module Level 1: 2.3.2 The PointerTimeline Interface</see>
    /// </remarks>
    [ESName("inline")]
    Inline = 1,

    /// <summary>
    /// JavaScript 字符串取值 “x”；属于 PointerAxis 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/pointer-animations-1/#dom-pointeraxis-x">Pointer-driven Animations Module Level 1: 2.3.2 The PointerTimeline Interface</see>
    /// </remarks>
    [ESName("x")]
    X = 2,

    /// <summary>
    /// JavaScript 字符串取值 “y”；属于 PointerAxis 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/pointer-animations-1/#dom-pointeraxis-y">Pointer-driven Animations Module Level 1: 2.3.2 The PointerTimeline Interface</see>
    /// </remarks>
    [ESName("y")]
    Y = 3
}

/// <summary>
/// WebIDL enum PositionAlignSetting。定义于 WebVTT: The Web Video Text Tracks Format。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webvtt/#enumdef-positionalignsetting">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
/// </remarks>
[String]
[ESName("PositionAlignSetting")]
public enum PositionAlignSetting
{
    /// <summary>
    /// JavaScript 字符串取值 “line-left”；属于 PositionAlignSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/#dom-positionalignsetting-line-left">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
    /// </remarks>
    [ESName("line-left")]
    LineLeft = 0,

    /// <summary>
    /// JavaScript 字符串取值 “center”；属于 PositionAlignSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/#dom-positionalignsetting-center">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
    /// </remarks>
    [ESName("center")]
    Center = 1,

    /// <summary>
    /// JavaScript 字符串取值 “line-right”；属于 PositionAlignSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/#dom-positionalignsetting-line-right">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
    /// </remarks>
    [ESName("line-right")]
    LineRight = 2,

    /// <summary>
    /// JavaScript 字符串取值 “auto”；属于 PositionAlignSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/#dom-positionalignsetting-auto">WebVTT: The Web Video Text Tracks Format: 9.1 The VTTCue interface</see>
    /// </remarks>
    [ESName("auto")]
    Auto = 3
}

/// <summary>
/// WebIDL enum PredefinedColorSpace。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/canvas.html#predefinedcolorspace">HTML Standard: 4.12.5.4 Color spaces and color space conversion</see>
/// </remarks>
[String]
[ESName("PredefinedColorSpace")]
public enum PredefinedColorSpace
{
    /// <summary>
    /// JavaScript 字符串取值 “srgb”；属于 PredefinedColorSpace 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-predefinedcolorspace-srgb">HTML Standard: 4.12.5.4 Color spaces and color space conversion</see>
    /// </remarks>
    [ESName("srgb")]
    Srgb = 0,

    /// <summary>
    /// JavaScript 字符串取值 “srgb-linear”；属于 PredefinedColorSpace 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-predefinedcolorspace-srgb-linear">HTML Standard: 4.12.5.4 Color spaces and color space conversion</see>
    /// </remarks>
    [ESName("srgb-linear")]
    SrgbLinear = 1,

    /// <summary>
    /// JavaScript 字符串取值 “display-p3”；属于 PredefinedColorSpace 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-predefinedcolorspace-display-p3">HTML Standard: 4.12.5.4 Color spaces and color space conversion</see>
    /// </remarks>
    [ESName("display-p3")]
    DisplayP3 = 2,

    /// <summary>
    /// JavaScript 字符串取值 “display-p3-linear”；属于 PredefinedColorSpace 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/canvas.html#dom-predefinedcolorspace-display-p3-linear">HTML Standard: 4.12.5.4 Color spaces and color space conversion</see>
    /// </remarks>
    [ESName("display-p3-linear")]
    DisplayP3Linear = 3
}

/// <summary>
/// WebIDL enum PremultiplyAlpha。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#premultiplyalpha">HTML Standard: 8.11.2 The ImageBitmap interface</see>
/// </remarks>
[String]
[ESName("PremultiplyAlpha")]
public enum PremultiplyAlpha
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 PremultiplyAlpha 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#dom-premultiplyalpha-none">HTML Standard: 8.11.2 The ImageBitmap interface</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “premultiply”；属于 PremultiplyAlpha 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#dom-premultiplyalpha-premultiply">HTML Standard: 8.11.2 The ImageBitmap interface</see>
    /// </remarks>
    [ESName("premultiply")]
    Premultiply = 1,

    /// <summary>
    /// JavaScript 字符串取值 “default”；属于 PremultiplyAlpha 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#dom-premultiplyalpha-default">HTML Standard: 8.11.2 The ImageBitmap interface</see>
    /// </remarks>
    [ESName("default")]
    Default = 2
}

/// <summary>
/// WebIDL enum PresentationConnectionCloseReason。定义于 Presentation API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/presentation-api/#dom-presentationconnectionclosereason">Presentation API: 6.5.4 Interface PresentationConnectionCloseEvent</see>
/// </remarks>
[String]
[ESName("PresentationConnectionCloseReason")]
public enum PresentationConnectionCloseReason
{
    /// <summary>
    /// JavaScript 字符串取值 “error”；属于 PresentationConnectionCloseReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/presentation-api/#dom-presentationconnectionclosereason-error">Presentation API: 6.5.4 Interface PresentationConnectionCloseEvent</see>
    /// </remarks>
    [ESName("error")]
    Error = 0,

    /// <summary>
    /// JavaScript 字符串取值 “closed”；属于 PresentationConnectionCloseReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/presentation-api/#dom-presentationconnectionclosereason-closed">Presentation API: 6.5.4 Interface PresentationConnectionCloseEvent</see>
    /// </remarks>
    [ESName("closed")]
    Closed = 1,

    /// <summary>
    /// JavaScript 字符串取值 “wentaway”；属于 PresentationConnectionCloseReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/presentation-api/#dom-presentationconnectionclosereason-wentaway">Presentation API: 6.5.4 Interface PresentationConnectionCloseEvent</see>
    /// </remarks>
    [ESName("wentaway")]
    Wentaway = 2
}

/// <summary>
/// WebIDL enum PresentationConnectionState。定义于 Presentation API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/presentation-api/#dom-presentationconnectionstate">Presentation API: 6.5 Interface PresentationConnection</see>
/// </remarks>
[String]
[ESName("PresentationConnectionState")]
public enum PresentationConnectionState
{
    /// <summary>
    /// JavaScript 字符串取值 “connecting”；属于 PresentationConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/presentation-api/#dom-presentationconnectionstate-connecting">Presentation API: 6.5 Interface PresentationConnection</see>
    /// </remarks>
    [ESName("connecting")]
    Connecting = 0,

    /// <summary>
    /// JavaScript 字符串取值 “connected”；属于 PresentationConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/presentation-api/#dom-presentationconnectionstate-connected">Presentation API: 6.5 Interface PresentationConnection</see>
    /// </remarks>
    [ESName("connected")]
    Connected = 1,

    /// <summary>
    /// JavaScript 字符串取值 “closed”；属于 PresentationConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/presentation-api/#dom-presentationconnectionstate-closed">Presentation API: 6.5 Interface PresentationConnection</see>
    /// </remarks>
    [ESName("closed")]
    Closed = 2,

    /// <summary>
    /// JavaScript 字符串取值 “terminated”；属于 PresentationConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/presentation-api/#dom-presentationconnectionstate-terminated">Presentation API: 6.5 Interface PresentationConnection</see>
    /// </remarks>
    [ESName("terminated")]
    Terminated = 3
}

/// <summary>
/// WebIDL enum PresentationStyle。定义于 Clipboard API and events。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/clipboard-apis/#enumdef-presentationstyle">Clipboard API and events: 7.2 ClipboardItem Interface</see>
/// </remarks>
[String]
[ESName("PresentationStyle")]
public enum PresentationStyle
{
    /// <summary>
    /// JavaScript 字符串取值 “unspecified”；属于 PresentationStyle 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/clipboard-apis/#dom-presentationstyle-unspecified">Clipboard API and events: 7.2 ClipboardItem Interface</see>
    /// </remarks>
    [ESName("unspecified")]
    Unspecified = 0,

    /// <summary>
    /// JavaScript 字符串取值 “inline”；属于 PresentationStyle 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/clipboard-apis/#dom-presentationstyle-inline">Clipboard API and events: 7.2 ClipboardItem Interface</see>
    /// </remarks>
    [ESName("inline")]
    Inline = 1,

    /// <summary>
    /// JavaScript 字符串取值 “attachment”；属于 PresentationStyle 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/clipboard-apis/#dom-presentationstyle-attachment">Clipboard API and events: 7.2 ClipboardItem Interface</see>
    /// </remarks>
    [ESName("attachment")]
    Attachment = 2
}

/// <summary>
/// WebIDL enum PressureSource。定义于 Compute Pressure Level 1。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/compute-pressure/#dom-pressuresource">Compute Pressure Level 1: 3.2 Pressure sources</see>
/// </remarks>
[String]
[ESName("PressureSource")]
public enum PressureSource
{
    /// <summary>
    /// JavaScript 字符串取值 “cpu”；属于 PressureSource 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/compute-pressure/#dom-pressuresource-cpu">Compute Pressure Level 1: 3.2 Pressure sources</see>
    /// </remarks>
    [ESName("cpu")]
    Cpu = 0
}

/// <summary>
/// WebIDL enum PressureState。定义于 Compute Pressure Level 1。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/compute-pressure/#dom-pressurestate">Compute Pressure Level 1: 8 Pressure States</see>
/// </remarks>
[String]
[ESName("PressureState")]
public enum PressureState
{
    /// <summary>
    /// JavaScript 字符串取值 “nominal”；属于 PressureState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/compute-pressure/#dom-pressurestate-nominal">Compute Pressure Level 1: 8 Pressure States</see>
    /// </remarks>
    [ESName("nominal")]
    Nominal = 0,

    /// <summary>
    /// JavaScript 字符串取值 “fair”；属于 PressureState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/compute-pressure/#dom-pressurestate-fair">Compute Pressure Level 1: 8 Pressure States</see>
    /// </remarks>
    [ESName("fair")]
    Fair = 1,

    /// <summary>
    /// JavaScript 字符串取值 “serious”；属于 PressureState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/compute-pressure/#dom-pressurestate-serious">Compute Pressure Level 1: 8 Pressure States</see>
    /// </remarks>
    [ESName("serious")]
    Serious = 2,

    /// <summary>
    /// JavaScript 字符串取值 “critical”；属于 PressureState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/compute-pressure/#dom-pressurestate-critical">Compute Pressure Level 1: 8 Pressure States</see>
    /// </remarks>
    [ESName("critical")]
    Critical = 3
}

/// <summary>
/// WebIDL enum ProfilerMarker。定义于 JS Self-Profiling API。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/js-self-profiling/#dom-profilermarker">JS Self-Profiling API: 7.1 The ProfilerSample Dictionary</see>
/// </remarks>
[String]
[ESName("ProfilerMarker")]
public enum ProfilerMarker
{
    /// <summary>
    /// JavaScript 字符串取值 “script”；属于 ProfilerMarker 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/js-self-profiling/#dom-profilermarker-script">JS Self-Profiling API: 7.1 The ProfilerSample Dictionary</see>
    /// </remarks>
    [ESName("script")]
    Script = 0,

    /// <summary>
    /// JavaScript 字符串取值 “gc”；属于 ProfilerMarker 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/js-self-profiling/#dom-profilermarker-gc">JS Self-Profiling API: 7.1 The ProfilerSample Dictionary</see>
    /// </remarks>
    [ESName("gc")]
    Gc = 1,

    /// <summary>
    /// JavaScript 字符串取值 “style”；属于 ProfilerMarker 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/js-self-profiling/#dom-profilermarker-style">JS Self-Profiling API: 7.1 The ProfilerSample Dictionary</see>
    /// </remarks>
    [ESName("style")]
    Style = 2,

    /// <summary>
    /// JavaScript 字符串取值 “layout”；属于 ProfilerMarker 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/js-self-profiling/#dom-profilermarker-layout">JS Self-Profiling API: 7.1 The ProfilerSample Dictionary</see>
    /// </remarks>
    [ESName("layout")]
    Layout = 3,

    /// <summary>
    /// JavaScript 字符串取值 “paint”；属于 ProfilerMarker 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/js-self-profiling/#dom-profilermarker-paint">JS Self-Profiling API: 7.1 The ProfilerSample Dictionary</see>
    /// </remarks>
    [ESName("paint")]
    Paint = 4,

    /// <summary>
    /// JavaScript 字符串取值 “other”；属于 ProfilerMarker 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/js-self-profiling/#dom-profilermarker-other">JS Self-Profiling API: 7.1 The ProfilerSample Dictionary</see>
    /// </remarks>
    [ESName("other")]
    Other = 5
}

/// <summary>
/// WebIDL enum PublicKeyCredentialHint。定义于 Web Authentication: An API for accessing Public Key Credentials - Level 3。
/// </summary>
/// <remarks>
/// <see href="https://www.w3.org/TR/webauthn-3/#enumdef-publickeycredentialhint">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.8 User-agent Hints Enumeration (enum PublicKeyCredentialHint)</see>
/// </remarks>
[String]
[ESName("PublicKeyCredentialHint")]
public enum PublicKeyCredentialHint
{
    /// <summary>
    /// JavaScript 字符串取值 “security-key”；属于 PublicKeyCredentialHint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-publickeycredentialhint-security-key">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.8 User-agent Hints Enumeration (enum PublicKeyCredentialHint)</see>
    /// </remarks>
    [ESName("security-key")]
    SecurityKey = 0,

    /// <summary>
    /// JavaScript 字符串取值 “client-device”；属于 PublicKeyCredentialHint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-publickeycredentialhint-client-device">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.8 User-agent Hints Enumeration (enum PublicKeyCredentialHint)</see>
    /// </remarks>
    [ESName("client-device")]
    ClientDevice = 1,

    /// <summary>
    /// JavaScript 字符串取值 “hybrid”；属于 PublicKeyCredentialHint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-publickeycredentialhint-hybrid">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.8 User-agent Hints Enumeration (enum PublicKeyCredentialHint)</see>
    /// </remarks>
    [ESName("hybrid")]
    Hybrid = 2
}

/// <summary>
/// WebIDL enum PublicKeyCredentialType。定义于 Web Authentication: An API for accessing Public Key Credentials - Level 3。
/// </summary>
/// <remarks>
/// <see href="https://www.w3.org/TR/webauthn-3/#enumdef-publickeycredentialtype">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.2 Credential Type Enumeration (enum PublicKeyCredentialType)</see>
/// </remarks>
[String]
[ESName("PublicKeyCredentialType")]
public enum PublicKeyCredentialType
{
    /// <summary>
    /// JavaScript 字符串取值 “public-key”；属于 PublicKeyCredentialType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-publickeycredentialtype-public-key">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.2 Credential Type Enumeration (enum PublicKeyCredentialType)</see>
    /// </remarks>
    [ESName("public-key")]
    PublicKey = 0
}

/// <summary>
/// WebIDL enum PushEncryptionKeyName。定义于 Push API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/push-api/#dom-pushencryptionkeyname">Push API: 8.1 PushEncryptionKeyName enumeration</see>
/// </remarks>
[String]
[ESName("PushEncryptionKeyName")]
public enum PushEncryptionKeyName
{
    /// <summary>
    /// JavaScript 字符串取值 “p256dh”；属于 PushEncryptionKeyName 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/push-api/#dom-pushencryptionkeyname-p256dh">Push API: 8.1 PushEncryptionKeyName enumeration</see>
    /// </remarks>
    [ESName("p256dh")]
    P256dh = 0,

    /// <summary>
    /// JavaScript 字符串取值 “auth”；属于 PushEncryptionKeyName 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/push-api/#dom-pushencryptionkeyname-auth">Push API: 8.1 PushEncryptionKeyName enumeration</see>
    /// </remarks>
    [ESName("auth")]
    Auth = 1
}

/// <summary>
/// WebIDL enum RTCBundlePolicy。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcbundlepolicy">WebRTC: Real-Time Communication in Browsers: 4.2.4 RTCBundlePolicy Enum</see>
/// </remarks>
[String]
[ESName("RTCBundlePolicy")]
public enum RTCBundlePolicy
{
    /// <summary>
    /// JavaScript 字符串取值 “balanced”；属于 RTCBundlePolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcbundlepolicy-balanced">WebRTC: Real-Time Communication in Browsers: 4.2.4 RTCBundlePolicy Enum</see>
    /// </remarks>
    [ESName("balanced")]
    Balanced = 0,

    /// <summary>
    /// JavaScript 字符串取值 “max-compat”；属于 RTCBundlePolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcbundlepolicy-max-compat">WebRTC: Real-Time Communication in Browsers: 4.2.4 RTCBundlePolicy Enum</see>
    /// </remarks>
    [ESName("max-compat")]
    MaxCompat = 1,

    /// <summary>
    /// JavaScript 字符串取值 “max-bundle”；属于 RTCBundlePolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcbundlepolicy-max-bundle">WebRTC: Real-Time Communication in Browsers: 4.2.4 RTCBundlePolicy Enum</see>
    /// </remarks>
    [ESName("max-bundle")]
    MaxBundle = 2
}

/// <summary>
/// WebIDL enum RTCConfigurationTargetLatency。定义于 WebRTC Extensions。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-extensions/#dom-rtcconfigurationtargetlatency">WebRTC Extensions: 18. RTCConfiguration target latency extension</see>
/// </remarks>
[String]
[ESName("RTCConfigurationTargetLatency")]
public enum RTCConfigurationTargetLatency
{
    /// <summary>
    /// JavaScript 字符串取值 “lowest”；属于 RTCConfigurationTargetLatency 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-extensions/#dom-rtcconfigurationtargetlatency-lowest">WebRTC Extensions: 18.1 RTCConfiguration target latency extension</see>
    /// </remarks>
    [ESName("lowest")]
    Lowest = 0,

    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 RTCConfigurationTargetLatency 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-extensions/#dom-rtcconfigurationtargetlatency-none">WebRTC Extensions: 18.1 RTCConfiguration target latency extension</see>
    /// </remarks>
    [ESName("none")]
    None = 1
}

/// <summary>
/// WebIDL enum RTCDataChannelState。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcdatachannelstate">WebRTC: Real-Time Communication in Browsers: 6.2 RTCDataChannel</see>
/// </remarks>
[String]
[ESName("RTCDataChannelState")]
public enum RTCDataChannelState
{
    /// <summary>
    /// JavaScript 字符串取值 “connecting”；属于 RTCDataChannelState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcdatachannelstate-connecting">WebRTC: Real-Time Communication in Browsers: 6.2 RTCDataChannel</see>
    /// </remarks>
    [ESName("connecting")]
    Connecting = 0,

    /// <summary>
    /// JavaScript 字符串取值 “open”；属于 RTCDataChannelState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcdatachannelstate-open">WebRTC: Real-Time Communication in Browsers: 6.2 RTCDataChannel</see>
    /// </remarks>
    [ESName("open")]
    Open = 1,

    /// <summary>
    /// JavaScript 字符串取值 “closing”；属于 RTCDataChannelState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcdatachannelstate-closing">WebRTC: Real-Time Communication in Browsers: 6.2 RTCDataChannel</see>
    /// </remarks>
    [ESName("closing")]
    Closing = 2,

    /// <summary>
    /// JavaScript 字符串取值 “closed”；属于 RTCDataChannelState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcdatachannelstate-closed">WebRTC: Real-Time Communication in Browsers: 6.2 RTCDataChannel</see>
    /// </remarks>
    [ESName("closed")]
    Closed = 3
}

/// <summary>
/// WebIDL enum RTCDegradationPreference。定义于 MediaStreamTrack Content Hints。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mst-content-hint/#dom-rtcdegradationpreference">MediaStreamTrack Content Hints: 4.2 Degradation preference when encoding</see>
/// </remarks>
[String]
[ESName("RTCDegradationPreference")]
public enum RTCDegradationPreference
{
    /// <summary>
    /// JavaScript 字符串取值 “maintain-framerate”；属于 RTCDegradationPreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mst-content-hint/#dom-rtcdegradationpreference-maintain-framerate">MediaStreamTrack Content Hints: 4.2 Degradation preference when encoding</see>
    /// </remarks>
    [ESName("maintain-framerate")]
    MaintainFramerate = 0,

    /// <summary>
    /// JavaScript 字符串取值 “maintain-resolution”；属于 RTCDegradationPreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mst-content-hint/#dom-rtcdegradationpreference-maintain-resolution">MediaStreamTrack Content Hints: 4.2 Degradation preference when encoding</see>
    /// </remarks>
    [ESName("maintain-resolution")]
    MaintainResolution = 1,

    /// <summary>
    /// JavaScript 字符串取值 “balanced”；属于 RTCDegradationPreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mst-content-hint/#dom-rtcdegradationpreference-balanced">MediaStreamTrack Content Hints: 4.2 Degradation preference when encoding</see>
    /// </remarks>
    [ESName("balanced")]
    Balanced = 2,

    /// <summary>
    /// JavaScript 字符串取值 “maintain-framerate-and-resolution”；属于 RTCDegradationPreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mst-content-hint/#dom-rtcdegradationpreference-maintain-framerate-and-resolution">MediaStreamTrack Content Hints: 4.2 Degradation preference when encoding</see>
    /// </remarks>
    [ESName("maintain-framerate-and-resolution")]
    MaintainFramerateAndResolution = 3
}

/// <summary>
/// WebIDL enum RTCDtlsRole。定义于 Identifiers for WebRTC&apos;s Statistics API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcdtlsrole">Identifiers for WebRTC&apos;s Statistics API: RTCDtlsRole enum</see>
/// </remarks>
[String]
[ESName("RTCDtlsRole")]
public enum RTCDtlsRole
{
    /// <summary>
    /// JavaScript 字符串取值 “client”；属于 RTCDtlsRole 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcdtlsrole-client">Identifiers for WebRTC&apos;s Statistics API: RTCDtlsRole enum</see>
    /// </remarks>
    [ESName("client")]
    Client = 0,

    /// <summary>
    /// JavaScript 字符串取值 “server”；属于 RTCDtlsRole 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcdtlsrole-server">Identifiers for WebRTC&apos;s Statistics API: RTCDtlsRole enum</see>
    /// </remarks>
    [ESName("server")]
    Server = 1,

    /// <summary>
    /// JavaScript 字符串取值 “unknown”；属于 RTCDtlsRole 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcdtlsrole-unknown">Identifiers for WebRTC&apos;s Statistics API: RTCDtlsRole enum</see>
    /// </remarks>
    [ESName("unknown")]
    Unknown = 2
}

/// <summary>
/// WebIDL enum RTCDtlsTransportState。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcdtlstransportstate">WebRTC: Real-Time Communication in Browsers: 5.5.1 RTCDtlsTransportState Enum</see>
/// </remarks>
[String]
[ESName("RTCDtlsTransportState")]
public enum RTCDtlsTransportState
{
    /// <summary>
    /// JavaScript 字符串取值 “new”；属于 RTCDtlsTransportState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcdtlstransportstate-new">WebRTC: Real-Time Communication in Browsers: 5.5.1 RTCDtlsTransportState Enum</see>
    /// </remarks>
    [ESName("new")]
    New = 0,

    /// <summary>
    /// JavaScript 字符串取值 “connecting”；属于 RTCDtlsTransportState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcdtlstransportstate-connecting">WebRTC: Real-Time Communication in Browsers: 5.5.1 RTCDtlsTransportState Enum</see>
    /// </remarks>
    [ESName("connecting")]
    Connecting = 1,

    /// <summary>
    /// JavaScript 字符串取值 “connected”；属于 RTCDtlsTransportState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcdtlstransportstate-connected">WebRTC: Real-Time Communication in Browsers: 5.5.1 RTCDtlsTransportState Enum</see>
    /// </remarks>
    [ESName("connected")]
    Connected = 2,

    /// <summary>
    /// JavaScript 字符串取值 “closed”；属于 RTCDtlsTransportState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcdtlstransportstate-closed">WebRTC: Real-Time Communication in Browsers: 5.5.1 RTCDtlsTransportState Enum</see>
    /// </remarks>
    [ESName("closed")]
    Closed = 3,

    /// <summary>
    /// JavaScript 字符串取值 “failed”；属于 RTCDtlsTransportState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcdtlstransportstate-failed">WebRTC: Real-Time Communication in Browsers: 5.5.1 RTCDtlsTransportState Enum</see>
    /// </remarks>
    [ESName("failed")]
    Failed = 4
}

/// <summary>
/// WebIDL enum RTCErrorDetailType。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcerrordetailtype">WebRTC: Real-Time Communication in Browsers: 11.2 RTCErrorDetailType Enum</see>
/// </remarks>
[String]
[ESName("RTCErrorDetailType")]
public enum RTCErrorDetailType
{
    /// <summary>
    /// JavaScript 字符串取值 “data-channel-failure”；属于 RTCErrorDetailType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcerrordetailtype-data-channel-failure">WebRTC: Real-Time Communication in Browsers: 11.2 RTCErrorDetailType Enum</see>
    /// </remarks>
    [ESName("data-channel-failure")]
    DataChannelFailure = 0,

    /// <summary>
    /// JavaScript 字符串取值 “dtls-failure”；属于 RTCErrorDetailType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcerrordetailtype-dtls-failure">WebRTC: Real-Time Communication in Browsers: 11.2 RTCErrorDetailType Enum</see>
    /// </remarks>
    [ESName("dtls-failure")]
    DtlsFailure = 1,

    /// <summary>
    /// JavaScript 字符串取值 “fingerprint-failure”；属于 RTCErrorDetailType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcerrordetailtype-fingerprint-failure">WebRTC: Real-Time Communication in Browsers: 11.2 RTCErrorDetailType Enum</see>
    /// </remarks>
    [ESName("fingerprint-failure")]
    FingerprintFailure = 2,

    /// <summary>
    /// JavaScript 字符串取值 “sctp-failure”；属于 RTCErrorDetailType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcerrordetailtype-sctp-failure">WebRTC: Real-Time Communication in Browsers: 11.2 RTCErrorDetailType Enum</see>
    /// </remarks>
    [ESName("sctp-failure")]
    SctpFailure = 3,

    /// <summary>
    /// JavaScript 字符串取值 “sdp-syntax-error”；属于 RTCErrorDetailType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcerrordetailtype-sdp-syntax-error">WebRTC: Real-Time Communication in Browsers: 11.2 RTCErrorDetailType Enum</see>
    /// </remarks>
    [ESName("sdp-syntax-error")]
    SdpSyntaxError = 4,

    /// <summary>
    /// JavaScript 字符串取值 “hardware-encoder-not-available”；属于 RTCErrorDetailType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcerrordetailtype-hardware-encoder-not-available">WebRTC: Real-Time Communication in Browsers: 11.2 RTCErrorDetailType Enum</see>
    /// </remarks>
    [ESName("hardware-encoder-not-available")]
    HardwareEncoderNotAvailable = 5,

    /// <summary>
    /// JavaScript 字符串取值 “hardware-encoder-error”；属于 RTCErrorDetailType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcerrordetailtype-hardware-encoder-error">WebRTC: Real-Time Communication in Browsers: 11.2 RTCErrorDetailType Enum</see>
    /// </remarks>
    [ESName("hardware-encoder-error")]
    HardwareEncoderError = 6
}

/// <summary>
/// WebIDL enum RTCErrorDetailTypeIdp。定义于 Identity for WebRTC 1.0。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-identity/#dom-rtcerrordetailtypeidp">Identity for WebRTC 1.0: 10.3 RTCErrorDetailTypeIdp Enum</see>
/// </remarks>
[String]
[ESName("RTCErrorDetailTypeIdp")]
public enum RTCErrorDetailTypeIdp
{
    /// <summary>
    /// JavaScript 字符串取值 “idp-bad-script-failure”；属于 RTCErrorDetailTypeIdp 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-identity/#dom-rtcerrordetailtypeidp-idp-bad-script-failure">Identity for WebRTC 1.0: 10.3 RTCErrorDetailTypeIdp Enum</see>
    /// </remarks>
    [ESName("idp-bad-script-failure")]
    IdpBadScriptFailure = 0,

    /// <summary>
    /// JavaScript 字符串取值 “idp-execution-failure”；属于 RTCErrorDetailTypeIdp 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-identity/#dom-rtcerrordetailtypeidp-idp-execution-failure">Identity for WebRTC 1.0: 10.3 RTCErrorDetailTypeIdp Enum</see>
    /// </remarks>
    [ESName("idp-execution-failure")]
    IdpExecutionFailure = 1,

    /// <summary>
    /// JavaScript 字符串取值 “idp-load-failure”；属于 RTCErrorDetailTypeIdp 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-identity/#dom-rtcerrordetailtypeidp-idp-load-failure">Identity for WebRTC 1.0: 10.3 RTCErrorDetailTypeIdp Enum</see>
    /// </remarks>
    [ESName("idp-load-failure")]
    IdpLoadFailure = 2,

    /// <summary>
    /// JavaScript 字符串取值 “idp-need-login”；属于 RTCErrorDetailTypeIdp 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-identity/#dom-rtcerrordetailtypeidp-idp-need-login">Identity for WebRTC 1.0: 10.3 RTCErrorDetailTypeIdp Enum</see>
    /// </remarks>
    [ESName("idp-need-login")]
    IdpNeedLogin = 3,

    /// <summary>
    /// JavaScript 字符串取值 “idp-timeout”；属于 RTCErrorDetailTypeIdp 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-identity/#dom-rtcerrordetailtypeidp-idp-timeout">Identity for WebRTC 1.0: 10.3 RTCErrorDetailTypeIdp Enum</see>
    /// </remarks>
    [ESName("idp-timeout")]
    IdpTimeout = 4,

    /// <summary>
    /// JavaScript 字符串取值 “idp-tls-failure”；属于 RTCErrorDetailTypeIdp 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-identity/#dom-rtcerrordetailtypeidp-idp-tls-failure">Identity for WebRTC 1.0: 10.3 RTCErrorDetailTypeIdp Enum</see>
    /// </remarks>
    [ESName("idp-tls-failure")]
    IdpTlsFailure = 5,

    /// <summary>
    /// JavaScript 字符串取值 “idp-token-expired”；属于 RTCErrorDetailTypeIdp 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-identity/#dom-rtcerrordetailtypeidp-idp-token-expired">Identity for WebRTC 1.0: 10.3 RTCErrorDetailTypeIdp Enum</see>
    /// </remarks>
    [ESName("idp-token-expired")]
    IdpTokenExpired = 6,

    /// <summary>
    /// JavaScript 字符串取值 “idp-token-invalid”；属于 RTCErrorDetailTypeIdp 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-identity/#dom-rtcerrordetailtypeidp-idp-token-invalid">Identity for WebRTC 1.0: 10.3 RTCErrorDetailTypeIdp Enum</see>
    /// </remarks>
    [ESName("idp-token-invalid")]
    IdpTokenInvalid = 7
}

/// <summary>
/// WebIDL enum RTCIceCandidateType。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicecandidatetype">WebRTC: Real-Time Communication in Browsers: 4.8.1.4 RTCIceCandidateType Enum</see>
/// </remarks>
[String]
[ESName("RTCIceCandidateType")]
public enum RTCIceCandidateType
{
    /// <summary>
    /// JavaScript 字符串取值 “host”；属于 RTCIceCandidateType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicecandidatetype-host">WebRTC: Real-Time Communication in Browsers: 4.8.1.4 RTCIceCandidateType Enum</see>
    /// </remarks>
    [ESName("host")]
    Host = 0,

    /// <summary>
    /// JavaScript 字符串取值 “srflx”；属于 RTCIceCandidateType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicecandidatetype-srflx">WebRTC: Real-Time Communication in Browsers: 4.8.1.4 RTCIceCandidateType Enum</see>
    /// </remarks>
    [ESName("srflx")]
    Srflx = 1,

    /// <summary>
    /// JavaScript 字符串取值 “prflx”；属于 RTCIceCandidateType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicecandidatetype-prflx">WebRTC: Real-Time Communication in Browsers: 4.8.1.4 RTCIceCandidateType Enum</see>
    /// </remarks>
    [ESName("prflx")]
    Prflx = 2,

    /// <summary>
    /// JavaScript 字符串取值 “relay”；属于 RTCIceCandidateType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicecandidatetype-relay">WebRTC: Real-Time Communication in Browsers: 4.8.1.4 RTCIceCandidateType Enum</see>
    /// </remarks>
    [ESName("relay")]
    Relay = 3
}

/// <summary>
/// WebIDL enum RTCIceComponent。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicecomponent">WebRTC: Real-Time Communication in Browsers: 5.6.6 RTCIceComponent Enum</see>
/// </remarks>
[String]
[ESName("RTCIceComponent")]
public enum RTCIceComponent
{
    /// <summary>
    /// JavaScript 字符串取值 “rtp”；属于 RTCIceComponent 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicecomponent-rtp">WebRTC: Real-Time Communication in Browsers: 5.6.6 RTCIceComponent Enum</see>
    /// </remarks>
    [ESName("rtp")]
    Rtp = 0,

    /// <summary>
    /// JavaScript 字符串取值 “rtcp”；属于 RTCIceComponent 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicecomponent-rtcp">WebRTC: Real-Time Communication in Browsers: 5.6.6 RTCIceComponent Enum</see>
    /// </remarks>
    [ESName("rtcp")]
    Rtcp = 1
}

/// <summary>
/// WebIDL enum RTCIceConnectionState。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtciceconnectionstate">WebRTC: Real-Time Communication in Browsers: 4.3.4 RTCIceConnectionState Enum</see>
/// </remarks>
[String]
[ESName("RTCIceConnectionState")]
public enum RTCIceConnectionState
{
    /// <summary>
    /// JavaScript 字符串取值 “closed”；属于 RTCIceConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtciceconnectionstate-closed">WebRTC: Real-Time Communication in Browsers: 4.3.4 RTCIceConnectionState Enum</see>
    /// </remarks>
    [ESName("closed")]
    Closed = 0,

    /// <summary>
    /// JavaScript 字符串取值 “failed”；属于 RTCIceConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtciceconnectionstate-failed">WebRTC: Real-Time Communication in Browsers: 4.3.4 RTCIceConnectionState Enum</see>
    /// </remarks>
    [ESName("failed")]
    Failed = 1,

    /// <summary>
    /// JavaScript 字符串取值 “disconnected”；属于 RTCIceConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtciceconnectionstate-disconnected">WebRTC: Real-Time Communication in Browsers: 4.3.4 RTCIceConnectionState Enum</see>
    /// </remarks>
    [ESName("disconnected")]
    Disconnected = 2,

    /// <summary>
    /// JavaScript 字符串取值 “new”；属于 RTCIceConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtciceconnectionstate-new">WebRTC: Real-Time Communication in Browsers: 4.3.4 RTCIceConnectionState Enum</see>
    /// </remarks>
    [ESName("new")]
    New = 3,

    /// <summary>
    /// JavaScript 字符串取值 “checking”；属于 RTCIceConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtciceconnectionstate-checking">WebRTC: Real-Time Communication in Browsers: 4.3.4 RTCIceConnectionState Enum</see>
    /// </remarks>
    [ESName("checking")]
    Checking = 4,

    /// <summary>
    /// JavaScript 字符串取值 “completed”；属于 RTCIceConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtciceconnectionstate-completed">WebRTC: Real-Time Communication in Browsers: 4.3.4 RTCIceConnectionState Enum</see>
    /// </remarks>
    [ESName("completed")]
    Completed = 5,

    /// <summary>
    /// JavaScript 字符串取值 “connected”；属于 RTCIceConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtciceconnectionstate-connected">WebRTC: Real-Time Communication in Browsers: 4.3.4 RTCIceConnectionState Enum</see>
    /// </remarks>
    [ESName("connected")]
    Connected = 6
}

/// <summary>
/// WebIDL enum RTCIceGathererState。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicegathererstate">WebRTC: Real-Time Communication in Browsers: 5.6.3 RTCIceGathererState Enum</see>
/// </remarks>
[String]
[ESName("RTCIceGathererState")]
public enum RTCIceGathererState
{
    /// <summary>
    /// JavaScript 字符串取值 “new”；属于 RTCIceGathererState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicegathererstate-new">WebRTC: Real-Time Communication in Browsers: 5.6.3 RTCIceGathererState Enum</see>
    /// </remarks>
    [ESName("new")]
    New = 0,

    /// <summary>
    /// JavaScript 字符串取值 “gathering”；属于 RTCIceGathererState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicegathererstate-gathering">WebRTC: Real-Time Communication in Browsers: 5.6.3 RTCIceGathererState Enum</see>
    /// </remarks>
    [ESName("gathering")]
    Gathering = 1,

    /// <summary>
    /// JavaScript 字符串取值 “complete”；属于 RTCIceGathererState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicegathererstate-complete">WebRTC: Real-Time Communication in Browsers: 5.6.3 RTCIceGathererState Enum</see>
    /// </remarks>
    [ESName("complete")]
    Complete = 2
}

/// <summary>
/// WebIDL enum RTCIceGatheringState。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicegatheringstate">WebRTC: Real-Time Communication in Browsers: 4.3.2 RTCIceGatheringState Enum</see>
/// </remarks>
[String]
[ESName("RTCIceGatheringState")]
public enum RTCIceGatheringState
{
    /// <summary>
    /// JavaScript 字符串取值 “new”；属于 RTCIceGatheringState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicegatheringstate-new">WebRTC: Real-Time Communication in Browsers: 4.3.2 RTCIceGatheringState Enum</see>
    /// </remarks>
    [ESName("new")]
    New = 0,

    /// <summary>
    /// JavaScript 字符串取值 “gathering”；属于 RTCIceGatheringState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicegatheringstate-gathering">WebRTC: Real-Time Communication in Browsers: 4.3.2 RTCIceGatheringState Enum</see>
    /// </remarks>
    [ESName("gathering")]
    Gathering = 1,

    /// <summary>
    /// JavaScript 字符串取值 “complete”；属于 RTCIceGatheringState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicegatheringstate-complete">WebRTC: Real-Time Communication in Browsers: 4.3.2 RTCIceGatheringState Enum</see>
    /// </remarks>
    [ESName("complete")]
    Complete = 2
}

/// <summary>
/// WebIDL enum RTCIceProtocol。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtciceprotocol">WebRTC: Real-Time Communication in Browsers: 4.8.1.2 RTCIceProtocol Enum</see>
/// </remarks>
[String]
[ESName("RTCIceProtocol")]
public enum RTCIceProtocol
{
    /// <summary>
    /// JavaScript 字符串取值 “udp”；属于 RTCIceProtocol 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtciceprotocol-udp">WebRTC: Real-Time Communication in Browsers: 4.8.1.2 RTCIceProtocol Enum</see>
    /// </remarks>
    [ESName("udp")]
    Udp = 0,

    /// <summary>
    /// JavaScript 字符串取值 “tcp”；属于 RTCIceProtocol 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtciceprotocol-tcp">WebRTC: Real-Time Communication in Browsers: 4.8.1.2 RTCIceProtocol Enum</see>
    /// </remarks>
    [ESName("tcp")]
    Tcp = 1
}

/// <summary>
/// WebIDL enum RTCIceRole。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicerole">WebRTC: Real-Time Communication in Browsers: 5.6.5 RTCIceRole Enum</see>
/// </remarks>
[String]
[ESName("RTCIceRole")]
public enum RTCIceRole
{
    /// <summary>
    /// JavaScript 字符串取值 “unknown”；属于 RTCIceRole 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicerole-unknown">WebRTC: Real-Time Communication in Browsers: 5.6.5 RTCIceRole Enum</see>
    /// </remarks>
    [ESName("unknown")]
    Unknown = 0,

    /// <summary>
    /// JavaScript 字符串取值 “controlling”；属于 RTCIceRole 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicerole-controlling">WebRTC: Real-Time Communication in Browsers: 5.6.5 RTCIceRole Enum</see>
    /// </remarks>
    [ESName("controlling")]
    Controlling = 1,

    /// <summary>
    /// JavaScript 字符串取值 “controlled”；属于 RTCIceRole 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicerole-controlled">WebRTC: Real-Time Communication in Browsers: 5.6.5 RTCIceRole Enum</see>
    /// </remarks>
    [ESName("controlled")]
    Controlled = 2
}

/// <summary>
/// WebIDL enum RTCIceServerTransportProtocol。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtciceservertransportprotocol">WebRTC: Real-Time Communication in Browsers: 4.8.1.5 RTCIceServerTransportProtocol Enum</see>
/// </remarks>
[String]
[ESName("RTCIceServerTransportProtocol")]
public enum RTCIceServerTransportProtocol
{
    /// <summary>
    /// JavaScript 字符串取值 “udp”；属于 RTCIceServerTransportProtocol 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtciceservertransportprotocol-udp">WebRTC: Real-Time Communication in Browsers: 4.8.1.5 RTCIceServerTransportProtocol Enum</see>
    /// </remarks>
    [ESName("udp")]
    Udp = 0,

    /// <summary>
    /// JavaScript 字符串取值 “tcp”；属于 RTCIceServerTransportProtocol 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtciceservertransportprotocol-tcp">WebRTC: Real-Time Communication in Browsers: 4.8.1.5 RTCIceServerTransportProtocol Enum</see>
    /// </remarks>
    [ESName("tcp")]
    Tcp = 1,

    /// <summary>
    /// JavaScript 字符串取值 “tls”；属于 RTCIceServerTransportProtocol 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtciceservertransportprotocol-tls">WebRTC: Real-Time Communication in Browsers: 4.8.1.5 RTCIceServerTransportProtocol Enum</see>
    /// </remarks>
    [ESName("tls")]
    Tls = 2
}

/// <summary>
/// WebIDL enum RTCIceTcpCandidateType。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicetcpcandidatetype">WebRTC: Real-Time Communication in Browsers: 4.8.1.3 RTCIceTcpCandidateType Enum</see>
/// </remarks>
[String]
[ESName("RTCIceTcpCandidateType")]
public enum RTCIceTcpCandidateType
{
    /// <summary>
    /// JavaScript 字符串取值 “active”；属于 RTCIceTcpCandidateType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicetcpcandidatetype-active">WebRTC: Real-Time Communication in Browsers: 4.8.1.3 RTCIceTcpCandidateType Enum</see>
    /// </remarks>
    [ESName("active")]
    Active = 0,

    /// <summary>
    /// JavaScript 字符串取值 “passive”；属于 RTCIceTcpCandidateType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicetcpcandidatetype-passive">WebRTC: Real-Time Communication in Browsers: 4.8.1.3 RTCIceTcpCandidateType Enum</see>
    /// </remarks>
    [ESName("passive")]
    Passive = 1,

    /// <summary>
    /// JavaScript 字符串取值 “so”；属于 RTCIceTcpCandidateType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicetcpcandidatetype-so">WebRTC: Real-Time Communication in Browsers: 4.8.1.3 RTCIceTcpCandidateType Enum</see>
    /// </remarks>
    [ESName("so")]
    So = 2
}

/// <summary>
/// WebIDL enum RTCIceTransportPolicy。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicetransportpolicy">WebRTC: Real-Time Communication in Browsers: 4.2.3 RTCIceTransportPolicy Enum</see>
/// </remarks>
[String]
[ESName("RTCIceTransportPolicy")]
public enum RTCIceTransportPolicy
{
    /// <summary>
    /// JavaScript 字符串取值 “relay”；属于 RTCIceTransportPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicetransportpolicy-relay">WebRTC: Real-Time Communication in Browsers: 4.2.3 RTCIceTransportPolicy Enum</see>
    /// </remarks>
    [ESName("relay")]
    Relay = 0,

    /// <summary>
    /// JavaScript 字符串取值 “all”；属于 RTCIceTransportPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicetransportpolicy-all">WebRTC: Real-Time Communication in Browsers: 4.2.3 RTCIceTransportPolicy Enum</see>
    /// </remarks>
    [ESName("all")]
    All = 1
}

/// <summary>
/// WebIDL enum RTCIceTransportState。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicetransportstate">WebRTC: Real-Time Communication in Browsers: 5.6.4 RTCIceTransportState Enum</see>
/// </remarks>
[String]
[ESName("RTCIceTransportState")]
public enum RTCIceTransportState
{
    /// <summary>
    /// JavaScript 字符串取值 “closed”；属于 RTCIceTransportState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicetransportstate-closed">WebRTC: Real-Time Communication in Browsers: 5.6.4 RTCIceTransportState Enum</see>
    /// </remarks>
    [ESName("closed")]
    Closed = 0,

    /// <summary>
    /// JavaScript 字符串取值 “failed”；属于 RTCIceTransportState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicetransportstate-failed">WebRTC: Real-Time Communication in Browsers: 5.6.4 RTCIceTransportState Enum</see>
    /// </remarks>
    [ESName("failed")]
    Failed = 1,

    /// <summary>
    /// JavaScript 字符串取值 “disconnected”；属于 RTCIceTransportState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicetransportstate-disconnected">WebRTC: Real-Time Communication in Browsers: 5.6.4 RTCIceTransportState Enum</see>
    /// </remarks>
    [ESName("disconnected")]
    Disconnected = 2,

    /// <summary>
    /// JavaScript 字符串取值 “new”；属于 RTCIceTransportState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicetransportstate-new">WebRTC: Real-Time Communication in Browsers: 5.6.4 RTCIceTransportState Enum</see>
    /// </remarks>
    [ESName("new")]
    New = 3,

    /// <summary>
    /// JavaScript 字符串取值 “checking”；属于 RTCIceTransportState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicetransportstate-checking">WebRTC: Real-Time Communication in Browsers: 5.6.4 RTCIceTransportState Enum</see>
    /// </remarks>
    [ESName("checking")]
    Checking = 4,

    /// <summary>
    /// JavaScript 字符串取值 “completed”；属于 RTCIceTransportState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicetransportstate-completed">WebRTC: Real-Time Communication in Browsers: 5.6.4 RTCIceTransportState Enum</see>
    /// </remarks>
    [ESName("completed")]
    Completed = 5,

    /// <summary>
    /// JavaScript 字符串取值 “connected”；属于 RTCIceTransportState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcicetransportstate-connected">WebRTC: Real-Time Communication in Browsers: 5.6.4 RTCIceTransportState Enum</see>
    /// </remarks>
    [ESName("connected")]
    Connected = 6
}

/// <summary>
/// WebIDL enum RTCPeerConnectionState。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcpeerconnectionstate">WebRTC: Real-Time Communication in Browsers: 4.3.3 RTCPeerConnectionState Enum</see>
/// </remarks>
[String]
[ESName("RTCPeerConnectionState")]
public enum RTCPeerConnectionState
{
    /// <summary>
    /// JavaScript 字符串取值 “closed”；属于 RTCPeerConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcpeerconnectionstate-closed">WebRTC: Real-Time Communication in Browsers: 4.3.3 RTCPeerConnectionState Enum</see>
    /// </remarks>
    [ESName("closed")]
    Closed = 0,

    /// <summary>
    /// JavaScript 字符串取值 “failed”；属于 RTCPeerConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcpeerconnectionstate-failed">WebRTC: Real-Time Communication in Browsers: 4.3.3 RTCPeerConnectionState Enum</see>
    /// </remarks>
    [ESName("failed")]
    Failed = 1,

    /// <summary>
    /// JavaScript 字符串取值 “disconnected”；属于 RTCPeerConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcpeerconnectionstate-disconnected">WebRTC: Real-Time Communication in Browsers: 4.3.3 RTCPeerConnectionState Enum</see>
    /// </remarks>
    [ESName("disconnected")]
    Disconnected = 2,

    /// <summary>
    /// JavaScript 字符串取值 “new”；属于 RTCPeerConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcpeerconnectionstate-new">WebRTC: Real-Time Communication in Browsers: 4.3.3 RTCPeerConnectionState Enum</see>
    /// </remarks>
    [ESName("new")]
    New = 3,

    /// <summary>
    /// JavaScript 字符串取值 “connecting”；属于 RTCPeerConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcpeerconnectionstate-connecting">WebRTC: Real-Time Communication in Browsers: 4.3.3 RTCPeerConnectionState Enum</see>
    /// </remarks>
    [ESName("connecting")]
    Connecting = 4,

    /// <summary>
    /// JavaScript 字符串取值 “connected”；属于 RTCPeerConnectionState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcpeerconnectionstate-connected">WebRTC: Real-Time Communication in Browsers: 4.3.3 RTCPeerConnectionState Enum</see>
    /// </remarks>
    [ESName("connected")]
    Connected = 5
}

/// <summary>
/// WebIDL enum RTCPriorityType。定义于 WebRTC Priority Control API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-priority/#enumdef-rtcprioritytype">WebRTC Priority Control API: 3.1 RTCPriorityType Enum</see>
/// </remarks>
[String]
[ESName("RTCPriorityType")]
public enum RTCPriorityType
{
    /// <summary>
    /// JavaScript 字符串取值 “very-low”；属于 RTCPriorityType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-priority/#dom-rtcprioritytype-very-low">WebRTC Priority Control API: 3.1 RTCPriorityType Enum</see>
    /// </remarks>
    [ESName("very-low")]
    VeryLow = 0,

    /// <summary>
    /// JavaScript 字符串取值 “low”；属于 RTCPriorityType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-priority/#dom-rtcprioritytype-low">WebRTC Priority Control API: 3.1 RTCPriorityType Enum</see>
    /// </remarks>
    [ESName("low")]
    Low = 1,

    /// <summary>
    /// JavaScript 字符串取值 “medium”；属于 RTCPriorityType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-priority/#dom-rtcprioritytype-medium">WebRTC Priority Control API: 3.1 RTCPriorityType Enum</see>
    /// </remarks>
    [ESName("medium")]
    Medium = 2,

    /// <summary>
    /// JavaScript 字符串取值 “high”；属于 RTCPriorityType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-priority/#dom-rtcprioritytype-high">WebRTC Priority Control API: 3.1 RTCPriorityType Enum</see>
    /// </remarks>
    [ESName("high")]
    High = 3
}

/// <summary>
/// WebIDL enum RTCQualityLimitationReason。定义于 Identifiers for WebRTC&apos;s Statistics API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcqualitylimitationreason">Identifiers for WebRTC&apos;s Statistics API: 8.9 RTCQualityLimitationReason enum</see>
/// </remarks>
[String]
[ESName("RTCQualityLimitationReason")]
public enum RTCQualityLimitationReason
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 RTCQualityLimitationReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcqualitylimitationreason-none">Identifiers for WebRTC&apos;s Statistics API: 8.9 RTCQualityLimitationReason enum</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “cpu”；属于 RTCQualityLimitationReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcqualitylimitationreason-cpu">Identifiers for WebRTC&apos;s Statistics API: 8.9 RTCQualityLimitationReason enum</see>
    /// </remarks>
    [ESName("cpu")]
    Cpu = 1,

    /// <summary>
    /// JavaScript 字符串取值 “bandwidth”；属于 RTCQualityLimitationReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcqualitylimitationreason-bandwidth">Identifiers for WebRTC&apos;s Statistics API: 8.9 RTCQualityLimitationReason enum</see>
    /// </remarks>
    [ESName("bandwidth")]
    Bandwidth = 2,

    /// <summary>
    /// JavaScript 字符串取值 “other”；属于 RTCQualityLimitationReason 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcqualitylimitationreason-other">Identifiers for WebRTC&apos;s Statistics API: 8.9 RTCQualityLimitationReason enum</see>
    /// </remarks>
    [ESName("other")]
    Other = 3
}

/// <summary>
/// WebIDL enum RTCRtcpMuxPolicy。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcrtcpmuxpolicy">WebRTC: Real-Time Communication in Browsers: 4.2.5 RTCRtcpMuxPolicy Enum</see>
/// </remarks>
[String]
[ESName("RTCRtcpMuxPolicy")]
public enum RTCRtcpMuxPolicy
{
    /// <summary>
    /// JavaScript 字符串取值 “require”；属于 RTCRtcpMuxPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcrtcpmuxpolicy-require">WebRTC: Real-Time Communication in Browsers: 4.2.5 RTCRtcpMuxPolicy Enum</see>
    /// </remarks>
    [ESName("require")]
    Require = 0
}

/// <summary>
/// WebIDL enum RTCRtpHeaderEncryptionPolicy。定义于 WebRTC Extensions。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-extensions/#dom-rtcrtpheaderencryptionpolicy">WebRTC Extensions: 12.1 RTCRtpHeaderEncryptionPolicy Enum</see>
/// </remarks>
[String]
[ESName("RTCRtpHeaderEncryptionPolicy")]
public enum RTCRtpHeaderEncryptionPolicy
{
    /// <summary>
    /// JavaScript 字符串取值 “disable”；属于 RTCRtpHeaderEncryptionPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-extensions/#dom-rtcrtpheaderencryptionpolicy-disable">WebRTC Extensions: 12.1 RTCRtpHeaderEncryptionPolicy Enum</see>
    /// </remarks>
    [ESName("disable")]
    Disable = 0,

    /// <summary>
    /// JavaScript 字符串取值 “negotiate”；属于 RTCRtpHeaderEncryptionPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-extensions/#dom-rtcrtpheaderencryptionpolicy-negotiate">WebRTC Extensions: 12.1 RTCRtpHeaderEncryptionPolicy Enum</see>
    /// </remarks>
    [ESName("negotiate")]
    Negotiate = 1,

    /// <summary>
    /// JavaScript 字符串取值 “require”；属于 RTCRtpHeaderEncryptionPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-extensions/#dom-rtcrtpheaderencryptionpolicy-require">WebRTC Extensions: 12.1 RTCRtpHeaderEncryptionPolicy Enum</see>
    /// </remarks>
    [ESName("require")]
    Require = 2
}

/// <summary>
/// WebIDL enum RTCRtpScriptTransformType。定义于 WebRTC Encoded Transform。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-encoded-transform/#enumdef-rtcrtpscripttransformtype">WebRTC Encoded Transform: 5 RTCRtpScriptTransform interface</see>
/// </remarks>
[String]
[ESName("RTCRtpScriptTransformType")]
public enum RTCRtpScriptTransformType
{
    /// <summary>
    /// JavaScript 字符串取值 “sframe”；属于 RTCRtpScriptTransformType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-encoded-transform/#dom-rtcrtpscripttransformtype-sframe">WebRTC Encoded Transform: 5 RTCRtpScriptTransform interface</see>
    /// </remarks>
    [ESName("sframe")]
    Sframe = 0
}

/// <summary>
/// WebIDL enum RTCRtpTransceiverDirection。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcrtptransceiverdirection">WebRTC: Real-Time Communication in Browsers: 5.1 RTCPeerConnection Interface Extensions</see>
/// </remarks>
[String]
[ESName("RTCRtpTransceiverDirection")]
public enum RTCRtpTransceiverDirection
{
    /// <summary>
    /// JavaScript 字符串取值 “sendrecv”；属于 RTCRtpTransceiverDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcrtptransceiverdirection-sendrecv">WebRTC: Real-Time Communication in Browsers: 5.1 RTCPeerConnection Interface Extensions</see>
    /// </remarks>
    [ESName("sendrecv")]
    Sendrecv = 0,

    /// <summary>
    /// JavaScript 字符串取值 “sendonly”；属于 RTCRtpTransceiverDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcrtptransceiverdirection-sendonly">WebRTC: Real-Time Communication in Browsers: 5.1 RTCPeerConnection Interface Extensions</see>
    /// </remarks>
    [ESName("sendonly")]
    Sendonly = 1,

    /// <summary>
    /// JavaScript 字符串取值 “recvonly”；属于 RTCRtpTransceiverDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcrtptransceiverdirection-recvonly">WebRTC: Real-Time Communication in Browsers: 5.1 RTCPeerConnection Interface Extensions</see>
    /// </remarks>
    [ESName("recvonly")]
    Recvonly = 2,

    /// <summary>
    /// JavaScript 字符串取值 “inactive”；属于 RTCRtpTransceiverDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcrtptransceiverdirection-inactive">WebRTC: Real-Time Communication in Browsers: 5.1 RTCPeerConnection Interface Extensions</see>
    /// </remarks>
    [ESName("inactive")]
    Inactive = 3,

    /// <summary>
    /// JavaScript 字符串取值 “stopped”；属于 RTCRtpTransceiverDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcrtptransceiverdirection-stopped">WebRTC: Real-Time Communication in Browsers: 5.1 RTCPeerConnection Interface Extensions</see>
    /// </remarks>
    [ESName("stopped")]
    Stopped = 4
}

/// <summary>
/// WebIDL enum RTCSctpTransportState。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcsctptransportstate">WebRTC: Real-Time Communication in Browsers: 6.1.2 RTCSctpTransportState Enum</see>
/// </remarks>
[String]
[ESName("RTCSctpTransportState")]
public enum RTCSctpTransportState
{
    /// <summary>
    /// JavaScript 字符串取值 “connecting”；属于 RTCSctpTransportState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#idl-def-RTCSctpTransportState.connecting">WebRTC: Real-Time Communication in Browsers: 6.1.2 RTCSctpTransportState Enum</see>
    /// </remarks>
    [ESName("connecting")]
    Connecting = 0,

    /// <summary>
    /// JavaScript 字符串取值 “connected”；属于 RTCSctpTransportState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#idl-def-RTCSctpTransportState.connected">WebRTC: Real-Time Communication in Browsers: 6.1.2 RTCSctpTransportState Enum</see>
    /// </remarks>
    [ESName("connected")]
    Connected = 1,

    /// <summary>
    /// JavaScript 字符串取值 “closed”；属于 RTCSctpTransportState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#idl-def-RTCSctpTransportState.closed">WebRTC: Real-Time Communication in Browsers: 6.1.2 RTCSctpTransportState Enum</see>
    /// </remarks>
    [ESName("closed")]
    Closed = 2
}

/// <summary>
/// WebIDL enum RTCSdpType。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcsdptype">WebRTC: Real-Time Communication in Browsers: 4.6.1 RTCSdpType</see>
/// </remarks>
[String]
[ESName("RTCSdpType")]
public enum RTCSdpType
{
    /// <summary>
    /// JavaScript 字符串取值 “offer”；属于 RTCSdpType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcsdptype-offer">WebRTC: Real-Time Communication in Browsers: 4.6.1 RTCSdpType</see>
    /// </remarks>
    [ESName("offer")]
    Offer = 0,

    /// <summary>
    /// JavaScript 字符串取值 “pranswer”；属于 RTCSdpType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcsdptype-pranswer">WebRTC: Real-Time Communication in Browsers: 4.6.1 RTCSdpType</see>
    /// </remarks>
    [ESName("pranswer")]
    Pranswer = 1,

    /// <summary>
    /// JavaScript 字符串取值 “answer”；属于 RTCSdpType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcsdptype-answer">WebRTC: Real-Time Communication in Browsers: 4.6.1 RTCSdpType</see>
    /// </remarks>
    [ESName("answer")]
    Answer = 2,

    /// <summary>
    /// JavaScript 字符串取值 “rollback”；属于 RTCSdpType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcsdptype-rollback">WebRTC: Real-Time Communication in Browsers: 4.6.1 RTCSdpType</see>
    /// </remarks>
    [ESName("rollback")]
    Rollback = 3
}

/// <summary>
/// WebIDL enum RTCSignalingState。定义于 WebRTC: Real-Time Communication in Browsers。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcsignalingstate">WebRTC: Real-Time Communication in Browsers: 4.3.1 RTCSignalingState Enum</see>
/// </remarks>
[String]
[ESName("RTCSignalingState")]
public enum RTCSignalingState
{
    /// <summary>
    /// JavaScript 字符串取值 “stable”；属于 RTCSignalingState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcsignalingstate-stable">WebRTC: Real-Time Communication in Browsers: 4.3.1 RTCSignalingState Enum</see>
    /// </remarks>
    [ESName("stable")]
    Stable = 0,

    /// <summary>
    /// JavaScript 字符串取值 “have-local-offer”；属于 RTCSignalingState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcsignalingstate-have-local-offer">WebRTC: Real-Time Communication in Browsers: 4.3.1 RTCSignalingState Enum</see>
    /// </remarks>
    [ESName("have-local-offer")]
    HaveLocalOffer = 1,

    /// <summary>
    /// JavaScript 字符串取值 “have-remote-offer”；属于 RTCSignalingState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcsignalingstate-have-remote-offer">WebRTC: Real-Time Communication in Browsers: 4.3.1 RTCSignalingState Enum</see>
    /// </remarks>
    [ESName("have-remote-offer")]
    HaveRemoteOffer = 2,

    /// <summary>
    /// JavaScript 字符串取值 “have-local-pranswer”；属于 RTCSignalingState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcsignalingstate-have-local-pranswer">WebRTC: Real-Time Communication in Browsers: 4.3.1 RTCSignalingState Enum</see>
    /// </remarks>
    [ESName("have-local-pranswer")]
    HaveLocalPranswer = 3,

    /// <summary>
    /// JavaScript 字符串取值 “have-remote-pranswer”；属于 RTCSignalingState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcsignalingstate-have-remote-pranswer">WebRTC: Real-Time Communication in Browsers: 4.3.1 RTCSignalingState Enum</see>
    /// </remarks>
    [ESName("have-remote-pranswer")]
    HaveRemotePranswer = 4,

    /// <summary>
    /// JavaScript 字符串取值 “closed”；属于 RTCSignalingState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-pc/#dom-rtcsignalingstate-closed">WebRTC: Real-Time Communication in Browsers: 4.3.1 RTCSignalingState Enum</see>
    /// </remarks>
    [ESName("closed")]
    Closed = 5
}

/// <summary>
/// WebIDL enum RTCStatsIceCandidatePairState。定义于 Identifiers for WebRTC&apos;s Statistics API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatsicecandidatepairstate">Identifiers for WebRTC&apos;s Statistics API: 8.19.1 RTCStatsIceCandidatePairState enum</see>
/// </remarks>
[String]
[ESName("RTCStatsIceCandidatePairState")]
public enum RTCStatsIceCandidatePairState
{
    /// <summary>
    /// JavaScript 字符串取值 “frozen”；属于 RTCStatsIceCandidatePairState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatsicecandidatepairstate-frozen">Identifiers for WebRTC&apos;s Statistics API: 8.19.1 RTCStatsIceCandidatePairState enum</see>
    /// </remarks>
    [ESName("frozen")]
    Frozen = 0,

    /// <summary>
    /// JavaScript 字符串取值 “waiting”；属于 RTCStatsIceCandidatePairState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatsicecandidatepairstate-waiting">Identifiers for WebRTC&apos;s Statistics API: 8.19.1 RTCStatsIceCandidatePairState enum</see>
    /// </remarks>
    [ESName("waiting")]
    Waiting = 1,

    /// <summary>
    /// JavaScript 字符串取值 “in-progress”；属于 RTCStatsIceCandidatePairState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatsicecandidatepairstate-in-progress">Identifiers for WebRTC&apos;s Statistics API: 8.19.1 RTCStatsIceCandidatePairState enum</see>
    /// </remarks>
    [ESName("in-progress")]
    InProgress = 2,

    /// <summary>
    /// JavaScript 字符串取值 “failed”；属于 RTCStatsIceCandidatePairState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatsicecandidatepairstate-failed">Identifiers for WebRTC&apos;s Statistics API: 8.19.1 RTCStatsIceCandidatePairState enum</see>
    /// </remarks>
    [ESName("failed")]
    Failed = 3,

    /// <summary>
    /// JavaScript 字符串取值 “succeeded”；属于 RTCStatsIceCandidatePairState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatsicecandidatepairstate-succeeded">Identifiers for WebRTC&apos;s Statistics API: 8.19.1 RTCStatsIceCandidatePairState enum</see>
    /// </remarks>
    [ESName("succeeded")]
    Succeeded = 4
}

/// <summary>
/// WebIDL enum RTCStatsType。定义于 Identifiers for WebRTC&apos;s Statistics API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatstype">Identifiers for WebRTC&apos;s Statistics API: 7.1 RTCStatsType enum</see>
/// </remarks>
[String]
[ESName("RTCStatsType")]
public enum RTCStatsType
{
    /// <summary>
    /// JavaScript 字符串取值 “codec”；属于 RTCStatsType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatstype-codec">Identifiers for WebRTC&apos;s Statistics API: 7.1 RTCStatsType enum</see>
    /// </remarks>
    [ESName("codec")]
    Codec = 0,

    /// <summary>
    /// JavaScript 字符串取值 “inbound-rtp”；属于 RTCStatsType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatstype-inbound-rtp">Identifiers for WebRTC&apos;s Statistics API: 7.1 RTCStatsType enum</see>
    /// </remarks>
    [ESName("inbound-rtp")]
    InboundRtp = 1,

    /// <summary>
    /// JavaScript 字符串取值 “outbound-rtp”；属于 RTCStatsType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatstype-outbound-rtp">Identifiers for WebRTC&apos;s Statistics API: 7.1 RTCStatsType enum</see>
    /// </remarks>
    [ESName("outbound-rtp")]
    OutboundRtp = 2,

    /// <summary>
    /// JavaScript 字符串取值 “remote-inbound-rtp”；属于 RTCStatsType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatstype-remote-inbound-rtp">Identifiers for WebRTC&apos;s Statistics API: 7.1 RTCStatsType enum</see>
    /// </remarks>
    [ESName("remote-inbound-rtp")]
    RemoteInboundRtp = 3,

    /// <summary>
    /// JavaScript 字符串取值 “remote-outbound-rtp”；属于 RTCStatsType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatstype-remote-outbound-rtp">Identifiers for WebRTC&apos;s Statistics API: 7.1 RTCStatsType enum</see>
    /// </remarks>
    [ESName("remote-outbound-rtp")]
    RemoteOutboundRtp = 4,

    /// <summary>
    /// JavaScript 字符串取值 “media-source”；属于 RTCStatsType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatstype-media-source">Identifiers for WebRTC&apos;s Statistics API: 7.1 RTCStatsType enum</see>
    /// </remarks>
    [ESName("media-source")]
    MediaSource = 5,

    /// <summary>
    /// JavaScript 字符串取值 “media-playout”；属于 RTCStatsType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatstype-media-playout">Identifiers for WebRTC&apos;s Statistics API: 7.1 RTCStatsType enum</see>
    /// </remarks>
    [ESName("media-playout")]
    MediaPlayout = 6,

    /// <summary>
    /// JavaScript 字符串取值 “peer-connection”；属于 RTCStatsType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatstype-peer-connection">Identifiers for WebRTC&apos;s Statistics API: 7.1 RTCStatsType enum</see>
    /// </remarks>
    [ESName("peer-connection")]
    PeerConnection = 7,

    /// <summary>
    /// JavaScript 字符串取值 “data-channel”；属于 RTCStatsType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatstype-data-channel">Identifiers for WebRTC&apos;s Statistics API: 7.1 RTCStatsType enum</see>
    /// </remarks>
    [ESName("data-channel")]
    DataChannel = 8,

    /// <summary>
    /// JavaScript 字符串取值 “transport”；属于 RTCStatsType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatstype-transport">Identifiers for WebRTC&apos;s Statistics API: 7.1 RTCStatsType enum</see>
    /// </remarks>
    [ESName("transport")]
    Transport = 9,

    /// <summary>
    /// JavaScript 字符串取值 “candidate-pair”；属于 RTCStatsType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatstype-candidate-pair">Identifiers for WebRTC&apos;s Statistics API: 7.1 RTCStatsType enum</see>
    /// </remarks>
    [ESName("candidate-pair")]
    CandidatePair = 10,

    /// <summary>
    /// JavaScript 字符串取值 “local-candidate”；属于 RTCStatsType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatstype-local-candidate">Identifiers for WebRTC&apos;s Statistics API: 7.1 RTCStatsType enum</see>
    /// </remarks>
    [ESName("local-candidate")]
    LocalCandidate = 11,

    /// <summary>
    /// JavaScript 字符串取值 “remote-candidate”；属于 RTCStatsType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatstype-remote-candidate">Identifiers for WebRTC&apos;s Statistics API: 7.1 RTCStatsType enum</see>
    /// </remarks>
    [ESName("remote-candidate")]
    RemoteCandidate = 12,

    /// <summary>
    /// JavaScript 字符串取值 “certificate”；属于 RTCStatsType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-stats/#dom-rtcstatstype-certificate">Identifiers for WebRTC&apos;s Statistics API: 7.1 RTCStatsType enum</see>
    /// </remarks>
    [ESName("certificate")]
    Certificate = 13
}

/// <summary>
/// WebIDL enum ReadableStreamReaderMode。定义于 Streams Standard。
/// </summary>
/// <remarks>
/// <see href="https://streams.spec.whatwg.org/#enumdef-readablestreamreadermode">Streams Standard: 4.2.1 Interface definition</see>
/// </remarks>
[String]
[ESName("ReadableStreamReaderMode")]
public enum ReadableStreamReaderMode
{
    /// <summary>
    /// JavaScript 字符串取值 “byob”；属于 ReadableStreamReaderMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://streams.spec.whatwg.org/#dom-readablestreamreadermode-byob">Streams Standard: 4.2.1 Interface definition</see>
    /// </remarks>
    /// <example>
    /// <code>reader = stream.getReader({ mode: &quot;byob&quot; })</code>
    /// </example>
    [ESName("byob")]
    Byob = 0
}

/// <summary>
/// WebIDL enum ReadableStreamType。定义于 Streams Standard。
/// </summary>
/// <remarks>
/// <see href="https://streams.spec.whatwg.org/#enumdef-readablestreamtype">Streams Standard: 4.2.3 The underlying source API</see>
/// </remarks>
[String]
[ESName("ReadableStreamType")]
public enum ReadableStreamType
{
    /// <summary>
    /// JavaScript 字符串取值 “bytes”；属于 ReadableStreamType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://streams.spec.whatwg.org/#dom-readablestreamtype-bytes">Streams Standard: 4.2.3 The underlying source API</see>
    /// </remarks>
    [ESName("bytes")]
    Bytes = 0
}

/// <summary>
/// WebIDL enum ReadyState。定义于 Media Source Extensions™。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/media-source/#dom-readystate">Media Source Extensions™: 3 MediaSource interface</see>
/// </remarks>
[String]
[ESName("ReadyState")]
public enum ReadyState
{
    /// <summary>
    /// JavaScript 字符串取值 “closed”；属于 ReadyState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-source/#dom-readystate-closed">Media Source Extensions™: 3 MediaSource interface</see>
    /// </remarks>
    [ESName("closed")]
    Closed = 0,

    /// <summary>
    /// JavaScript 字符串取值 “open”；属于 ReadyState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-source/#dom-readystate-open">Media Source Extensions™: 3 MediaSource interface</see>
    /// </remarks>
    [ESName("open")]
    Open = 1,

    /// <summary>
    /// JavaScript 字符串取值 “ended”；属于 ReadyState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-source/#dom-readystate-ended">Media Source Extensions™: 3 MediaSource interface</see>
    /// </remarks>
    [ESName("ended")]
    Ended = 2
}

/// <summary>
/// WebIDL enum RecordingState。定义于 MediaStream Recording。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-record/#enumdef-recordingstate">MediaStream Recording: 2.7 RecordingState</see>
/// </remarks>
[String]
[ESName("RecordingState")]
public enum RecordingState
{
    /// <summary>
    /// JavaScript 字符串取值 “inactive”；属于 RecordingState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-record/#dom-recordingstate-inactive">MediaStream Recording: 2.7.1 Values</see>
    /// </remarks>
    [ESName("inactive")]
    Inactive = 0,

    /// <summary>
    /// JavaScript 字符串取值 “recording”；属于 RecordingState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-record/#dom-recordingstate-recording">MediaStream Recording: 2.7.1 Values</see>
    /// </remarks>
    [ESName("recording")]
    Recording = 1,

    /// <summary>
    /// JavaScript 字符串取值 “paused”；属于 RecordingState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-record/#dom-recordingstate-paused">MediaStream Recording: 2.7.1 Values</see>
    /// </remarks>
    [ESName("paused")]
    Paused = 2
}

/// <summary>
/// WebIDL enum RedEyeReduction。定义于 MediaStream Image Capture。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-image/#enumdef-redeyereduction">MediaStream Image Capture: 7 RedEyeReduction</see>
/// </remarks>
[String]
[ESName("RedEyeReduction")]
public enum RedEyeReduction
{
    /// <summary>
    /// JavaScript 字符串取值 “never”；属于 RedEyeReduction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-image/#dom-redeyereduction-never">MediaStream Image Capture: 7.1 Values</see>
    /// </remarks>
    [ESName("never")]
    Never = 0,

    /// <summary>
    /// JavaScript 字符串取值 “always”；属于 RedEyeReduction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-image/#dom-redeyereduction-always">MediaStream Image Capture: 7.1 Values</see>
    /// </remarks>
    [ESName("always")]
    Always = 1,

    /// <summary>
    /// JavaScript 字符串取值 “controllable”；属于 RedEyeReduction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-image/#dom-redeyereduction-controllable">MediaStream Image Capture: 7.1 Values</see>
    /// </remarks>
    [ESName("controllable")]
    Controllable = 2
}

/// <summary>
/// WebIDL enum ReferrerPolicy。定义于 Referrer Policy。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webappsec-referrer-policy/#enumdef-referrerpolicy">Referrer Policy: 3 Referrer Policies</see>
/// </remarks>
[String]
[ESName("ReferrerPolicy")]
public enum ReferrerPolicy
{
    /// <summary>
    /// JavaScript 字符串取值 “”；属于 ReferrerPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webappsec-referrer-policy/">Referrer Policy: ReferrerPolicy.</see>
    /// </remarks>
    [ESName("")]
    Empty = 0,

    /// <summary>
    /// JavaScript 字符串取值 “no-referrer”；属于 ReferrerPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webappsec-referrer-policy/#dom-referrerpolicy-no-referrer">Referrer Policy: 3 Referrer Policies</see>
    /// </remarks>
    [ESName("no-referrer")]
    NoReferrer = 1,

    /// <summary>
    /// JavaScript 字符串取值 “no-referrer-when-downgrade”；属于 ReferrerPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webappsec-referrer-policy/#dom-referrerpolicy-no-referrer-when-downgrade">Referrer Policy: 3 Referrer Policies</see>
    /// </remarks>
    [ESName("no-referrer-when-downgrade")]
    NoReferrerWhenDowngrade = 2,

    /// <summary>
    /// JavaScript 字符串取值 “same-origin”；属于 ReferrerPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webappsec-referrer-policy/#dom-referrerpolicy-same-origin">Referrer Policy: 3 Referrer Policies</see>
    /// </remarks>
    [ESName("same-origin")]
    SameOrigin = 3,

    /// <summary>
    /// JavaScript 字符串取值 “origin”；属于 ReferrerPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webappsec-referrer-policy/#dom-referrerpolicy-origin">Referrer Policy: 3 Referrer Policies</see>
    /// </remarks>
    [ESName("origin")]
    Origin = 4,

    /// <summary>
    /// JavaScript 字符串取值 “strict-origin”；属于 ReferrerPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webappsec-referrer-policy/#dom-referrerpolicy-strict-origin">Referrer Policy: 3 Referrer Policies</see>
    /// </remarks>
    [ESName("strict-origin")]
    StrictOrigin = 5,

    /// <summary>
    /// JavaScript 字符串取值 “origin-when-cross-origin”；属于 ReferrerPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webappsec-referrer-policy/#dom-referrerpolicy-origin-when-cross-origin">Referrer Policy: 3 Referrer Policies</see>
    /// </remarks>
    [ESName("origin-when-cross-origin")]
    OriginWhenCrossOrigin = 6,

    /// <summary>
    /// JavaScript 字符串取值 “strict-origin-when-cross-origin”；属于 ReferrerPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webappsec-referrer-policy/#dom-referrerpolicy-strict-origin-when-cross-origin">Referrer Policy: 3 Referrer Policies</see>
    /// </remarks>
    [ESName("strict-origin-when-cross-origin")]
    StrictOriginWhenCrossOrigin = 7,

    /// <summary>
    /// JavaScript 字符串取值 “unsafe-url”；属于 ReferrerPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webappsec-referrer-policy/#dom-referrerpolicy-unsafe-url">Referrer Policy: 3 Referrer Policies</see>
    /// </remarks>
    [ESName("unsafe-url")]
    UnsafeUrl = 8
}

/// <summary>
/// WebIDL enum RefreshPolicy。定义于 Private State Token API。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/trust-token-api/#enumdef-refreshpolicy">Private State Token API: 6.1 Definitions</see>
/// </remarks>
[String]
[ESName("RefreshPolicy")]
public enum RefreshPolicy
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 RefreshPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/trust-token-api/#dom-refreshpolicy-none">Private State Token API: Private State Token API</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “refresh”；属于 RefreshPolicy 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/trust-token-api/#dom-refreshpolicy-refresh">Private State Token API: Private State Token API</see>
    /// </remarks>
    [ESName("refresh")]
    Refresh = 1
}

/// <summary>
/// WebIDL enum RemotePlaybackState。定义于 Remote Playback API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/remote-playback/#dom-remoteplaybackstate">Remote Playback API: 5.2 RemotePlayback interface</see>
/// </remarks>
[String]
[ESName("RemotePlaybackState")]
public enum RemotePlaybackState
{
    /// <summary>
    /// JavaScript 字符串取值 “connecting”；属于 RemotePlaybackState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/remote-playback/#dom-remoteplaybackstate-connecting">Remote Playback API: 5.2.3 The state attribute</see>
    /// </remarks>
    [ESName("connecting")]
    Connecting = 0,

    /// <summary>
    /// JavaScript 字符串取值 “connected”；属于 RemotePlaybackState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/remote-playback/#dom-remoteplaybackstate-connected">Remote Playback API: 5.2.3 The state attribute</see>
    /// </remarks>
    [ESName("connected")]
    Connected = 1,

    /// <summary>
    /// JavaScript 字符串取值 “disconnected”；属于 RemotePlaybackState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/remote-playback/#dom-remoteplaybackstate-disconnected">Remote Playback API: 5.2.3 The state attribute</see>
    /// </remarks>
    [ESName("disconnected")]
    Disconnected = 2
}

/// <summary>
/// WebIDL enum RenderBlockingStatusType。定义于 Resource Timing。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/resource-timing/#enumdef-renderblockingstatustype">Resource Timing: 3.4.1 RenderBlockingStatusType enum</see>
/// </remarks>
[String]
[ESName("RenderBlockingStatusType")]
public enum RenderBlockingStatusType
{
    /// <summary>
    /// JavaScript 字符串取值 “blocking”；属于 RenderBlockingStatusType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/resource-timing/#dom-renderblockingstatustype-blocking">Resource Timing: 3.4.1 RenderBlockingStatusType enum</see>
    /// </remarks>
    [ESName("blocking")]
    Blocking = 0,

    /// <summary>
    /// JavaScript 字符串取值 “non-blocking”；属于 RenderBlockingStatusType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/resource-timing/#dom-renderblockingstatustype-non-blocking">Resource Timing: 3.4.1 RenderBlockingStatusType enum</see>
    /// </remarks>
    [ESName("non-blocking")]
    NonBlocking = 1
}

/// <summary>
/// WebIDL enum RequestCache。定义于 Fetch Standard。
/// </summary>
/// <remarks>
/// <see href="https://fetch.spec.whatwg.org/#requestcache">Fetch Standard: 5.4 Request class</see>
/// </remarks>
[String]
[ESName("RequestCache")]
public enum RequestCache
{
    /// <summary>
    /// JavaScript 字符串取值 “default”；属于 RequestCache 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestcache-default">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("default")]
    Default = 0,

    /// <summary>
    /// JavaScript 字符串取值 “no-store”；属于 RequestCache 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestcache-no-store">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("no-store")]
    NoStore = 1,

    /// <summary>
    /// JavaScript 字符串取值 “reload”；属于 RequestCache 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestcache-reload">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("reload")]
    Reload = 2,

    /// <summary>
    /// JavaScript 字符串取值 “no-cache”；属于 RequestCache 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestcache-no-cache">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("no-cache")]
    NoCache = 3,

    /// <summary>
    /// JavaScript 字符串取值 “force-cache”；属于 RequestCache 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestcache-force-cache">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("force-cache")]
    ForceCache = 4,

    /// <summary>
    /// JavaScript 字符串取值 “only-if-cached”；属于 RequestCache 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestcache-only-if-cached">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("only-if-cached")]
    OnlyIfCached = 5
}

/// <summary>
/// WebIDL enum RequestCredentials。定义于 Fetch Standard。
/// </summary>
/// <remarks>
/// <see href="https://fetch.spec.whatwg.org/#requestcredentials">Fetch Standard: 5.4 Request class</see>
/// </remarks>
[String]
[ESName("RequestCredentials")]
public enum RequestCredentials
{
    /// <summary>
    /// JavaScript 字符串取值 “omit”；属于 RequestCredentials 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestcredentials-omit">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("omit")]
    Omit = 0,

    /// <summary>
    /// JavaScript 字符串取值 “same-origin”；属于 RequestCredentials 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestcredentials-same-origin">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("same-origin")]
    SameOrigin = 1,

    /// <summary>
    /// JavaScript 字符串取值 “include”；属于 RequestCredentials 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestcredentials-include">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("include")]
    Include = 2
}

/// <summary>
/// WebIDL enum RequestDestination。定义于 Fetch Standard。
/// </summary>
/// <remarks>
/// <see href="https://fetch.spec.whatwg.org/#requestdestination">Fetch Standard: 5.4 Request class</see>
/// </remarks>
[String]
[ESName("RequestDestination")]
public enum RequestDestination
{
    /// <summary>
    /// JavaScript 字符串取值 “”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/">Fetch Standard: RequestDestination.</see>
    /// </remarks>
    [ESName("")]
    Empty = 0,

    /// <summary>
    /// JavaScript 字符串取值 “audio”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-audio">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("audio")]
    Audio = 1,

    /// <summary>
    /// JavaScript 字符串取值 “audioworklet”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-audioworklet">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("audioworklet")]
    Audioworklet = 2,

    /// <summary>
    /// JavaScript 字符串取值 “document”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-document">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("document")]
    Document = 3,

    /// <summary>
    /// JavaScript 字符串取值 “embed”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-embed">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("embed")]
    Embed = 4,

    /// <summary>
    /// JavaScript 字符串取值 “font”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-font">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("font")]
    Font = 5,

    /// <summary>
    /// JavaScript 字符串取值 “frame”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-frame">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("frame")]
    Frame = 6,

    /// <summary>
    /// JavaScript 字符串取值 “iframe”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-iframe">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("iframe")]
    Iframe = 7,

    /// <summary>
    /// JavaScript 字符串取值 “image”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-image">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("image")]
    Image = 8,

    /// <summary>
    /// JavaScript 字符串取值 “json”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-json">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("json")]
    Json = 9,

    /// <summary>
    /// JavaScript 字符串取值 “manifest”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-manifest">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("manifest")]
    Manifest = 10,

    /// <summary>
    /// JavaScript 字符串取值 “object”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-object">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("object")]
    Object = 11,

    /// <summary>
    /// JavaScript 字符串取值 “paintworklet”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-paintworklet">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("paintworklet")]
    Paintworklet = 12,

    /// <summary>
    /// JavaScript 字符串取值 “report”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-report">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("report")]
    Report = 13,

    /// <summary>
    /// JavaScript 字符串取值 “script”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-script">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("script")]
    Script = 14,

    /// <summary>
    /// JavaScript 字符串取值 “sharedworker”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-sharedworker">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("sharedworker")]
    Sharedworker = 15,

    /// <summary>
    /// JavaScript 字符串取值 “style”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-style">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("style")]
    Style = 16,

    /// <summary>
    /// JavaScript 字符串取值 “text”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-text">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("text")]
    Text = 17,

    /// <summary>
    /// JavaScript 字符串取值 “track”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-track">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("track")]
    Track = 18,

    /// <summary>
    /// JavaScript 字符串取值 “video”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-video">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("video")]
    Video = 19,

    /// <summary>
    /// JavaScript 字符串取值 “worker”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-worker">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("worker")]
    Worker = 20,

    /// <summary>
    /// JavaScript 字符串取值 “xslt”；属于 RequestDestination 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestdestination-xslt">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("xslt")]
    Xslt = 21
}

/// <summary>
/// WebIDL enum RequestDuplex。定义于 Fetch Standard。
/// </summary>
/// <remarks>
/// <see href="https://fetch.spec.whatwg.org/#enumdef-requestduplex">Fetch Standard: 5.4 Request class</see>
/// </remarks>
[String]
[ESName("RequestDuplex")]
public enum RequestDuplex
{
    /// <summary>
    /// JavaScript 字符串取值 “half”；属于 RequestDuplex 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestduplex-half">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("half")]
    Half = 0
}

/// <summary>
/// WebIDL enum RequestMode。定义于 Fetch Standard。
/// </summary>
/// <remarks>
/// <see href="https://fetch.spec.whatwg.org/#requestmode">Fetch Standard: 5.4 Request class</see>
/// </remarks>
[String]
[ESName("RequestMode")]
public enum RequestMode
{
    /// <summary>
    /// JavaScript 字符串取值 “navigate”；属于 RequestMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestmode-navigate">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("navigate")]
    Navigate = 0,

    /// <summary>
    /// JavaScript 字符串取值 “same-origin”；属于 RequestMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestmode-same-origin">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("same-origin")]
    SameOrigin = 1,

    /// <summary>
    /// JavaScript 字符串取值 “no-cors”；属于 RequestMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestmode-no-cors">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("no-cors")]
    NoCors = 2,

    /// <summary>
    /// JavaScript 字符串取值 “cors”；属于 RequestMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestmode-cors">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("cors")]
    Cors = 3
}

/// <summary>
/// WebIDL enum RequestPriority。定义于 Fetch Standard。
/// </summary>
/// <remarks>
/// <see href="https://fetch.spec.whatwg.org/#enumdef-requestpriority">Fetch Standard: 5.4 Request class</see>
/// </remarks>
[String]
[ESName("RequestPriority")]
public enum RequestPriority
{
    /// <summary>
    /// JavaScript 字符串取值 “high”；属于 RequestPriority 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestpriority-high">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("high")]
    High = 0,

    /// <summary>
    /// JavaScript 字符串取值 “low”；属于 RequestPriority 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestpriority-low">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("low")]
    Low = 1,

    /// <summary>
    /// JavaScript 字符串取值 “auto”；属于 RequestPriority 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestpriority-auto">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("auto")]
    Auto = 2
}

/// <summary>
/// WebIDL enum RequestRedirect。定义于 Fetch Standard。
/// </summary>
/// <remarks>
/// <see href="https://fetch.spec.whatwg.org/#requestredirect">Fetch Standard: 5.4 Request class</see>
/// </remarks>
[String]
[ESName("RequestRedirect")]
public enum RequestRedirect
{
    /// <summary>
    /// JavaScript 字符串取值 “follow”；属于 RequestRedirect 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestredirect-follow">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("follow")]
    Follow = 0,

    /// <summary>
    /// JavaScript 字符串取值 “error”；属于 RequestRedirect 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestredirect-error">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("error")]
    Error = 1,

    /// <summary>
    /// JavaScript 字符串取值 “manual”；属于 RequestRedirect 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-requestredirect-manual">Fetch Standard: 5.4 Request class</see>
    /// </remarks>
    [ESName("manual")]
    Manual = 2
}

/// <summary>
/// WebIDL enum ResidentKeyRequirement。定义于 Web Authentication: An API for accessing Public Key Credentials - Level 3。
/// </summary>
/// <remarks>
/// <see href="https://www.w3.org/TR/webauthn-3/#enumdef-residentkeyrequirement">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.4.6 Resident Key Requirement Enumeration (enum ResidentKeyRequirement)</see>
/// </remarks>
[String]
[ESName("ResidentKeyRequirement")]
public enum ResidentKeyRequirement
{
    /// <summary>
    /// JavaScript 字符串取值 “discouraged”；属于 ResidentKeyRequirement 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-residentkeyrequirement-discouraged">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.4.6 Resident Key Requirement Enumeration (enum ResidentKeyRequirement)</see>
    /// </remarks>
    [ESName("discouraged")]
    Discouraged = 0,

    /// <summary>
    /// JavaScript 字符串取值 “preferred”；属于 ResidentKeyRequirement 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-residentkeyrequirement-preferred">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.4.6 Resident Key Requirement Enumeration (enum ResidentKeyRequirement)</see>
    /// </remarks>
    [ESName("preferred")]
    Preferred = 1,

    /// <summary>
    /// JavaScript 字符串取值 “required”；属于 ResidentKeyRequirement 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-residentkeyrequirement-required">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.4.6 Resident Key Requirement Enumeration (enum ResidentKeyRequirement)</see>
    /// </remarks>
    [ESName("required")]
    Required = 2
}

/// <summary>
/// WebIDL enum ResizeObserverBoxOptions。定义于 Resize Observer Module Level 1。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/resize-observer-1/#enumdef-resizeobserverboxoptions">Resize Observer Module Level 1: 2.1 ResizeObserver interface</see>
/// </remarks>
[String]
[ESName("ResizeObserverBoxOptions")]
public enum ResizeObserverBoxOptions
{
    /// <summary>
    /// JavaScript 字符串取值 “border-box”；属于 ResizeObserverBoxOptions 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/resize-observer-1/#dom-resizeobserverboxoptions-border-box">Resize Observer Module Level 1: 2.1 ResizeObserver interface</see>
    /// </remarks>
    [ESName("border-box")]
    BorderBox = 0,

    /// <summary>
    /// JavaScript 字符串取值 “content-box”；属于 ResizeObserverBoxOptions 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/resize-observer-1/#dom-resizeobserverboxoptions-content-box">Resize Observer Module Level 1: 2.1 ResizeObserver interface</see>
    /// </remarks>
    [ESName("content-box")]
    ContentBox = 1,

    /// <summary>
    /// JavaScript 字符串取值 “device-pixel-content-box”；属于 ResizeObserverBoxOptions 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/resize-observer-1/#dom-resizeobserverboxoptions-device-pixel-content-box">Resize Observer Module Level 1: 2.1 ResizeObserver interface</see>
    /// </remarks>
    [ESName("device-pixel-content-box")]
    DevicePixelContentBox = 2
}

/// <summary>
/// WebIDL enum ResizeQuality。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#resizequality">HTML Standard: 8.11.2 The ImageBitmap interface</see>
/// </remarks>
[String]
[ESName("ResizeQuality")]
public enum ResizeQuality
{
    /// <summary>
    /// JavaScript 字符串取值 “pixelated”；属于 ResizeQuality 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#dom-resizequality-pixelated">HTML Standard: 8.11.2 The ImageBitmap interface</see>
    /// </remarks>
    [ESName("pixelated")]
    Pixelated = 0,

    /// <summary>
    /// JavaScript 字符串取值 “low”；属于 ResizeQuality 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#dom-resizequality-low">HTML Standard: 8.11.2 The ImageBitmap interface</see>
    /// </remarks>
    [ESName("low")]
    Low = 1,

    /// <summary>
    /// JavaScript 字符串取值 “medium”；属于 ResizeQuality 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#dom-resizequality-medium">HTML Standard: 8.11.2 The ImageBitmap interface</see>
    /// </remarks>
    [ESName("medium")]
    Medium = 2,

    /// <summary>
    /// JavaScript 字符串取值 “high”；属于 ResizeQuality 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/imagebitmap-and-animations.html#dom-resizequality-high">HTML Standard: 8.11.2 The ImageBitmap interface</see>
    /// </remarks>
    [ESName("high")]
    High = 3
}

/// <summary>
/// WebIDL enum ResponseType。定义于 Fetch Standard。
/// </summary>
/// <remarks>
/// <see href="https://fetch.spec.whatwg.org/#responsetype">Fetch Standard: 5.5 Response class</see>
/// </remarks>
[String]
[ESName("ResponseType")]
public enum ResponseType
{
    /// <summary>
    /// JavaScript 字符串取值 “basic”；属于 ResponseType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-responsetype-basic">Fetch Standard: 5.5 Response class</see>
    /// </remarks>
    [ESName("basic")]
    Basic = 0,

    /// <summary>
    /// JavaScript 字符串取值 “cors”；属于 ResponseType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-responsetype-cors">Fetch Standard: 5.5 Response class</see>
    /// </remarks>
    [ESName("cors")]
    Cors = 1,

    /// <summary>
    /// JavaScript 字符串取值 “default”；属于 ResponseType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-responsetype-default">Fetch Standard: 5.5 Response class</see>
    /// </remarks>
    [ESName("default")]
    Default = 2,

    /// <summary>
    /// JavaScript 字符串取值 “error”；属于 ResponseType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-responsetype-error">Fetch Standard: 5.5 Response class</see>
    /// </remarks>
    [ESName("error")]
    Error = 3,

    /// <summary>
    /// JavaScript 字符串取值 “opaque”；属于 ResponseType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-responsetype-opaque">Fetch Standard: 5.5 Response class</see>
    /// </remarks>
    [ESName("opaque")]
    Opaque = 4,

    /// <summary>
    /// JavaScript 字符串取值 “opaqueredirect”；属于 ResponseType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fetch.spec.whatwg.org/#dom-responsetype-opaqueredirect">Fetch Standard: 5.5 Response class</see>
    /// </remarks>
    [ESName("opaqueredirect")]
    Opaqueredirect = 5
}

/// <summary>
/// WebIDL enum RewriterFormat。定义于 Writing Assistance APIs。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#enumdef-rewriterformat">Writing Assistance APIs: 4 The rewriter API</see>
/// </remarks>
[String]
[ESName("RewriterFormat")]
public enum RewriterFormat
{
    /// <summary>
    /// JavaScript 字符串取值 “as-is”；属于 RewriterFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-rewriterformat-as-is">Writing Assistance APIs: 4.4.3 Options</see>
    /// </remarks>
    [ESName("as-is")]
    AsIs = 0,

    /// <summary>
    /// JavaScript 字符串取值 “plain-text”；属于 RewriterFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-rewriterformat-plain-text">Writing Assistance APIs: 4.4.3 Options</see>
    /// </remarks>
    [ESName("plain-text")]
    PlainText = 1,

    /// <summary>
    /// JavaScript 字符串取值 “markdown”；属于 RewriterFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-rewriterformat-markdown">Writing Assistance APIs: 4.4.3 Options</see>
    /// </remarks>
    [ESName("markdown")]
    Markdown = 2
}

/// <summary>
/// WebIDL enum RewriterLength。定义于 Writing Assistance APIs。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#enumdef-rewriterlength">Writing Assistance APIs: 4 The rewriter API</see>
/// </remarks>
[String]
[ESName("RewriterLength")]
public enum RewriterLength
{
    /// <summary>
    /// JavaScript 字符串取值 “as-is”；属于 RewriterLength 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-rewriterlength-as-is">Writing Assistance APIs: 4.4.3 Options</see>
    /// </remarks>
    [ESName("as-is")]
    AsIs = 0,

    /// <summary>
    /// JavaScript 字符串取值 “shorter”；属于 RewriterLength 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-rewriterlength-shorter">Writing Assistance APIs: 4.4.3 Options</see>
    /// </remarks>
    [ESName("shorter")]
    Shorter = 1,

    /// <summary>
    /// JavaScript 字符串取值 “longer”；属于 RewriterLength 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-rewriterlength-longer">Writing Assistance APIs: 4.4.3 Options</see>
    /// </remarks>
    [ESName("longer")]
    Longer = 2
}

/// <summary>
/// WebIDL enum RewriterTone。定义于 Writing Assistance APIs。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#enumdef-rewritertone">Writing Assistance APIs: 4 The rewriter API</see>
/// </remarks>
[String]
[ESName("RewriterTone")]
public enum RewriterTone
{
    /// <summary>
    /// JavaScript 字符串取值 “as-is”；属于 RewriterTone 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-rewritertone-as-is">Writing Assistance APIs: 4.4.3 Options</see>
    /// </remarks>
    [ESName("as-is")]
    AsIs = 0,

    /// <summary>
    /// JavaScript 字符串取值 “more-formal”；属于 RewriterTone 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-rewritertone-more-formal">Writing Assistance APIs: 4.4.3 Options</see>
    /// </remarks>
    [ESName("more-formal")]
    MoreFormal = 1,

    /// <summary>
    /// JavaScript 字符串取值 “more-casual”；属于 RewriterTone 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-rewritertone-more-casual">Writing Assistance APIs: 4.4.3 Options</see>
    /// </remarks>
    [ESName("more-casual")]
    MoreCasual = 2
}

/// <summary>
/// WebIDL enum RouterSourceEnum。定义于 Service Workers Nightly。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/ServiceWorker/#enumdef-routersourceenum">Service Workers Nightly: 4.5 InstallEvent</see>
/// </remarks>
[String]
[ESName("RouterSourceEnum")]
public enum RouterSourceEnum
{
    /// <summary>
    /// JavaScript 字符串取值 “cache”；属于 RouterSourceEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-routersourceenum-cache">Service Workers Nightly: 4.5 InstallEvent</see>
    /// </remarks>
    [ESName("cache")]
    Cache = 0,

    /// <summary>
    /// JavaScript 字符串取值 “fetch-event”；属于 RouterSourceEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-routersourceenum-fetch-event">Service Workers Nightly: 4.5 InstallEvent</see>
    /// </remarks>
    [ESName("fetch-event")]
    FetchEvent = 1,

    /// <summary>
    /// JavaScript 字符串取值 “network”；属于 RouterSourceEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-routersourceenum-network">Service Workers Nightly: 4.5 InstallEvent</see>
    /// </remarks>
    [ESName("network")]
    Network = 2,

    /// <summary>
    /// JavaScript 字符串取值 “race-network-and-fetch-handler”；属于 RouterSourceEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-routersourceenum-race-network-and-fetch-handler">Service Workers Nightly: 4.5 InstallEvent</see>
    /// </remarks>
    [ESName("race-network-and-fetch-handler")]
    RaceNetworkAndFetchHandler = 3
}

/// <summary>
/// WebIDL enum RunAt。定义于 Web Extensions。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webextensions/specification/#enumdef-runat">Web Extensions: 13.2.12 RunAt enum</see>
/// </remarks>
[String]
[ESName("RunAt")]
public enum RunAt
{
    /// <summary>
    /// JavaScript 字符串取值 “document_start”；属于 RunAt 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webextensions/specification/#dom-runat-document_start">Web Extensions: 13.2.12 RunAt enum</see>
    /// </remarks>
    [ESName("document_start")]
    DocumentStart = 0,

    /// <summary>
    /// JavaScript 字符串取值 “document_end”；属于 RunAt 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webextensions/specification/#dom-runat-document_end">Web Extensions: 13.2.12 RunAt enum</see>
    /// </remarks>
    [ESName("document_end")]
    DocumentEnd = 1,

    /// <summary>
    /// JavaScript 字符串取值 “document_idle”；属于 RunAt 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webextensions/specification/#dom-runat-document_idle">Web Extensions: 13.2.12 RunAt enum</see>
    /// </remarks>
    [ESName("document_idle")]
    DocumentIdle = 2
}

/// <summary>
/// WebIDL enum RunningStatus。定义于 Service Workers Nightly。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/ServiceWorker/#enumdef-runningstatus">Service Workers Nightly: 4.5 InstallEvent</see>
/// </remarks>
[String]
[ESName("RunningStatus")]
public enum RunningStatus
{
    /// <summary>
    /// JavaScript 字符串取值 “running”；属于 RunningStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-runningstatus-running">Service Workers Nightly: 4.5 InstallEvent</see>
    /// </remarks>
    [ESName("running")]
    Running = 0,

    /// <summary>
    /// JavaScript 字符串取值 “not-running”；属于 RunningStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-runningstatus-not-running">Service Workers Nightly: 4.5 InstallEvent</see>
    /// </remarks>
    [ESName("not-running")]
    NotRunning = 1
}

/// <summary>
/// WebIDL enum SFrameCipherSuite。定义于 WebRTC Encoded Transform。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-encoded-transform/#enumdef-sframeciphersuite">WebRTC Encoded Transform: 3 SFrame transforms</see>
/// </remarks>
[String]
[ESName("SFrameCipherSuite")]
public enum SFrameCipherSuite
{
    /// <summary>
    /// JavaScript 字符串取值 “AES_128_CTR_HMAC_SHA256_80”；属于 SFrameCipherSuite 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-encoded-transform/#dom-sframeciphersuite-aes_128_ctr_hmac_sha256_80">WebRTC Encoded Transform: 3 SFrame transforms</see>
    /// </remarks>
    [ESName("AES_128_CTR_HMAC_SHA256_80")]
    AES128CTRHMACSHA25680 = 0,

    /// <summary>
    /// JavaScript 字符串取值 “AES_128_CTR_HMAC_SHA256_64”；属于 SFrameCipherSuite 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-encoded-transform/#dom-sframeciphersuite-aes_128_ctr_hmac_sha256_64">WebRTC Encoded Transform: 3 SFrame transforms</see>
    /// </remarks>
    [ESName("AES_128_CTR_HMAC_SHA256_64")]
    AES128CTRHMACSHA25664 = 1,

    /// <summary>
    /// JavaScript 字符串取值 “AES_128_CTR_HMAC_SHA256_32”；属于 SFrameCipherSuite 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-encoded-transform/#dom-sframeciphersuite-aes_128_ctr_hmac_sha256_32">WebRTC Encoded Transform: 3 SFrame transforms</see>
    /// </remarks>
    [ESName("AES_128_CTR_HMAC_SHA256_32")]
    AES128CTRHMACSHA25632 = 2,

    /// <summary>
    /// JavaScript 字符串取值 “AES_128_GCM_SHA256_128”；属于 SFrameCipherSuite 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-encoded-transform/#dom-sframeciphersuite-aes_128_gcm_sha256_128">WebRTC Encoded Transform: 3 SFrame transforms</see>
    /// </remarks>
    [ESName("AES_128_GCM_SHA256_128")]
    AES128GCMSHA256128 = 3,

    /// <summary>
    /// JavaScript 字符串取值 “AES_256_GCM_SHA512_128”；属于 SFrameCipherSuite 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-encoded-transform/#dom-sframeciphersuite-aes_256_gcm_sha512_128">WebRTC Encoded Transform: 3 SFrame transforms</see>
    /// </remarks>
    [ESName("AES_256_GCM_SHA512_128")]
    AES256GCMSHA512128 = 4,

    /// <summary>
    /// JavaScript 字符串取值 “AES_256_CTR_HMAC_SHA512_80”；属于 SFrameCipherSuite 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-encoded-transform/#dom-sframeciphersuite-aes_256_ctr_hmac_sha512_80">WebRTC Encoded Transform: 3 SFrame transforms</see>
    /// </remarks>
    [ESName("AES_256_CTR_HMAC_SHA512_80")]
    AES256CTRHMACSHA51280 = 5,

    /// <summary>
    /// JavaScript 字符串取值 “AES_256_CTR_HMAC_SHA512_64”；属于 SFrameCipherSuite 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-encoded-transform/#dom-sframeciphersuite-aes_256_ctr_hmac_sha512_64">WebRTC Encoded Transform: 3 SFrame transforms</see>
    /// </remarks>
    [ESName("AES_256_CTR_HMAC_SHA512_64")]
    AES256CTRHMACSHA51264 = 6,

    /// <summary>
    /// JavaScript 字符串取值 “AES_256_CTR_HMAC_SHA512_32”；属于 SFrameCipherSuite 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-encoded-transform/#dom-sframeciphersuite-aes_256_ctr_hmac_sha512_32">WebRTC Encoded Transform: 3 SFrame transforms</see>
    /// </remarks>
    [ESName("AES_256_CTR_HMAC_SHA512_32")]
    AES256CTRHMACSHA51232 = 7
}

/// <summary>
/// WebIDL enum SFrameTransformErrorEventType。定义于 WebRTC Encoded Transform。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-encoded-transform/#enumdef-sframetransformerroreventtype">WebRTC Encoded Transform: 3 SFrame transforms</see>
/// </remarks>
[String]
[ESName("SFrameTransformErrorEventType")]
public enum SFrameTransformErrorEventType
{
    /// <summary>
    /// JavaScript 字符串取值 “authentication”；属于 SFrameTransformErrorEventType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-encoded-transform/#dom-sframetransformerroreventtype-authentication">WebRTC Encoded Transform: 3 SFrame transforms</see>
    /// </remarks>
    [ESName("authentication")]
    Authentication = 0,

    /// <summary>
    /// JavaScript 字符串取值 “keyID”；属于 SFrameTransformErrorEventType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-encoded-transform/#dom-sframetransformerroreventtype-keyid">WebRTC Encoded Transform: 3 SFrame transforms</see>
    /// </remarks>
    [ESName("keyID")]
    KeyID = 1,

    /// <summary>
    /// JavaScript 字符串取值 “syntax”；属于 SFrameTransformErrorEventType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-encoded-transform/#dom-sframetransformerroreventtype-syntax">WebRTC Encoded Transform: 3 SFrame transforms</see>
    /// </remarks>
    [ESName("syntax")]
    Syntax = 2
}

/// <summary>
/// WebIDL enum SFrameType。定义于 WebRTC Encoded Transform。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webrtc-encoded-transform/#enumdef-sframetype">WebRTC Encoded Transform: 3 SFrame transforms</see>
/// </remarks>
[String]
[ESName("SFrameType")]
public enum SFrameType
{
    /// <summary>
    /// JavaScript 字符串取值 “per-frame”；属于 SFrameType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-encoded-transform/#dom-sframetype-per-frame">WebRTC Encoded Transform: 3 SFrame transforms</see>
    /// </remarks>
    [ESName("per-frame")]
    PerFrame = 0,

    /// <summary>
    /// JavaScript 字符串取值 “per-packet”；属于 SFrameType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webrtc-encoded-transform/#dom-sframetype-per-packet">WebRTC Encoded Transform: 3 SFrame transforms</see>
    /// </remarks>
    [ESName("per-packet")]
    PerPacket = 1
}

/// <summary>
/// WebIDL enum SameSiteCookiesType。定义于 Extending Storage Access API (SAA) to non-cookie storage。
/// </summary>
/// <remarks>
/// <see href="https://privacycg.github.io/saa-non-cookie-storage/#enumdef-samesitecookiestype">Extending Storage Access API (SAA) to non-cookie storage: 2.3.9 Shared Workers</see>
/// </remarks>
[String]
[ESName("SameSiteCookiesType")]
public enum SameSiteCookiesType
{
    /// <summary>
    /// JavaScript 字符串取值 “all”；属于 SameSiteCookiesType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://privacycg.github.io/saa-non-cookie-storage/#dom-samesitecookiestype-all">Extending Storage Access API (SAA) to non-cookie storage: 2.3.9 Shared Workers</see>
    /// </remarks>
    [ESName("all")]
    All = 0,

    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 SameSiteCookiesType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://privacycg.github.io/saa-non-cookie-storage/#dom-samesitecookiestype-none">Extending Storage Access API (SAA) to non-cookie storage: 2.3.9 Shared Workers</see>
    /// </remarks>
    [ESName("none")]
    None = 1
}

/// <summary>
/// WebIDL enum SanitizerPresets。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/dynamic-markup-insertion.html#sanitizerpresets">HTML Standard: 8.5 DOM parsing and serialization APIs</see>
/// </remarks>
[String]
[ESName("SanitizerPresets")]
public enum SanitizerPresets
{
    /// <summary>
    /// JavaScript 字符串取值 “default”；属于 SanitizerPresets 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/dynamic-markup-insertion.html#dom-sanitizerpresets-default">HTML Standard: 8.6.3.1 Configuration invariants</see>
    /// </remarks>
    [ESName("default")]
    Default = 0
}

/// <summary>
/// WebIDL enum ScreenIdleState。定义于 Idle Detection API。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/idle-detection/#enumdef-screenidlestate">Idle Detection API: 2.1.2 The ScreenIdleState enum</see>
/// </remarks>
[String]
[ESName("ScreenIdleState")]
public enum ScreenIdleState
{
    /// <summary>
    /// JavaScript 字符串取值 “locked”；属于 ScreenIdleState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/idle-detection/#dom-screenidlestate-locked">Idle Detection API: 2.1.2 The ScreenIdleState enum</see>
    /// </remarks>
    [ESName("locked")]
    Locked = 0,

    /// <summary>
    /// JavaScript 字符串取值 “unlocked”；属于 ScreenIdleState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/idle-detection/#dom-screenidlestate-unlocked">Idle Detection API: 2.1.2 The ScreenIdleState enum</see>
    /// </remarks>
    [ESName("unlocked")]
    Unlocked = 1
}

/// <summary>
/// WebIDL enum ScriptInvokerType。定义于 Long Animation Frames API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/long-animation-frames/#enumdef-scriptinvokertype">Long Animation Frames API: 2.2 PerformanceScriptTiming interface</see>
/// </remarks>
[String]
[ESName("ScriptInvokerType")]
public enum ScriptInvokerType
{
    /// <summary>
    /// JavaScript 字符串取值 “classic-script”；属于 ScriptInvokerType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/long-animation-frames/#dom-scriptinvokertype-classic-script">Long Animation Frames API: 2.2 PerformanceScriptTiming interface</see>
    /// </remarks>
    [ESName("classic-script")]
    ClassicScript = 0,

    /// <summary>
    /// JavaScript 字符串取值 “module-script”；属于 ScriptInvokerType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/long-animation-frames/#dom-scriptinvokertype-module-script">Long Animation Frames API: 2.2 PerformanceScriptTiming interface</see>
    /// </remarks>
    [ESName("module-script")]
    ModuleScript = 1,

    /// <summary>
    /// JavaScript 字符串取值 “event-listener”；属于 ScriptInvokerType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/long-animation-frames/#dom-scriptinvokertype-event-listener">Long Animation Frames API: 2.2 PerformanceScriptTiming interface</see>
    /// </remarks>
    [ESName("event-listener")]
    EventListener = 2,

    /// <summary>
    /// JavaScript 字符串取值 “user-callback”；属于 ScriptInvokerType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/long-animation-frames/#dom-scriptinvokertype-user-callback">Long Animation Frames API: 2.2 PerformanceScriptTiming interface</see>
    /// </remarks>
    [ESName("user-callback")]
    UserCallback = 3,

    /// <summary>
    /// JavaScript 字符串取值 “resolve-promise”；属于 ScriptInvokerType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/long-animation-frames/#dom-scriptinvokertype-resolve-promise">Long Animation Frames API: 2.2 PerformanceScriptTiming interface</see>
    /// </remarks>
    [ESName("resolve-promise")]
    ResolvePromise = 4,

    /// <summary>
    /// JavaScript 字符串取值 “reject-promise”；属于 ScriptInvokerType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/long-animation-frames/#dom-scriptinvokertype-reject-promise">Long Animation Frames API: 2.2 PerformanceScriptTiming interface</see>
    /// </remarks>
    [ESName("reject-promise")]
    RejectPromise = 5
}

/// <summary>
/// WebIDL enum ScriptWindowAttribution。定义于 Long Animation Frames API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/long-animation-frames/#enumdef-scriptwindowattribution">Long Animation Frames API: 2.2 PerformanceScriptTiming interface</see>
/// </remarks>
[String]
[ESName("ScriptWindowAttribution")]
public enum ScriptWindowAttribution
{
    /// <summary>
    /// JavaScript 字符串取值 “self”；属于 ScriptWindowAttribution 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/long-animation-frames/#dom-scriptwindowattribution-self">Long Animation Frames API: 2.2 PerformanceScriptTiming interface</see>
    /// </remarks>
    [ESName("self")]
    Self = 0,

    /// <summary>
    /// JavaScript 字符串取值 “descendant”；属于 ScriptWindowAttribution 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/long-animation-frames/#dom-scriptwindowattribution-descendant">Long Animation Frames API: 2.2 PerformanceScriptTiming interface</see>
    /// </remarks>
    [ESName("descendant")]
    Descendant = 1,

    /// <summary>
    /// JavaScript 字符串取值 “ancestor”；属于 ScriptWindowAttribution 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/long-animation-frames/#dom-scriptwindowattribution-ancestor">Long Animation Frames API: 2.2 PerformanceScriptTiming interface</see>
    /// </remarks>
    [ESName("ancestor")]
    Ancestor = 2,

    /// <summary>
    /// JavaScript 字符串取值 “same-page”；属于 ScriptWindowAttribution 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/long-animation-frames/#dom-scriptwindowattribution-same-page">Long Animation Frames API: 2.2 PerformanceScriptTiming interface</see>
    /// </remarks>
    [ESName("same-page")]
    SamePage = 3,

    /// <summary>
    /// JavaScript 字符串取值 “other”；属于 ScriptWindowAttribution 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/long-animation-frames/#dom-scriptwindowattribution-other">Long Animation Frames API: 2.2 PerformanceScriptTiming interface</see>
    /// </remarks>
    [ESName("other")]
    Other = 4
}

/// <summary>
/// WebIDL enum ScriptingPolicyViolationType。定义于 Scripting Policy。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/csp-next/scripting-policy.html#enumdef-scriptingpolicyviolationtype">Scripting Policy: 2.7 Reporting Violations</see>
/// </remarks>
[String]
[ESName("ScriptingPolicyViolationType")]
public enum ScriptingPolicyViolationType
{
    /// <summary>
    /// JavaScript 字符串取值 “externalScript”；属于 ScriptingPolicyViolationType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/csp-next/scripting-policy.html#dom-scriptingpolicyviolationtype-externalscript">Scripting Policy: 2.7 Reporting Violations</see>
    /// </remarks>
    [ESName("externalScript")]
    ExternalScript = 0,

    /// <summary>
    /// JavaScript 字符串取值 “inlineScript”；属于 ScriptingPolicyViolationType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/csp-next/scripting-policy.html#dom-scriptingpolicyviolationtype-inlinescript">Scripting Policy: 2.7 Reporting Violations</see>
    /// </remarks>
    [ESName("inlineScript")]
    InlineScript = 1,

    /// <summary>
    /// JavaScript 字符串取值 “inlineEventHandler”；属于 ScriptingPolicyViolationType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/csp-next/scripting-policy.html#dom-scriptingpolicyviolationtype-inlineeventhandler">Scripting Policy: 2.7 Reporting Violations</see>
    /// </remarks>
    [ESName("inlineEventHandler")]
    InlineEventHandler = 2,

    /// <summary>
    /// JavaScript 字符串取值 “eval”；属于 ScriptingPolicyViolationType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/csp-next/scripting-policy.html#dom-scriptingpolicyviolationtype-eval">Scripting Policy: 2.7 Reporting Violations</see>
    /// </remarks>
    [ESName("eval")]
    Eval = 3
}

/// <summary>
/// WebIDL enum ScrollAxis。定义于 Scroll-driven Animations Module Level 1。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/scroll-animations-1/#enumdef-scrollaxis">Scroll-driven Animations Module Level 1: 2.2.2 The ScrollTimeline Interface</see>
/// </remarks>
[String]
[ESName("ScrollAxis")]
public enum ScrollAxis
{
    /// <summary>
    /// JavaScript 字符串取值 “block”；属于 ScrollAxis 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/scroll-animations-1/#dom-scrollaxis-block">Scroll-driven Animations Module Level 1: 2.2.2 The ScrollTimeline Interface</see>
    /// </remarks>
    [ESName("block")]
    Block = 0,

    /// <summary>
    /// JavaScript 字符串取值 “inline”；属于 ScrollAxis 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/scroll-animations-1/#dom-scrollaxis-inline">Scroll-driven Animations Module Level 1: 2.2.2 The ScrollTimeline Interface</see>
    /// </remarks>
    [ESName("inline")]
    Inline = 1,

    /// <summary>
    /// JavaScript 字符串取值 “x”；属于 ScrollAxis 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/scroll-animations-1/#dom-scrollaxis-x">Scroll-driven Animations Module Level 1: 2.2.2 The ScrollTimeline Interface</see>
    /// </remarks>
    [ESName("x")]
    X = 2,

    /// <summary>
    /// JavaScript 字符串取值 “y”；属于 ScrollAxis 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/scroll-animations-1/#dom-scrollaxis-y">Scroll-driven Animations Module Level 1: 2.2.2 The ScrollTimeline Interface</see>
    /// </remarks>
    [ESName("y")]
    Y = 3
}

/// <summary>
/// WebIDL enum ScrollBehavior。定义于 CSSOM View Module Level 1。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/cssom-view-1/#enumdef-scrollbehavior">CSSOM View Module Level 1: 4 Extensions to the Window Interface</see>
/// </remarks>
[String]
[ESName("ScrollBehavior")]
public enum ScrollBehavior
{
    /// <summary>
    /// JavaScript 字符串取值 “auto”；属于 ScrollBehavior 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/cssom-view-1/#dom-scrollbehavior-auto">CSSOM View Module Level 1: 4 Extensions to the Window Interface</see>
    /// </remarks>
    [ESName("auto")]
    Auto = 0,

    /// <summary>
    /// JavaScript 字符串取值 “instant”；属于 ScrollBehavior 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/cssom-view-1/#dom-scrollbehavior-instant">CSSOM View Module Level 1: 4 Extensions to the Window Interface</see>
    /// </remarks>
    [ESName("instant")]
    Instant = 1,

    /// <summary>
    /// JavaScript 字符串取值 “smooth”；属于 ScrollBehavior 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/cssom-view-1/#dom-scrollbehavior-smooth">CSSOM View Module Level 1: 4 Extensions to the Window Interface</see>
    /// </remarks>
    [ESName("smooth")]
    Smooth = 2
}

/// <summary>
/// WebIDL enum ScrollIntoViewContainer。定义于 CSSOM View Module Level 1。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/cssom-view-1/#enumdef-scrollintoviewcontainer">CSSOM View Module Level 1: 6 Extensions to the Element Interface</see>
/// </remarks>
[String]
[ESName("ScrollIntoViewContainer")]
public enum ScrollIntoViewContainer
{
    /// <summary>
    /// JavaScript 字符串取值 “all”；属于 ScrollIntoViewContainer 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/cssom-view-1/#dom-scrollintoviewcontainer-all">CSSOM View Module Level 1: 6 Extensions to the Element Interface</see>
    /// </remarks>
    [ESName("all")]
    All = 0,

    /// <summary>
    /// JavaScript 字符串取值 “nearest”；属于 ScrollIntoViewContainer 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/cssom-view-1/#dom-scrollintoviewcontainer-nearest">CSSOM View Module Level 1: 6 Extensions to the Element Interface</see>
    /// </remarks>
    [ESName("nearest")]
    Nearest = 1
}

/// <summary>
/// WebIDL enum ScrollLogicalPosition。定义于 CSSOM View Module Level 1。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/cssom-view-1/#enumdef-scrolllogicalposition">CSSOM View Module Level 1: 6 Extensions to the Element Interface</see>
/// </remarks>
[String]
[ESName("ScrollLogicalPosition")]
public enum ScrollLogicalPosition
{
    /// <summary>
    /// JavaScript 字符串取值 “start”；属于 ScrollLogicalPosition 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/cssom-view-1/#dom-scrolllogicalposition-start">CSSOM View Module Level 1: 6 Extensions to the Element Interface</see>
    /// </remarks>
    [ESName("start")]
    Start = 0,

    /// <summary>
    /// JavaScript 字符串取值 “center”；属于 ScrollLogicalPosition 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/cssom-view-1/#dom-scrolllogicalposition-center">CSSOM View Module Level 1: 6 Extensions to the Element Interface</see>
    /// </remarks>
    [ESName("center")]
    Center = 1,

    /// <summary>
    /// JavaScript 字符串取值 “end”；属于 ScrollLogicalPosition 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/cssom-view-1/#dom-scrolllogicalposition-end">CSSOM View Module Level 1: 6 Extensions to the Element Interface</see>
    /// </remarks>
    [ESName("end")]
    End = 2,

    /// <summary>
    /// JavaScript 字符串取值 “nearest”；属于 ScrollLogicalPosition 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/cssom-view-1/#dom-scrolllogicalposition-nearest">CSSOM View Module Level 1: 6 Extensions to the Element Interface</see>
    /// </remarks>
    [ESName("nearest")]
    Nearest = 3
}

/// <summary>
/// WebIDL enum ScrollRestoration。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/nav-history-apis.html#scrollrestoration">HTML Standard: 7.2.5 The History interface</see>
/// </remarks>
[String]
[ESName("ScrollRestoration")]
public enum ScrollRestoration
{
    /// <summary>
    /// JavaScript 字符串取值 “auto”；属于 ScrollRestoration 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/browsing-the-web.html#dom-scrollrestoration-auto">HTML Standard: 7.4.1.1 Session history entries</see>
    /// </remarks>
    [ESName("auto")]
    Auto = 0,

    /// <summary>
    /// JavaScript 字符串取值 “manual”；属于 ScrollRestoration 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/browsing-the-web.html#dom-scrollrestoration-manual">HTML Standard: 7.4.1.1 Session history entries</see>
    /// </remarks>
    [ESName("manual")]
    Manual = 1
}

/// <summary>
/// WebIDL enum ScrollSetting。定义于 WebVTT: The Web Video Text Tracks Format。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webvtt/#enumdef-scrollsetting">WebVTT: The Web Video Text Tracks Format: 9.2 The VTTRegion interface</see>
/// </remarks>
[String]
[ESName("ScrollSetting")]
public enum ScrollSetting
{
    /// <summary>
    /// JavaScript 字符串取值 “”；属于 ScrollSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/">WebVTT: The Web Video Text Tracks Format: ScrollSetting.</see>
    /// </remarks>
    [ESName("")]
    Empty = 0,

    /// <summary>
    /// JavaScript 字符串取值 “up”；属于 ScrollSetting 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webvtt/#dom-scrollsetting-up">WebVTT: The Web Video Text Tracks Format: 9.2 The VTTRegion interface</see>
    /// </remarks>
    [ESName("up")]
    Up = 1
}

/// <summary>
/// WebIDL enum SecurePaymentConfirmationAvailability。定义于 Secure Payment Confirmation。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/secure-payment-confirmation/#enumdef-securepaymentconfirmationavailability">Secure Payment Confirmation: 4.6 Checking if Secure Payment Confirmation is available</see>
/// </remarks>
[String]
[ESName("SecurePaymentConfirmationAvailability")]
public enum SecurePaymentConfirmationAvailability
{
    /// <summary>
    /// JavaScript 字符串取值 “available”；属于 SecurePaymentConfirmationAvailability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/secure-payment-confirmation/#dom-securepaymentconfirmationavailability-available">Secure Payment Confirmation: 4.6 Checking if Secure Payment Confirmation is available</see>
    /// </remarks>
    [ESName("available")]
    Available = 0,

    /// <summary>
    /// JavaScript 字符串取值 “unavailable-unknown-reason”；属于 SecurePaymentConfirmationAvailability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/secure-payment-confirmation/#dom-securepaymentconfirmationavailability-unavailable-unknown-reason">Secure Payment Confirmation: 4.6 Checking if Secure Payment Confirmation is available</see>
    /// </remarks>
    [ESName("unavailable-unknown-reason")]
    UnavailableUnknownReason = 1,

    /// <summary>
    /// JavaScript 字符串取值 “unavailable-feature-not-enabled”；属于 SecurePaymentConfirmationAvailability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/secure-payment-confirmation/#dom-securepaymentconfirmationavailability-unavailable-feature-not-enabled">Secure Payment Confirmation: 4.6 Checking if Secure Payment Confirmation is available</see>
    /// </remarks>
    [ESName("unavailable-feature-not-enabled")]
    UnavailableFeatureNotEnabled = 2,

    /// <summary>
    /// JavaScript 字符串取值 “unavailable-no-permission-policy”；属于 SecurePaymentConfirmationAvailability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/secure-payment-confirmation/#dom-securepaymentconfirmationavailability-unavailable-no-permission-policy">Secure Payment Confirmation: 4.6 Checking if Secure Payment Confirmation is available</see>
    /// </remarks>
    [ESName("unavailable-no-permission-policy")]
    UnavailableNoPermissionPolicy = 3,

    /// <summary>
    /// JavaScript 字符串取值 “unavailable-no-user-verifying-platform-authenticator”；属于 SecurePaymentConfirmationAvailability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/secure-payment-confirmation/#dom-securepaymentconfirmationavailability-unavailable-no-user-verifying-platform-authenticator">Secure Payment Confirmation: 4.6 Checking if Secure Payment Confirmation is available</see>
    /// </remarks>
    [ESName("unavailable-no-user-verifying-platform-authenticator")]
    UnavailableNoUserVerifyingPlatformAuthenticator = 4
}

/// <summary>
/// WebIDL enum SecurePaymentConfirmationCapability。定义于 Secure Payment Confirmation。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/secure-payment-confirmation/#enumdef-securepaymentconfirmationcapability">Secure Payment Confirmation: 4.7.1 SecurePaymentConfirmationCapability Enumeration</see>
/// </remarks>
[String]
[ESName("SecurePaymentConfirmationCapability")]
public enum SecurePaymentConfirmationCapability
{
    /// <summary>
    /// JavaScript 字符串取值 “browserBoundKeyHardware”；属于 SecurePaymentConfirmationCapability 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/secure-payment-confirmation/#dom-securepaymentconfirmationcapability-browserboundkeyhardware">Secure Payment Confirmation: 4.7.1 SecurePaymentConfirmationCapability Enumeration</see>
    /// </remarks>
    [ESName("browserBoundKeyHardware")]
    BrowserBoundKeyHardware = 0
}

/// <summary>
/// WebIDL enum SecurityPolicyViolationEventDisposition。定义于 Content Security Policy Level 3。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webappsec-csp/#enumdef-securitypolicyviolationeventdisposition">Content Security Policy Level 3: 5.1 Violation DOM Events</see>
/// </remarks>
[String]
[ESName("SecurityPolicyViolationEventDisposition")]
public enum SecurityPolicyViolationEventDisposition
{
    /// <summary>
    /// JavaScript 字符串取值 “enforce”；属于 SecurityPolicyViolationEventDisposition 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webappsec-csp/#dom-securitypolicyviolationeventdisposition-enforce">Content Security Policy Level 3: 5.1 Violation DOM Events</see>
    /// </remarks>
    [ESName("enforce")]
    Enforce = 0,

    /// <summary>
    /// JavaScript 字符串取值 “report”；属于 SecurityPolicyViolationEventDisposition 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webappsec-csp/#dom-securitypolicyviolationeventdisposition-report">Content Security Policy Level 3: 5.1 Violation DOM Events</see>
    /// </remarks>
    [ESName("report")]
    Report = 1
}

/// <summary>
/// WebIDL enum SegmentType。定义于 Media Capture and Streams Extensions。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-extensions/#dom-segmenttype">Media Capture and Streams Extensions: 17.2 Segment</see>
/// </remarks>
[String]
[ESName("SegmentType")]
public enum SegmentType
{
    /// <summary>
    /// JavaScript 字符串取值 “human-face”；属于 SegmentType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-extensions/#dom-segmenttype-human-face">Media Capture and Streams Extensions: Dictionary Segment Members</see>
    /// </remarks>
    [ESName("human-face")]
    HumanFace = 0,

    /// <summary>
    /// JavaScript 字符串取值 “left-eye”；属于 SegmentType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-extensions/#dom-segmenttype-left-eye">Media Capture and Streams Extensions: Dictionary Segment Members</see>
    /// </remarks>
    [ESName("left-eye")]
    LeftEye = 1,

    /// <summary>
    /// JavaScript 字符串取值 “right-eye”；属于 SegmentType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-extensions/#dom-segmenttype-right-eye">Media Capture and Streams Extensions: Dictionary Segment Members</see>
    /// </remarks>
    [ESName("right-eye")]
    RightEye = 2,

    /// <summary>
    /// JavaScript 字符串取值 “eye”；属于 SegmentType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-extensions/#dom-segmenttype-eye">Media Capture and Streams Extensions: Dictionary Segment Members</see>
    /// </remarks>
    [ESName("eye")]
    Eye = 3,

    /// <summary>
    /// JavaScript 字符串取值 “mouth”；属于 SegmentType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-extensions/#dom-segmenttype-mouth">Media Capture and Streams Extensions: Dictionary Segment Members</see>
    /// </remarks>
    [ESName("mouth")]
    Mouth = 4
}

/// <summary>
/// WebIDL enum SelectionMode。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/form-control-infrastructure.html#selectionmode">HTML Standard: 4.10.20 APIs for the text control selections</see>
/// </remarks>
[String]
[ESName("SelectionMode")]
public enum SelectionMode
{
    /// <summary>
    /// JavaScript 字符串取值 “select”；属于 SelectionMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/form-control-infrastructure.html#dom-selectionmode-select">HTML Standard: 4.10.20 APIs for the text control selections</see>
    /// </remarks>
    [ESName("select")]
    Select = 0,

    /// <summary>
    /// JavaScript 字符串取值 “start”；属于 SelectionMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/form-control-infrastructure.html#dom-selectionmode-start">HTML Standard: 4.10.20 APIs for the text control selections</see>
    /// </remarks>
    [ESName("start")]
    Start = 1,

    /// <summary>
    /// JavaScript 字符串取值 “end”；属于 SelectionMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/form-control-infrastructure.html#dom-selectionmode-end">HTML Standard: 4.10.20 APIs for the text control selections</see>
    /// </remarks>
    [ESName("end")]
    End = 2,

    /// <summary>
    /// JavaScript 字符串取值 “preserve”；属于 SelectionMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/form-control-infrastructure.html#dom-selectionmode-preserve">HTML Standard: 4.10.20 APIs for the text control selections</see>
    /// </remarks>
    [ESName("preserve")]
    Preserve = 3
}

/// <summary>
/// WebIDL enum SelfCapturePreferenceEnum。定义于 Screen Capture。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-screen-share/#dom-selfcapturepreferenceenum">Screen Capture: 5.4.4 SelfCapturePreferenceEnum</see>
/// </remarks>
[String]
[ESName("SelfCapturePreferenceEnum")]
public enum SelfCapturePreferenceEnum
{
    /// <summary>
    /// JavaScript 字符串取值 “include”；属于 SelfCapturePreferenceEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-SelfCapturePreferenceEnum.include">Screen Capture: 5.4.4 SelfCapturePreferenceEnum</see>
    /// </remarks>
    [ESName("include")]
    Include = 0,

    /// <summary>
    /// JavaScript 字符串取值 “exclude”；属于 SelfCapturePreferenceEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-SelfCapturePreferenceEnum.exclude">Screen Capture: 5.4.4 SelfCapturePreferenceEnum</see>
    /// </remarks>
    [ESName("exclude")]
    Exclude = 1
}

/// <summary>
/// Secure context: This feature is available only in secure contexts (HTTPS), in some or all supporting browsers. Note: This feature is available in Web Workers. The state read-only property of the ServiceWorker interface returns a string representing the current state of the service worker. It can be one of the following values: parsed, installing, installed, activating, activated, or redundant.
/// </summary>
/// <remarks>
/// <see href="https://developer.mozilla.org/en-US/docs/Web/API/ServiceWorker/state">MDN Web Docs: ServiceWorkerState</see>
/// </remarks>
[String]
[ESName("ServiceWorkerState")]
public enum ServiceWorkerState
{
    /// <summary>
    /// JavaScript 字符串取值 “parsed”；属于 ServiceWorkerState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-serviceworkerstate-parsed">Service Workers Nightly: 3.1 ServiceWorker</see>
    /// </remarks>
    [ESName("parsed")]
    Parsed = 0,

    /// <summary>
    /// JavaScript 字符串取值 “installing”；属于 ServiceWorkerState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-serviceworkerstate-installing">Service Workers Nightly: 3.1 ServiceWorker</see>
    /// </remarks>
    [ESName("installing")]
    Installing = 1,

    /// <summary>
    /// JavaScript 字符串取值 “installed”；属于 ServiceWorkerState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-serviceworkerstate-installed">Service Workers Nightly: 3.1 ServiceWorker</see>
    /// </remarks>
    [ESName("installed")]
    Installed = 2,

    /// <summary>
    /// JavaScript 字符串取值 “activating”；属于 ServiceWorkerState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-serviceworkerstate-activating">Service Workers Nightly: 3.1 ServiceWorker</see>
    /// </remarks>
    [ESName("activating")]
    Activating = 3,

    /// <summary>
    /// JavaScript 字符串取值 “activated”；属于 ServiceWorkerState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-serviceworkerstate-activated">Service Workers Nightly: 3.1 ServiceWorker</see>
    /// </remarks>
    [ESName("activated")]
    Activated = 4,

    /// <summary>
    /// JavaScript 字符串取值 “redundant”；属于 ServiceWorkerState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-serviceworkerstate-redundant">Service Workers Nightly: 3.1 ServiceWorker</see>
    /// </remarks>
    [ESName("redundant")]
    Redundant = 5
}

/// <summary>
/// WebIDL enum ServiceWorkerUpdateViaCache。定义于 Service Workers Nightly。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/ServiceWorker/#enumdef-serviceworkerupdateviacache">Service Workers Nightly: 3.2 ServiceWorkerRegistration</see>
/// </remarks>
[String]
[ESName("ServiceWorkerUpdateViaCache")]
public enum ServiceWorkerUpdateViaCache
{
    /// <summary>
    /// JavaScript 字符串取值 “imports”；属于 ServiceWorkerUpdateViaCache 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-serviceworkerupdateviacache-imports">Service Workers Nightly: 3.2 ServiceWorkerRegistration</see>
    /// </remarks>
    [ESName("imports")]
    Imports = 0,

    /// <summary>
    /// JavaScript 字符串取值 “all”；属于 ServiceWorkerUpdateViaCache 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-serviceworkerupdateviacache-all">Service Workers Nightly: 3.2 ServiceWorkerRegistration</see>
    /// </remarks>
    [ESName("all")]
    All = 1,

    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 ServiceWorkerUpdateViaCache 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/ServiceWorker/#dom-serviceworkerupdateviacache-none">Service Workers Nightly: 3.2 ServiceWorkerRegistration</see>
    /// </remarks>
    [ESName("none")]
    None = 2
}

/// <summary>
/// WebIDL enum ShadowRootMode。定义于 DOM Standard。
/// </summary>
/// <remarks>
/// <see href="https://dom.spec.whatwg.org/#enumdef-shadowrootmode">DOM Standard: 4.8 Interface ShadowRoot</see>
/// </remarks>
[String]
[ESName("ShadowRootMode")]
public enum ShadowRootMode
{
    /// <summary>
    /// JavaScript 字符串取值 “open”；属于 ShadowRootMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://dom.spec.whatwg.org/#dom-shadowrootmode-open">DOM Standard: 4.8 Interface ShadowRoot</see>
    /// </remarks>
    [ESName("open")]
    Open = 0,

    /// <summary>
    /// JavaScript 字符串取值 “closed”；属于 ShadowRootMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://dom.spec.whatwg.org/#dom-shadowrootmode-closed">DOM Standard: 4.8 Interface ShadowRoot</see>
    /// </remarks>
    [ESName("closed")]
    Closed = 1
}

/// <summary>
/// WebIDL enum SlotAssignmentMode。定义于 DOM Standard。
/// </summary>
/// <remarks>
/// <see href="https://dom.spec.whatwg.org/#enumdef-slotassignmentmode">DOM Standard: 4.8 Interface ShadowRoot</see>
/// </remarks>
[String]
[ESName("SlotAssignmentMode")]
public enum SlotAssignmentMode
{
    /// <summary>
    /// JavaScript 字符串取值 “manual”；属于 SlotAssignmentMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://dom.spec.whatwg.org/#dom-slotassignmentmode-manual">DOM Standard: 4.8 Interface ShadowRoot</see>
    /// </remarks>
    [ESName("manual")]
    Manual = 0,

    /// <summary>
    /// JavaScript 字符串取值 “named”；属于 SlotAssignmentMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://dom.spec.whatwg.org/#dom-slotassignmentmode-named">DOM Standard: 4.8 Interface ShadowRoot</see>
    /// </remarks>
    [ESName("named")]
    Named = 1
}

/// <summary>
/// WebIDL enum SpatialNavigationDirection。定义于 CSS Spatial Navigation Module Level 1。
/// </summary>
/// <remarks>
/// <see href="https://drafts.csswg.org/css-spatial-nav-1/#enumdef-spatialnavigationdirection">CSS Spatial Navigation Module Level 1: 5.1 Triggering Navigation Programmatically</see>
/// </remarks>
[String]
[ESName("SpatialNavigationDirection")]
public enum SpatialNavigationDirection
{
    /// <summary>
    /// JavaScript 字符串取值 “up”；属于 SpatialNavigationDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/css-spatial-nav-1/#dom-spatialnavigationdirection-up">CSS Spatial Navigation Module Level 1: 5.1 Triggering Navigation Programmatically</see>
    /// </remarks>
    [ESName("up")]
    Up = 0,

    /// <summary>
    /// JavaScript 字符串取值 “down”；属于 SpatialNavigationDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/css-spatial-nav-1/#dom-spatialnavigationdirection-down">CSS Spatial Navigation Module Level 1: 5.1 Triggering Navigation Programmatically</see>
    /// </remarks>
    [ESName("down")]
    Down = 1,

    /// <summary>
    /// JavaScript 字符串取值 “left”；属于 SpatialNavigationDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/css-spatial-nav-1/#dom-spatialnavigationdirection-left">CSS Spatial Navigation Module Level 1: 5.1 Triggering Navigation Programmatically</see>
    /// </remarks>
    [ESName("left")]
    Left = 2,

    /// <summary>
    /// JavaScript 字符串取值 “right”；属于 SpatialNavigationDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://drafts.csswg.org/css-spatial-nav-1/#dom-spatialnavigationdirection-right">CSS Spatial Navigation Module Level 1: 5.1 Triggering Navigation Programmatically</see>
    /// </remarks>
    [ESName("right")]
    Right = 3
}

/// <summary>
/// WebIDL enum SpeechRecognitionAvailabilityStatus。定义于 Web Speech API。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-speech-api/#enumdef-speechrecognitionavailabilitystatus">Web Speech API: 4.1 The SpeechRecognition Interface</see>
/// </remarks>
[String]
[ESName("SpeechRecognitionAvailabilityStatus")]
public enum SpeechRecognitionAvailabilityStatus
{
    /// <summary>
    /// JavaScript 字符串取值 “unavailable”；属于 SpeechRecognitionAvailabilityStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechrecognitionavailabilitystatus-unavailable">Web Speech API: 4.1.3 SpeechRecognitionAvailabilityStatus Enum Values</see>
    /// </remarks>
    [ESName("unavailable")]
    Unavailable = 0,

    /// <summary>
    /// JavaScript 字符串取值 “downloadable”；属于 SpeechRecognitionAvailabilityStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechrecognitionavailabilitystatus-downloadable">Web Speech API: 4.1.3 SpeechRecognitionAvailabilityStatus Enum Values</see>
    /// </remarks>
    [ESName("downloadable")]
    Downloadable = 1,

    /// <summary>
    /// JavaScript 字符串取值 “downloading”；属于 SpeechRecognitionAvailabilityStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechrecognitionavailabilitystatus-downloading">Web Speech API: 4.1.3 SpeechRecognitionAvailabilityStatus Enum Values</see>
    /// </remarks>
    [ESName("downloading")]
    Downloading = 2,

    /// <summary>
    /// JavaScript 字符串取值 “available”；属于 SpeechRecognitionAvailabilityStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechrecognitionavailabilitystatus-available">Web Speech API: 4.1.3 SpeechRecognitionAvailabilityStatus Enum Values</see>
    /// </remarks>
    [ESName("available")]
    Available = 3
}

/// <summary>
/// WebIDL enum SpeechRecognitionErrorCode。定义于 Web Speech API。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-speech-api/#enumdef-speechrecognitionerrorcode">Web Speech API: 4.1 The SpeechRecognition Interface</see>
/// </remarks>
[String]
[ESName("SpeechRecognitionErrorCode")]
public enum SpeechRecognitionErrorCode
{
    /// <summary>
    /// JavaScript 字符串取值 “no-speech”；属于 SpeechRecognitionErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechrecognitionerrorcode-no-speech">Web Speech API: 4.1.6 SpeechRecognitionErrorEvent</see>
    /// </remarks>
    [ESName("no-speech")]
    NoSpeech = 0,

    /// <summary>
    /// JavaScript 字符串取值 “aborted”；属于 SpeechRecognitionErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechrecognitionerrorcode-aborted">Web Speech API: 4.1.6 SpeechRecognitionErrorEvent</see>
    /// </remarks>
    [ESName("aborted")]
    Aborted = 1,

    /// <summary>
    /// JavaScript 字符串取值 “audio-capture”；属于 SpeechRecognitionErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechrecognitionerrorcode-audio-capture">Web Speech API: 4.1.6 SpeechRecognitionErrorEvent</see>
    /// </remarks>
    [ESName("audio-capture")]
    AudioCapture = 2,

    /// <summary>
    /// JavaScript 字符串取值 “network”；属于 SpeechRecognitionErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechrecognitionerrorcode-network">Web Speech API: 4.1.6 SpeechRecognitionErrorEvent</see>
    /// </remarks>
    [ESName("network")]
    Network = 3,

    /// <summary>
    /// JavaScript 字符串取值 “not-allowed”；属于 SpeechRecognitionErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechrecognitionerrorcode-not-allowed">Web Speech API: 4.1.6 SpeechRecognitionErrorEvent</see>
    /// </remarks>
    [ESName("not-allowed")]
    NotAllowed = 4,

    /// <summary>
    /// JavaScript 字符串取值 “service-not-allowed”；属于 SpeechRecognitionErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechrecognitionerrorcode-service-not-allowed">Web Speech API: 4.1.6 SpeechRecognitionErrorEvent</see>
    /// </remarks>
    [ESName("service-not-allowed")]
    ServiceNotAllowed = 5,

    /// <summary>
    /// JavaScript 字符串取值 “language-not-supported”；属于 SpeechRecognitionErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechrecognitionerrorcode-language-not-supported">Web Speech API: 4.1.6 SpeechRecognitionErrorEvent</see>
    /// </remarks>
    [ESName("language-not-supported")]
    LanguageNotSupported = 6,

    /// <summary>
    /// JavaScript 字符串取值 “phrases-not-supported”；属于 SpeechRecognitionErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechrecognitionerrorcode-phrases-not-supported">Web Speech API: 4.1.6 SpeechRecognitionErrorEvent</see>
    /// </remarks>
    [ESName("phrases-not-supported")]
    PhrasesNotSupported = 7
}

/// <summary>
/// WebIDL enum SpeechRecognitionQuality。定义于 Web Speech API。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-speech-api/#enumdef-speechrecognitionquality">Web Speech API: 4.1 The SpeechRecognition Interface</see>
/// </remarks>
[String]
[ESName("SpeechRecognitionQuality")]
public enum SpeechRecognitionQuality
{
    /// <summary>
    /// JavaScript 字符串取值 “command”；属于 SpeechRecognitionQuality 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechrecognitionquality-command">Web Speech API: 4.1.4 SpeechRecognitionQuality Enum Values</see>
    /// </remarks>
    [ESName("command")]
    Command = 0,

    /// <summary>
    /// JavaScript 字符串取值 “dictation”；属于 SpeechRecognitionQuality 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechrecognitionquality-dictation">Web Speech API: 4.1.4 SpeechRecognitionQuality Enum Values</see>
    /// </remarks>
    [ESName("dictation")]
    Dictation = 1,

    /// <summary>
    /// JavaScript 字符串取值 “conversation”；属于 SpeechRecognitionQuality 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechrecognitionquality-conversation">Web Speech API: 4.1.4 SpeechRecognitionQuality Enum Values</see>
    /// </remarks>
    [ESName("conversation")]
    Conversation = 2
}

/// <summary>
/// WebIDL enum SpeechSynthesisErrorCode。定义于 Web Speech API。
/// </summary>
/// <remarks>
/// <see href="https://webaudio.github.io/web-speech-api/#enumdef-speechsynthesiserrorcode">Web Speech API: 4.2 The SpeechSynthesis Interface</see>
/// </remarks>
[String]
[ESName("SpeechSynthesisErrorCode")]
public enum SpeechSynthesisErrorCode
{
    /// <summary>
    /// JavaScript 字符串取值 “canceled”；属于 SpeechSynthesisErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechsynthesiserrorcode-canceled">Web Speech API: 4.2.7 SpeechSynthesisErrorEvent Attributes</see>
    /// </remarks>
    [ESName("canceled")]
    Canceled = 0,

    /// <summary>
    /// JavaScript 字符串取值 “interrupted”；属于 SpeechSynthesisErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechsynthesiserrorcode-interrupted">Web Speech API: 4.2.7 SpeechSynthesisErrorEvent Attributes</see>
    /// </remarks>
    [ESName("interrupted")]
    Interrupted = 1,

    /// <summary>
    /// JavaScript 字符串取值 “audio-busy”；属于 SpeechSynthesisErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechsynthesiserrorcode-audio-busy">Web Speech API: 4.2.7 SpeechSynthesisErrorEvent Attributes</see>
    /// </remarks>
    [ESName("audio-busy")]
    AudioBusy = 2,

    /// <summary>
    /// JavaScript 字符串取值 “audio-hardware”；属于 SpeechSynthesisErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechsynthesiserrorcode-audio-hardware">Web Speech API: 4.2.7 SpeechSynthesisErrorEvent Attributes</see>
    /// </remarks>
    [ESName("audio-hardware")]
    AudioHardware = 3,

    /// <summary>
    /// JavaScript 字符串取值 “network”；属于 SpeechSynthesisErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechsynthesiserrorcode-network">Web Speech API: 4.2.7 SpeechSynthesisErrorEvent Attributes</see>
    /// </remarks>
    [ESName("network")]
    Network = 4,

    /// <summary>
    /// JavaScript 字符串取值 “synthesis-unavailable”；属于 SpeechSynthesisErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechsynthesiserrorcode-synthesis-unavailable">Web Speech API: 4.2.7 SpeechSynthesisErrorEvent Attributes</see>
    /// </remarks>
    [ESName("synthesis-unavailable")]
    SynthesisUnavailable = 5,

    /// <summary>
    /// JavaScript 字符串取值 “synthesis-failed”；属于 SpeechSynthesisErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechsynthesiserrorcode-synthesis-failed">Web Speech API: 4.2.7 SpeechSynthesisErrorEvent Attributes</see>
    /// </remarks>
    [ESName("synthesis-failed")]
    SynthesisFailed = 6,

    /// <summary>
    /// JavaScript 字符串取值 “language-unavailable”；属于 SpeechSynthesisErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechsynthesiserrorcode-language-unavailable">Web Speech API: 4.2.7 SpeechSynthesisErrorEvent Attributes</see>
    /// </remarks>
    [ESName("language-unavailable")]
    LanguageUnavailable = 7,

    /// <summary>
    /// JavaScript 字符串取值 “voice-unavailable”；属于 SpeechSynthesisErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechsynthesiserrorcode-voice-unavailable">Web Speech API: 4.2.7 SpeechSynthesisErrorEvent Attributes</see>
    /// </remarks>
    [ESName("voice-unavailable")]
    VoiceUnavailable = 8,

    /// <summary>
    /// JavaScript 字符串取值 “text-too-long”；属于 SpeechSynthesisErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechsynthesiserrorcode-text-too-long">Web Speech API: 4.2.7 SpeechSynthesisErrorEvent Attributes</see>
    /// </remarks>
    [ESName("text-too-long")]
    TextTooLong = 9,

    /// <summary>
    /// JavaScript 字符串取值 “invalid-argument”；属于 SpeechSynthesisErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechsynthesiserrorcode-invalid-argument">Web Speech API: 4.2.7 SpeechSynthesisErrorEvent Attributes</see>
    /// </remarks>
    [ESName("invalid-argument")]
    InvalidArgument = 10,

    /// <summary>
    /// JavaScript 字符串取值 “not-allowed”；属于 SpeechSynthesisErrorCode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webaudio.github.io/web-speech-api/#dom-speechsynthesiserrorcode-not-allowed">Web Speech API: 4.2.7 SpeechSynthesisErrorEvent Attributes</see>
    /// </remarks>
    [ESName("not-allowed")]
    NotAllowed = 11
}

/// <summary>
/// WebIDL enum SummarizerFormat。定义于 Writing Assistance APIs。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#enumdef-summarizerformat">Writing Assistance APIs: 2 The summarizer API</see>
/// </remarks>
[String]
[ESName("SummarizerFormat")]
public enum SummarizerFormat
{
    /// <summary>
    /// JavaScript 字符串取值 “plain-text”；属于 SummarizerFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-summarizerformat-plain-text">Writing Assistance APIs: 2.4.3 Options</see>
    /// </remarks>
    [ESName("plain-text")]
    PlainText = 0,

    /// <summary>
    /// JavaScript 字符串取值 “markdown”；属于 SummarizerFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-summarizerformat-markdown">Writing Assistance APIs: 2.4.3 Options</see>
    /// </remarks>
    [ESName("markdown")]
    Markdown = 1
}

/// <summary>
/// WebIDL enum SummarizerLength。定义于 Writing Assistance APIs。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#enumdef-summarizerlength">Writing Assistance APIs: 2 The summarizer API</see>
/// </remarks>
[String]
[ESName("SummarizerLength")]
public enum SummarizerLength
{
    /// <summary>
    /// JavaScript 字符串取值 “short”；属于 SummarizerLength 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-summarizerlength-short">Writing Assistance APIs: 2.4.3 Options</see>
    /// </remarks>
    [ESName("short")]
    Short = 0,

    /// <summary>
    /// JavaScript 字符串取值 “medium”；属于 SummarizerLength 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-summarizerlength-medium">Writing Assistance APIs: 2.4.3 Options</see>
    /// </remarks>
    [ESName("medium")]
    Medium = 1,

    /// <summary>
    /// JavaScript 字符串取值 “long”；属于 SummarizerLength 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-summarizerlength-long">Writing Assistance APIs: 2.4.3 Options</see>
    /// </remarks>
    [ESName("long")]
    Long = 2
}

/// <summary>
/// WebIDL enum SummarizerType。定义于 Writing Assistance APIs。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#enumdef-summarizertype">Writing Assistance APIs: 2 The summarizer API</see>
/// </remarks>
[String]
[ESName("SummarizerType")]
public enum SummarizerType
{
    /// <summary>
    /// JavaScript 字符串取值 “tldr”；属于 SummarizerType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-summarizertype-tldr">Writing Assistance APIs: 2.4.3 Options</see>
    /// </remarks>
    [ESName("tldr")]
    Tldr = 0,

    /// <summary>
    /// JavaScript 字符串取值 “teaser”；属于 SummarizerType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-summarizertype-teaser">Writing Assistance APIs: 2.4.3 Options</see>
    /// </remarks>
    [ESName("teaser")]
    Teaser = 1,

    /// <summary>
    /// JavaScript 字符串取值 “key-points”；属于 SummarizerType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-summarizertype-key-points">Writing Assistance APIs: 2.4.3 Options</see>
    /// </remarks>
    [ESName("key-points")]
    KeyPoints = 2,

    /// <summary>
    /// JavaScript 字符串取值 “headline”；属于 SummarizerType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-summarizertype-headline">Writing Assistance APIs: 2.4.3 Options</see>
    /// </remarks>
    [ESName("headline")]
    Headline = 3
}

/// <summary>
/// WebIDL enum SurfaceSwitchingPreferenceEnum。定义于 Screen Capture。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-screen-share/#dom-surfaceswitchingpreferenceenum">Screen Capture: 5.4.7 SurfaceSwitchingPreferenceEnum</see>
/// </remarks>
[String]
[ESName("SurfaceSwitchingPreferenceEnum")]
public enum SurfaceSwitchingPreferenceEnum
{
    /// <summary>
    /// JavaScript 字符串取值 “include”；属于 SurfaceSwitchingPreferenceEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-SurfaceSwitchingPreferenceEnum.include">Screen Capture: 5.4.7 SurfaceSwitchingPreferenceEnum</see>
    /// </remarks>
    [ESName("include")]
    Include = 0,

    /// <summary>
    /// JavaScript 字符串取值 “exclude”；属于 SurfaceSwitchingPreferenceEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-SurfaceSwitchingPreferenceEnum.exclude">Screen Capture: 5.4.7 SurfaceSwitchingPreferenceEnum</see>
    /// </remarks>
    [ESName("exclude")]
    Exclude = 1
}

/// <summary>
/// WebIDL enum SystemAudioPreferenceEnum。定义于 Screen Capture。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-screen-share/#dom-systemaudiopreferenceenum">Screen Capture: 5.4.5 SystemAudioPreferenceEnum</see>
/// </remarks>
[String]
[ESName("SystemAudioPreferenceEnum")]
public enum SystemAudioPreferenceEnum
{
    /// <summary>
    /// JavaScript 字符串取值 “include”；属于 SystemAudioPreferenceEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-SystemAudioPreferenceEnum.include">Screen Capture: 5.4.5 SystemAudioPreferenceEnum</see>
    /// </remarks>
    [ESName("include")]
    Include = 0,

    /// <summary>
    /// JavaScript 字符串取值 “exclude”；属于 SystemAudioPreferenceEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-SystemAudioPreferenceEnum.exclude">Screen Capture: 5.4.5 SystemAudioPreferenceEnum</see>
    /// </remarks>
    [ESName("exclude")]
    Exclude = 1
}

/// <summary>
/// WebIDL enum TaskPriority。定义于 Prioritized Task Scheduling。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/scheduling-apis/#enumdef-taskpriority">Prioritized Task Scheduling: 2.1 Task and Continuation Priorities</see>
/// </remarks>
[String]
[ESName("TaskPriority")]
public enum TaskPriority
{
    /// <summary>
    /// JavaScript 字符串取值 “user-blocking”；属于 TaskPriority 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/scheduling-apis/#dom-taskpriority-user-blocking">Prioritized Task Scheduling: 2.1 Task and Continuation Priorities</see>
    /// </remarks>
    [ESName("user-blocking")]
    UserBlocking = 0,

    /// <summary>
    /// JavaScript 字符串取值 “user-visible”；属于 TaskPriority 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/scheduling-apis/#dom-taskpriority-user-visible">Prioritized Task Scheduling: 2.1 Task and Continuation Priorities</see>
    /// </remarks>
    [ESName("user-visible")]
    UserVisible = 1,

    /// <summary>
    /// JavaScript 字符串取值 “background”；属于 TaskPriority 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/scheduling-apis/#dom-taskpriority-background">Prioritized Task Scheduling: 2.1 Task and Continuation Priorities</see>
    /// </remarks>
    [ESName("background")]
    Background = 2
}

/// <summary>
/// WebIDL enum TextTrackKind。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/media.html#texttrackkind">HTML Standard: 4.8.11.11.5 Text track API</see>
/// </remarks>
[String]
[ESName("TextTrackKind")]
public enum TextTrackKind
{
    /// <summary>
    /// JavaScript 字符串取值 “subtitles”；属于 TextTrackKind 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: TextTrackKind.subtitles</see>
    /// </remarks>
    [ESName("subtitles")]
    Subtitles = 0,

    /// <summary>
    /// JavaScript 字符串取值 “captions”；属于 TextTrackKind 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: TextTrackKind.captions</see>
    /// </remarks>
    [ESName("captions")]
    Captions = 1,

    /// <summary>
    /// JavaScript 字符串取值 “descriptions”；属于 TextTrackKind 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: TextTrackKind.descriptions</see>
    /// </remarks>
    [ESName("descriptions")]
    Descriptions = 2,

    /// <summary>
    /// JavaScript 字符串取值 “chapters”；属于 TextTrackKind 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: TextTrackKind.chapters</see>
    /// </remarks>
    [ESName("chapters")]
    Chapters = 3,

    /// <summary>
    /// JavaScript 字符串取值 “metadata”；属于 TextTrackKind 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: TextTrackKind.metadata</see>
    /// </remarks>
    [ESName("metadata")]
    Metadata = 4
}

/// <summary>
/// WebIDL enum TextTrackMode。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/media.html#texttrackmode">HTML Standard: 4.8.11.11.5 Text track API</see>
/// </remarks>
[String]
[ESName("TextTrackMode")]
public enum TextTrackMode
{
    /// <summary>
    /// JavaScript 字符串取值 “disabled”；属于 TextTrackMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/media.html#dom-texttrack-disabled">HTML Standard: 4.8.11.11.5 Text track API</see>
    /// </remarks>
    [ESName("disabled")]
    Disabled = 0,

    /// <summary>
    /// JavaScript 字符串取值 “hidden”；属于 TextTrackMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/media.html#dom-texttrack-hidden">HTML Standard: 4.8.11.11.5 Text track API</see>
    /// </remarks>
    [ESName("hidden")]
    Hidden = 1,

    /// <summary>
    /// JavaScript 字符串取值 “showing”；属于 TextTrackMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/media.html#dom-texttrack-showing">HTML Standard: 4.8.11.11.5 Text track API</see>
    /// </remarks>
    [ESName("showing")]
    Showing = 2
}

/// <summary>
/// WebIDL enum TokenBindingStatus。定义于 Web Authentication: An API for accessing Public Key Credentials - Level 3。
/// </summary>
/// <remarks>
/// <see href="https://www.w3.org/TR/webauthn-3/#enumdef-tokenbindingstatus">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.1 Client Data Used in WebAuthn Signatures (dictionary CollectedClientData)</see>
/// </remarks>
[String]
[ESName("TokenBindingStatus")]
public enum TokenBindingStatus
{
    /// <summary>
    /// JavaScript 字符串取值 “present”；属于 TokenBindingStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-tokenbindingstatus-present">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.1 Client Data Used in WebAuthn Signatures (dictionary CollectedClientData)</see>
    /// </remarks>
    [ESName("present")]
    Present = 0,

    /// <summary>
    /// JavaScript 字符串取值 “supported”；属于 TokenBindingStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-tokenbindingstatus-supported">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.1 Client Data Used in WebAuthn Signatures (dictionary CollectedClientData)</see>
    /// </remarks>
    [ESName("supported")]
    Supported = 1
}

/// <summary>
/// WebIDL enum TokenVersion。定义于 Private State Token API。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/trust-token-api/#enumdef-tokenversion">Private State Token API: Private State Token API</see>
/// </remarks>
[String]
[ESName("TokenVersion")]
public enum TokenVersion
{
    /// <summary>
    /// JavaScript 字符串取值 “1”；属于 TokenVersion 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/trust-token-api/#dom-tokenversion-1">Private State Token API: Private State Token API</see>
    /// </remarks>
    [ESName("1")]
    _1 = 0
}

/// <summary>
/// WebIDL enum TouchType。定义于 Touch Events - Level 2。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/touch-events/#dom-touchtype">Touch Events - Level 2: 3 Touch Interface</see>
/// </remarks>
[String]
[ESName("TouchType")]
public enum TouchType
{
    /// <summary>
    /// JavaScript 字符串取值 “direct”；属于 TouchType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/touch-events/#dom-touchtype-direct">Touch Events - Level 2: 3 Touch Interface</see>
    /// </remarks>
    [ESName("direct")]
    Direct = 0,

    /// <summary>
    /// JavaScript 字符串取值 “stylus”；属于 TouchType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/touch-events/#dom-touchtype-stylus">Touch Events - Level 2: 3 Touch Interface</see>
    /// </remarks>
    [ESName("stylus")]
    Stylus = 1
}

/// <summary>
/// WebIDL enum TransferFunction。定义于 Media Capabilities。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/media-capabilities/#enumdef-transferfunction">Media Capabilities: 2.1.7 TransferFunction</see>
/// </remarks>
[String]
[ESName("TransferFunction")]
public enum TransferFunction
{
    /// <summary>
    /// JavaScript 字符串取值 “srgb”；属于 TransferFunction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-capabilities/#dom-transferfunction-srgb">Media Capabilities: 2.1.7 TransferFunction</see>
    /// </remarks>
    [ESName("srgb")]
    Srgb = 0,

    /// <summary>
    /// JavaScript 字符串取值 “pq”；属于 TransferFunction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-capabilities/#dom-transferfunction-pq">Media Capabilities: 2.1.7 TransferFunction</see>
    /// </remarks>
    [ESName("pq")]
    Pq = 1,

    /// <summary>
    /// JavaScript 字符串取值 “hlg”；属于 TransferFunction 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/media-capabilities/#dom-transferfunction-hlg">Media Capabilities: 2.1.7 TransferFunction</see>
    /// </remarks>
    [ESName("hlg")]
    Hlg = 2
}

/// <summary>
/// WebIDL enum USBDirection。定义于 WebUSB API。
/// </summary>
/// <remarks>
/// <see href="https://usb.spec.whatwg.org/#enumdef-usbdirection">WebUSB API: 6.6 The USBEndpoint Interface</see>
/// </remarks>
[String]
[ESName("USBDirection")]
public enum USBDirection
{
    /// <summary>
    /// JavaScript 字符串取值 “in”；属于 USBDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://usb.spec.whatwg.org/#dom-usbdirection-in">WebUSB API: 6.6 The USBEndpoint Interface</see>
    /// </remarks>
    [ESName("in")]
    In = 0,

    /// <summary>
    /// JavaScript 字符串取值 “out”；属于 USBDirection 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://usb.spec.whatwg.org/#dom-usbdirection-out">WebUSB API: 6.6 The USBEndpoint Interface</see>
    /// </remarks>
    [ESName("out")]
    Out = 1
}

/// <summary>
/// WebIDL enum USBEndpointType。定义于 WebUSB API。
/// </summary>
/// <remarks>
/// <see href="https://usb.spec.whatwg.org/#enumdef-usbendpointtype">WebUSB API: 6.6 The USBEndpoint Interface</see>
/// </remarks>
[String]
[ESName("USBEndpointType")]
public enum USBEndpointType
{
    /// <summary>
    /// JavaScript 字符串取值 “bulk”；属于 USBEndpointType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://usb.spec.whatwg.org/#dom-usbendpointtype-bulk">WebUSB API: 6.6 The USBEndpoint Interface</see>
    /// </remarks>
    [ESName("bulk")]
    Bulk = 0,

    /// <summary>
    /// JavaScript 字符串取值 “interrupt”；属于 USBEndpointType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://usb.spec.whatwg.org/#dom-usbendpointtype-interrupt">WebUSB API: 6.6 The USBEndpoint Interface</see>
    /// </remarks>
    [ESName("interrupt")]
    Interrupt = 1,

    /// <summary>
    /// JavaScript 字符串取值 “isochronous”；属于 USBEndpointType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://usb.spec.whatwg.org/#dom-usbendpointtype-isochronous">WebUSB API: 6.6 The USBEndpoint Interface</see>
    /// </remarks>
    [ESName("isochronous")]
    Isochronous = 2
}

/// <summary>
/// WebIDL enum USBRecipient。定义于 WebUSB API。
/// </summary>
/// <remarks>
/// <see href="https://usb.spec.whatwg.org/#enumdef-usbrecipient">WebUSB API: 6.2 The USBControlTransferParameters Dictionary</see>
/// </remarks>
[String]
[ESName("USBRecipient")]
public enum USBRecipient
{
    /// <summary>
    /// JavaScript 字符串取值 “device”；属于 USBRecipient 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://usb.spec.whatwg.org/#dom-usbrecipient-device">WebUSB API: 6.2 The USBControlTransferParameters Dictionary</see>
    /// </remarks>
    [ESName("device")]
    Device = 0,

    /// <summary>
    /// JavaScript 字符串取值 “interface”；属于 USBRecipient 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://usb.spec.whatwg.org/#dom-usbrecipient-interface">WebUSB API: 6.2 The USBControlTransferParameters Dictionary</see>
    /// </remarks>
    [ESName("interface")]
    Interface = 1,

    /// <summary>
    /// JavaScript 字符串取值 “endpoint”；属于 USBRecipient 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://usb.spec.whatwg.org/#dom-usbrecipient-endpoint">WebUSB API: 6.2 The USBControlTransferParameters Dictionary</see>
    /// </remarks>
    [ESName("endpoint")]
    Endpoint = 2,

    /// <summary>
    /// JavaScript 字符串取值 “other”；属于 USBRecipient 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://usb.spec.whatwg.org/#dom-usbrecipient-other">WebUSB API: 6.2 The USBControlTransferParameters Dictionary</see>
    /// </remarks>
    [ESName("other")]
    Other = 3
}

/// <summary>
/// WebIDL enum USBRequestType。定义于 WebUSB API。
/// </summary>
/// <remarks>
/// <see href="https://usb.spec.whatwg.org/#enumdef-usbrequesttype">WebUSB API: 6.2 The USBControlTransferParameters Dictionary</see>
/// </remarks>
[String]
[ESName("USBRequestType")]
public enum USBRequestType
{
    /// <summary>
    /// JavaScript 字符串取值 “standard”；属于 USBRequestType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://usb.spec.whatwg.org/#dom-usbrequesttype-standard">WebUSB API: 6.2 The USBControlTransferParameters Dictionary</see>
    /// </remarks>
    [ESName("standard")]
    Standard = 0,

    /// <summary>
    /// JavaScript 字符串取值 “class”；属于 USBRequestType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://usb.spec.whatwg.org/#dom-usbrequesttype-class">WebUSB API: 6.2 The USBControlTransferParameters Dictionary</see>
    /// </remarks>
    [ESName("class")]
    Class = 1,

    /// <summary>
    /// JavaScript 字符串取值 “vendor”；属于 USBRequestType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://usb.spec.whatwg.org/#dom-usbrequesttype-vendor">WebUSB API: 6.2 The USBControlTransferParameters Dictionary</see>
    /// </remarks>
    [ESName("vendor")]
    Vendor = 2
}

/// <summary>
/// WebIDL enum USBTransferStatus。定义于 WebUSB API。
/// </summary>
/// <remarks>
/// <see href="https://usb.spec.whatwg.org/#enumdef-usbtransferstatus">WebUSB API: 6.1 The USBDevice Interface</see>
/// </remarks>
[String]
[ESName("USBTransferStatus")]
public enum USBTransferStatus
{
    /// <summary>
    /// JavaScript 字符串取值 “ok”；属于 USBTransferStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://usb.spec.whatwg.org/#dom-usbtransferstatus-ok">WebUSB API: 6.1 The USBDevice Interface</see>
    /// </remarks>
    [ESName("ok")]
    Ok = 0,

    /// <summary>
    /// JavaScript 字符串取值 “stall”；属于 USBTransferStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://usb.spec.whatwg.org/#dom-usbtransferstatus-stall">WebUSB API: 6.1 The USBDevice Interface</see>
    /// </remarks>
    [ESName("stall")]
    Stall = 1,

    /// <summary>
    /// JavaScript 字符串取值 “babble”；属于 USBTransferStatus 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://usb.spec.whatwg.org/#dom-usbtransferstatus-babble">WebUSB API: 6.1 The USBDevice Interface</see>
    /// </remarks>
    [ESName("babble")]
    Babble = 2
}

/// <summary>
/// WebIDL enum UnderlineStyle。定义于 EditContext API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/edit-context/#dom-underlinestyle">EditContext API: 4.2 TextFormatUpdateEvent</see>
/// </remarks>
[String]
[ESName("UnderlineStyle")]
public enum UnderlineStyle
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 UnderlineStyle 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/edit-context/#dom-underlinestyle-none">EditContext API: 4.2 TextFormatUpdateEvent</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “solid”；属于 UnderlineStyle 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/edit-context/#dom-underlinestyle-solid">EditContext API: 4.2 TextFormatUpdateEvent</see>
    /// </remarks>
    [ESName("solid")]
    Solid = 1,

    /// <summary>
    /// JavaScript 字符串取值 “dotted”；属于 UnderlineStyle 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/edit-context/#dom-underlinestyle-dotted">EditContext API: 4.2 TextFormatUpdateEvent</see>
    /// </remarks>
    [ESName("dotted")]
    Dotted = 2,

    /// <summary>
    /// JavaScript 字符串取值 “dashed”；属于 UnderlineStyle 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/edit-context/#dom-underlinestyle-dashed">EditContext API: 4.2 TextFormatUpdateEvent</see>
    /// </remarks>
    [ESName("dashed")]
    Dashed = 3,

    /// <summary>
    /// JavaScript 字符串取值 “wavy”；属于 UnderlineStyle 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/edit-context/#dom-underlinestyle-wavy">EditContext API: 4.2 TextFormatUpdateEvent</see>
    /// </remarks>
    [ESName("wavy")]
    Wavy = 4
}

/// <summary>
/// WebIDL enum UnderlineThickness。定义于 EditContext API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/edit-context/#dom-underlinethickness">EditContext API: 4.2 TextFormatUpdateEvent</see>
/// </remarks>
[String]
[ESName("UnderlineThickness")]
public enum UnderlineThickness
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 UnderlineThickness 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/edit-context/#dom-underlinethickness-none">EditContext API: 4.2 TextFormatUpdateEvent</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “thin”；属于 UnderlineThickness 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/edit-context/#dom-underlinethickness-thin">EditContext API: 4.2 TextFormatUpdateEvent</see>
    /// </remarks>
    [ESName("thin")]
    Thin = 1,

    /// <summary>
    /// JavaScript 字符串取值 “thick”；属于 UnderlineThickness 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/edit-context/#dom-underlinethickness-thick">EditContext API: 4.2 TextFormatUpdateEvent</see>
    /// </remarks>
    [ESName("thick")]
    Thick = 2
}

/// <summary>
/// WebIDL enum UserIdleState。定义于 Idle Detection API。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/idle-detection/#enumdef-useridlestate">Idle Detection API: 2.1.1 The UserIdleState enum</see>
/// </remarks>
[String]
[ESName("UserIdleState")]
public enum UserIdleState
{
    /// <summary>
    /// JavaScript 字符串取值 “active”；属于 UserIdleState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/idle-detection/#dom-useridlestate-active">Idle Detection API: 2.1.1 The UserIdleState enum</see>
    /// </remarks>
    [ESName("active")]
    Active = 0,

    /// <summary>
    /// JavaScript 字符串取值 “idle”；属于 UserIdleState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/idle-detection/#dom-useridlestate-idle">Idle Detection API: 2.1.1 The UserIdleState enum</see>
    /// </remarks>
    [ESName("idle")]
    Idle = 1
}

/// <summary>
/// WebIDL enum UserVerificationRequirement。定义于 Web Authentication: An API for accessing Public Key Credentials - Level 3。
/// </summary>
/// <remarks>
/// <see href="https://www.w3.org/TR/webauthn-3/#enumdef-userverificationrequirement">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.6 User Verification Requirement Enumeration (enum UserVerificationRequirement)</see>
/// </remarks>
[String]
[ESName("UserVerificationRequirement")]
public enum UserVerificationRequirement
{
    /// <summary>
    /// JavaScript 字符串取值 “required”；属于 UserVerificationRequirement 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-userverificationrequirement-required">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.6 User Verification Requirement Enumeration (enum UserVerificationRequirement)</see>
    /// </remarks>
    [ESName("required")]
    Required = 0,

    /// <summary>
    /// JavaScript 字符串取值 “preferred”；属于 UserVerificationRequirement 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-userverificationrequirement-preferred">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.6 User Verification Requirement Enumeration (enum UserVerificationRequirement)</see>
    /// </remarks>
    [ESName("preferred")]
    Preferred = 1,

    /// <summary>
    /// JavaScript 字符串取值 “discouraged”；属于 UserVerificationRequirement 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://www.w3.org/TR/webauthn-3/#dom-userverificationrequirement-discouraged">Web Authentication: An API for accessing Public Key Credentials - Level 3: 5.8.6 User Verification Requirement Enumeration (enum UserVerificationRequirement)</see>
    /// </remarks>
    [ESName("discouraged")]
    Discouraged = 2
}

/// <summary>
/// WebIDL enum VideoColorPrimaries。定义于 WebCodecs。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/#enumdef-videocolorprimaries">WebCodecs: 9.11 Video Color Primaries</see>
/// </remarks>
[String]
[ESName("VideoColorPrimaries")]
public enum VideoColorPrimaries
{
    /// <summary>
    /// JavaScript 字符串取值 “bt709”；属于 VideoColorPrimaries 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videocolorprimaries-bt709">WebCodecs: 9.11 Video Color Primaries</see>
    /// </remarks>
    [ESName("bt709")]
    Bt709 = 0,

    /// <summary>
    /// JavaScript 字符串取值 “bt470bg”；属于 VideoColorPrimaries 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videocolorprimaries-bt470bg">WebCodecs: 9.11 Video Color Primaries</see>
    /// </remarks>
    [ESName("bt470bg")]
    Bt470bg = 1,

    /// <summary>
    /// JavaScript 字符串取值 “smpte170m”；属于 VideoColorPrimaries 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videocolorprimaries-smpte170m">WebCodecs: 9.11 Video Color Primaries</see>
    /// </remarks>
    [ESName("smpte170m")]
    Smpte170m = 2,

    /// <summary>
    /// JavaScript 字符串取值 “bt2020”；属于 VideoColorPrimaries 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videocolorprimaries-bt2020">WebCodecs: 9.11 Video Color Primaries</see>
    /// </remarks>
    [ESName("bt2020")]
    Bt2020 = 3,

    /// <summary>
    /// JavaScript 字符串取值 “smpte432”；属于 VideoColorPrimaries 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videocolorprimaries-smpte432">WebCodecs: 9.11 Video Color Primaries</see>
    /// </remarks>
    [ESName("smpte432")]
    Smpte432 = 4
}

/// <summary>
/// WebIDL enum VideoEncoderBitrateMode。定义于 WebCodecs。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/#enumdef-videoencoderbitratemode">WebCodecs: 7.14 VideoEncoderBitrateMode</see>
/// </remarks>
[String]
[ESName("VideoEncoderBitrateMode")]
public enum VideoEncoderBitrateMode
{
    /// <summary>
    /// JavaScript 字符串取值 “constant”；属于 VideoEncoderBitrateMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videoencoderbitratemode-constant">WebCodecs: 7.14 VideoEncoderBitrateMode</see>
    /// </remarks>
    [ESName("constant")]
    Constant = 0,

    /// <summary>
    /// JavaScript 字符串取值 “variable”；属于 VideoEncoderBitrateMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videoencoderbitratemode-variable">WebCodecs: 7.14 VideoEncoderBitrateMode</see>
    /// </remarks>
    [ESName("variable")]
    Variable = 1,

    /// <summary>
    /// JavaScript 字符串取值 “quantizer”；属于 VideoEncoderBitrateMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videoencoderbitratemode-quantizer">WebCodecs: 7.14 VideoEncoderBitrateMode</see>
    /// </remarks>
    [ESName("quantizer")]
    Quantizer = 2
}

/// <summary>
/// WebIDL enum VideoFacingModeEnum。定义于 Media Capture and Streams。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-main/#dom-videofacingmodeenum">Media Capture and Streams: 4.3.9 Constrainable Properties</see>
/// </remarks>
[String]
[ESName("VideoFacingModeEnum")]
public enum VideoFacingModeEnum
{
    /// <summary>
    /// JavaScript 字符串取值 “user”；属于 VideoFacingModeEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-main/#dom-videofacingmodeenum-user">Media Capture and Streams: 4.3.9 Constrainable Properties</see>
    /// </remarks>
    [ESName("user")]
    User = 0,

    /// <summary>
    /// JavaScript 字符串取值 “environment”；属于 VideoFacingModeEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-main/#dom-videofacingmodeenum-environment">Media Capture and Streams: 4.3.9 Constrainable Properties</see>
    /// </remarks>
    [ESName("environment")]
    Environment = 1,

    /// <summary>
    /// JavaScript 字符串取值 “left”；属于 VideoFacingModeEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-main/#dom-videofacingmodeenum-left">Media Capture and Streams: 4.3.9 Constrainable Properties</see>
    /// </remarks>
    [ESName("left")]
    Left = 2,

    /// <summary>
    /// JavaScript 字符串取值 “right”；属于 VideoFacingModeEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-main/#dom-videofacingmodeenum-right">Media Capture and Streams: 4.3.9 Constrainable Properties</see>
    /// </remarks>
    [ESName("right")]
    Right = 3
}

/// <summary>
/// WebIDL enum VideoMatrixCoefficients。定义于 WebCodecs。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/#enumdef-videomatrixcoefficients">WebCodecs: 9.13 Video Matrix Coefficients</see>
/// </remarks>
[String]
[ESName("VideoMatrixCoefficients")]
public enum VideoMatrixCoefficients
{
    /// <summary>
    /// JavaScript 字符串取值 “rgb”；属于 VideoMatrixCoefficients 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videomatrixcoefficients-rgb">WebCodecs: 9.13 Video Matrix Coefficients</see>
    /// </remarks>
    [ESName("rgb")]
    Rgb = 0,

    /// <summary>
    /// JavaScript 字符串取值 “bt709”；属于 VideoMatrixCoefficients 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videomatrixcoefficients-bt709">WebCodecs: 9.13 Video Matrix Coefficients</see>
    /// </remarks>
    [ESName("bt709")]
    Bt709 = 1,

    /// <summary>
    /// JavaScript 字符串取值 “bt470bg”；属于 VideoMatrixCoefficients 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videomatrixcoefficients-bt470bg">WebCodecs: 9.13 Video Matrix Coefficients</see>
    /// </remarks>
    [ESName("bt470bg")]
    Bt470bg = 2,

    /// <summary>
    /// JavaScript 字符串取值 “smpte170m”；属于 VideoMatrixCoefficients 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videomatrixcoefficients-smpte170m">WebCodecs: 9.13 Video Matrix Coefficients</see>
    /// </remarks>
    [ESName("smpte170m")]
    Smpte170m = 3,

    /// <summary>
    /// JavaScript 字符串取值 “bt2020-ncl”；属于 VideoMatrixCoefficients 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videomatrixcoefficients-bt2020-ncl">WebCodecs: 9.13 Video Matrix Coefficients</see>
    /// </remarks>
    [ESName("bt2020-ncl")]
    Bt2020Ncl = 4
}

/// <summary>
/// WebIDL enum VideoPixelFormat。定义于 WebCodecs。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/#enumdef-videopixelformat">WebCodecs: 9.9 Pixel Format</see>
/// </remarks>
[String]
[ESName("VideoPixelFormat")]
public enum VideoPixelFormat
{
    /// <summary>
    /// JavaScript 字符串取值 “I420”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i420">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I420")]
    I420 = 0,

    /// <summary>
    /// JavaScript 字符串取值 “I420P10”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i420p10">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I420P10")]
    I420P10 = 1,

    /// <summary>
    /// JavaScript 字符串取值 “I420P12”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i420p12">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I420P12")]
    I420P12 = 2,

    /// <summary>
    /// JavaScript 字符串取值 “I420A”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i420a">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I420A")]
    I420A = 3,

    /// <summary>
    /// JavaScript 字符串取值 “I420AP10”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i420ap10">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I420AP10")]
    I420AP10 = 4,

    /// <summary>
    /// JavaScript 字符串取值 “I420AP12”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i420ap12">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I420AP12")]
    I420AP12 = 5,

    /// <summary>
    /// JavaScript 字符串取值 “I422”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i422">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I422")]
    I422 = 6,

    /// <summary>
    /// JavaScript 字符串取值 “I422P10”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i422p10">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I422P10")]
    I422P10 = 7,

    /// <summary>
    /// JavaScript 字符串取值 “I422P12”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i422p12">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I422P12")]
    I422P12 = 8,

    /// <summary>
    /// JavaScript 字符串取值 “I422A”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i422a">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I422A")]
    I422A = 9,

    /// <summary>
    /// JavaScript 字符串取值 “I422AP10”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i422ap10">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I422AP10")]
    I422AP10 = 10,

    /// <summary>
    /// JavaScript 字符串取值 “I422AP12”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i422ap12">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I422AP12")]
    I422AP12 = 11,

    /// <summary>
    /// JavaScript 字符串取值 “I444”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i444">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I444")]
    I444 = 12,

    /// <summary>
    /// JavaScript 字符串取值 “I444P10”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i444p10">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I444P10")]
    I444P10 = 13,

    /// <summary>
    /// JavaScript 字符串取值 “I444P12”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i444p12">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I444P12")]
    I444P12 = 14,

    /// <summary>
    /// JavaScript 字符串取值 “I444A”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i444a">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I444A")]
    I444A = 15,

    /// <summary>
    /// JavaScript 字符串取值 “I444AP10”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i444ap10">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I444AP10")]
    I444AP10 = 16,

    /// <summary>
    /// JavaScript 字符串取值 “I444AP12”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-i444ap12">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("I444AP12")]
    I444AP12 = 17,

    /// <summary>
    /// JavaScript 字符串取值 “NV12”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-nv12">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("NV12")]
    NV12 = 18,

    /// <summary>
    /// JavaScript 字符串取值 “RGBA”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-rgba">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("RGBA")]
    RGBA = 19,

    /// <summary>
    /// JavaScript 字符串取值 “RGBX”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-rgbx">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("RGBX")]
    RGBX = 20,

    /// <summary>
    /// JavaScript 字符串取值 “BGRA”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-bgra">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("BGRA")]
    BGRA = 21,

    /// <summary>
    /// JavaScript 字符串取值 “BGRX”；属于 VideoPixelFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videopixelformat-bgrx">WebCodecs: 9.9 Pixel Format</see>
    /// </remarks>
    [ESName("BGRX")]
    BGRX = 22
}

/// <summary>
/// WebIDL enum VideoResizeModeEnum。定义于 Media Capture and Streams。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-main/#dom-videoresizemodeenum">Media Capture and Streams: 4.3.9 Constrainable Properties</see>
/// </remarks>
[String]
[ESName("VideoResizeModeEnum")]
public enum VideoResizeModeEnum
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 VideoResizeModeEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-main/#idl-def-VideoResizeModeEnum.none">Media Capture and Streams: 4.3.9 Constrainable Properties</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “crop-and-scale”；属于 VideoResizeModeEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-main/#idl-def-VideoResizeModeEnum.cropandscale">Media Capture and Streams: 4.3.9 Constrainable Properties</see>
    /// </remarks>
    [ESName("crop-and-scale")]
    CropAndScale = 1
}

/// <summary>
/// WebIDL enum VideoTransferCharacteristics。定义于 WebCodecs。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webcodecs/#enumdef-videotransfercharacteristics">WebCodecs: 9.12 Video Transfer Characteristics</see>
/// </remarks>
[String]
[ESName("VideoTransferCharacteristics")]
public enum VideoTransferCharacteristics
{
    /// <summary>
    /// JavaScript 字符串取值 “bt709”；属于 VideoTransferCharacteristics 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videotransfercharacteristics-bt709">WebCodecs: 9.12 Video Transfer Characteristics</see>
    /// </remarks>
    [ESName("bt709")]
    Bt709 = 0,

    /// <summary>
    /// JavaScript 字符串取值 “smpte170m”；属于 VideoTransferCharacteristics 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videotransfercharacteristics-smpte170m">WebCodecs: 9.12 Video Transfer Characteristics</see>
    /// </remarks>
    [ESName("smpte170m")]
    Smpte170m = 1,

    /// <summary>
    /// JavaScript 字符串取值 “iec61966-2-1”；属于 VideoTransferCharacteristics 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videotransfercharacteristics-iec61966-2-1">WebCodecs: 9.12 Video Transfer Characteristics</see>
    /// </remarks>
    [ESName("iec61966-2-1")]
    Iec6196621 = 2,

    /// <summary>
    /// JavaScript 字符串取值 “linear”；属于 VideoTransferCharacteristics 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videotransfercharacteristics-linear">WebCodecs: 9.12 Video Transfer Characteristics</see>
    /// </remarks>
    [ESName("linear")]
    Linear = 3,

    /// <summary>
    /// JavaScript 字符串取值 “pq”；属于 VideoTransferCharacteristics 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videotransfercharacteristics-pq">WebCodecs: 9.12 Video Transfer Characteristics</see>
    /// </remarks>
    [ESName("pq")]
    Pq = 4,

    /// <summary>
    /// JavaScript 字符串取值 “hlg”；属于 VideoTransferCharacteristics 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webcodecs/#dom-videotransfercharacteristics-hlg">WebCodecs: 9.12 Video Transfer Characteristics</see>
    /// </remarks>
    [ESName("hlg")]
    Hlg = 5
}

/// <summary>
/// WebIDL enum WakeLockType。定义于 Screen Wake Lock API。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/screen-wake-lock/#dom-wakelocktype">Screen Wake Lock API: 10. The WakeLockType enum</see>
/// </remarks>
[String]
[ESName("WakeLockType")]
public enum WakeLockType
{
    /// <summary>
    /// JavaScript 字符串取值 “screen”；属于 WakeLockType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/screen-wake-lock/#dom-wakelocktype-screen">Screen Wake Lock API: 10. The WakeLockType enum</see>
    /// </remarks>
    [ESName("screen")]
    Screen = 0
}

/// <summary>
/// WebIDL enum WebGLPowerPreference。定义于 WebGL Specification。
/// </summary>
/// <remarks>
/// <see href="https://registry.khronos.org/webgl/specs/latest/1.0/">WebGL Specification: WebGLPowerPreference</see>
/// </remarks>
[String]
[ESName("WebGLPowerPreference")]
public enum WebGLPowerPreference
{
    /// <summary>
    /// JavaScript 字符串取值 “default”；属于 WebGLPowerPreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://registry.khronos.org/webgl/specs/latest/1.0/">WebGL Specification: WebGLPowerPreference.default</see>
    /// </remarks>
    [ESName("default")]
    Default = 0,

    /// <summary>
    /// JavaScript 字符串取值 “low-power”；属于 WebGLPowerPreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://registry.khronos.org/webgl/specs/latest/1.0/">WebGL Specification: WebGLPowerPreference.low-power</see>
    /// </remarks>
    [ESName("low-power")]
    LowPower = 1,

    /// <summary>
    /// JavaScript 字符串取值 “high-performance”；属于 WebGLPowerPreference 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://registry.khronos.org/webgl/specs/latest/1.0/">WebGL Specification: WebGLPowerPreference.high-performance</see>
    /// </remarks>
    [ESName("high-performance")]
    HighPerformance = 2
}

/// <summary>
/// WebIDL enum WebTransportCongestionControl。定义于 WebTransport。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webtransport/#enumdef-webtransportcongestioncontrol">WebTransport: 6.9 Configuration</see>
/// </remarks>
[String]
[ESName("WebTransportCongestionControl")]
public enum WebTransportCongestionControl
{
    /// <summary>
    /// JavaScript 字符串取值 “default”；属于 WebTransportCongestionControl 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webtransport/#dom-webtransportcongestioncontrol-default">WebTransport: 6.9 Configuration</see>
    /// </remarks>
    [ESName("default")]
    Default = 0,

    /// <summary>
    /// JavaScript 字符串取值 “throughput”；属于 WebTransportCongestionControl 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webtransport/#dom-webtransportcongestioncontrol-throughput">WebTransport: 6.9 Configuration</see>
    /// </remarks>
    [ESName("throughput")]
    Throughput = 1,

    /// <summary>
    /// JavaScript 字符串取值 “low-latency”；属于 WebTransportCongestionControl 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webtransport/#dom-webtransportcongestioncontrol-low-latency">WebTransport: 6.9 Configuration</see>
    /// </remarks>
    [ESName("low-latency")]
    LowLatency = 2
}

/// <summary>
/// WebIDL enum WebTransportErrorSource。定义于 WebTransport。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webtransport/#enumdef-webtransporterrorsource">WebTransport: 12. WebTransportError Interface</see>
/// </remarks>
[String]
[ESName("WebTransportErrorSource")]
public enum WebTransportErrorSource
{
    /// <summary>
    /// JavaScript 字符串取值 “stream”；属于 WebTransportErrorSource 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webtransport/#dom-webtransporterrorsource-stream">WebTransport: 12. WebTransportError Interface</see>
    /// </remarks>
    [ESName("stream")]
    Stream = 0,

    /// <summary>
    /// JavaScript 字符串取值 “session”；属于 WebTransportErrorSource 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webtransport/#dom-webtransporterrorsource-session">WebTransport: 12. WebTransportError Interface</see>
    /// </remarks>
    [ESName("session")]
    Session = 1
}

/// <summary>
/// WebIDL enum WebTransportReliabilityMode。定义于 WebTransport。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/webtransport/#enumdef-webtransportreliabilitymode">WebTransport: 6 WebTransport Interface</see>
/// </remarks>
[String]
[ESName("WebTransportReliabilityMode")]
public enum WebTransportReliabilityMode
{
    /// <summary>
    /// JavaScript 字符串取值 “pending”；属于 WebTransportReliabilityMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webtransport/#dom-webtransportreliabilitymode-pending">WebTransport: 6 WebTransport Interface</see>
    /// </remarks>
    [ESName("pending")]
    Pending = 0,

    /// <summary>
    /// JavaScript 字符串取值 “reliable-only”；属于 WebTransportReliabilityMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webtransport/#dom-webtransportreliabilitymode-reliable-only">WebTransport: 6 WebTransport Interface</see>
    /// </remarks>
    [ESName("reliable-only")]
    ReliableOnly = 1,

    /// <summary>
    /// JavaScript 字符串取值 “supports-unreliable”；属于 WebTransportReliabilityMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/webtransport/#dom-webtransportreliabilitymode-supports-unreliable">WebTransport: 6 WebTransport Interface</see>
    /// </remarks>
    [ESName("supports-unreliable")]
    SupportsUnreliable = 2
}

/// <summary>
/// WebIDL enum WellKnownDirectory。定义于 File System Access。
/// </summary>
/// <remarks>
/// <see href="https://wicg.github.io/file-system-access/#enumdef-wellknowndirectory">File System Access: 3.2.2 Starting Directory</see>
/// </remarks>
[String]
[ESName("WellKnownDirectory")]
public enum WellKnownDirectory
{
    /// <summary>
    /// JavaScript 字符串取值 “desktop”；属于 WellKnownDirectory 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/file-system-access/#dom-wellknowndirectory-desktop">File System Access: 3.2.2 Starting Directory</see>
    /// </remarks>
    [ESName("desktop")]
    Desktop = 0,

    /// <summary>
    /// JavaScript 字符串取值 “documents”；属于 WellKnownDirectory 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/file-system-access/#dom-wellknowndirectory-documents">File System Access: 3.2.2 Starting Directory</see>
    /// </remarks>
    [ESName("documents")]
    Documents = 1,

    /// <summary>
    /// JavaScript 字符串取值 “downloads”；属于 WellKnownDirectory 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/file-system-access/#dom-wellknowndirectory-downloads">File System Access: 3.2.2 Starting Directory</see>
    /// </remarks>
    [ESName("downloads")]
    Downloads = 2,

    /// <summary>
    /// JavaScript 字符串取值 “music”；属于 WellKnownDirectory 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/file-system-access/#dom-wellknowndirectory-music">File System Access: 3.2.2 Starting Directory</see>
    /// </remarks>
    [ESName("music")]
    Music = 3,

    /// <summary>
    /// JavaScript 字符串取值 “pictures”；属于 WellKnownDirectory 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/file-system-access/#dom-wellknowndirectory-pictures">File System Access: 3.2.2 Starting Directory</see>
    /// </remarks>
    [ESName("pictures")]
    Pictures = 4,

    /// <summary>
    /// JavaScript 字符串取值 “videos”；属于 WellKnownDirectory 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://wicg.github.io/file-system-access/#dom-wellknowndirectory-videos">File System Access: 3.2.2 Starting Directory</see>
    /// </remarks>
    [ESName("videos")]
    Videos = 5
}

/// <summary>
/// WebIDL enum WindowAudioPreferenceEnum。定义于 Screen Capture。
/// </summary>
/// <remarks>
/// <see href="https://w3c.github.io/mediacapture-screen-share/#dom-windowaudiopreferenceenum">Screen Capture: 5.4.6 WindowAudioPreferenceEnum</see>
/// </remarks>
[String]
[ESName("WindowAudioPreferenceEnum")]
public enum WindowAudioPreferenceEnum
{
    /// <summary>
    /// JavaScript 字符串取值 “system”；属于 WindowAudioPreferenceEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-WindowAudioPreferenceEnum.system">Screen Capture: 5.4.6 WindowAudioPreferenceEnum</see>
    /// </remarks>
    [ESName("system")]
    System = 0,

    /// <summary>
    /// JavaScript 字符串取值 “window”；属于 WindowAudioPreferenceEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-WindowAudioPreferenceEnum.window">Screen Capture: 5.4.6 WindowAudioPreferenceEnum</see>
    /// </remarks>
    [ESName("window")]
    Window = 1,

    /// <summary>
    /// JavaScript 字符串取值 “exclude”；属于 WindowAudioPreferenceEnum 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://w3c.github.io/mediacapture-screen-share/#idl-def-WindowAudioPreferenceEnum.exclude">Screen Capture: 5.4.6 WindowAudioPreferenceEnum</see>
    /// </remarks>
    [ESName("exclude")]
    Exclude = 2
}

/// <summary>
/// WebIDL enum WorkerType。定义于 HTML Standard。
/// </summary>
/// <remarks>
/// <see href="https://html.spec.whatwg.org/multipage/workers.html#workertype">HTML Standard: 10.2.6.3 Dedicated workers and the Worker interface</see>
/// </remarks>
[String]
[ESName("WorkerType")]
public enum WorkerType
{
    /// <summary>
    /// JavaScript 字符串取值 “classic”；属于 WorkerType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: WorkerType.classic</see>
    /// </remarks>
    [ESName("classic")]
    Classic = 0,

    /// <summary>
    /// JavaScript 字符串取值 “module”；属于 WorkerType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://html.spec.whatwg.org/multipage/">HTML Standard: WorkerType.module</see>
    /// </remarks>
    [ESName("module")]
    Module = 1
}

/// <summary>
/// WebIDL enum WriteCommandType。定义于 File System Standard。
/// </summary>
/// <remarks>
/// <see href="https://fs.spec.whatwg.org/#enumdef-writecommandtype">File System Standard: 2.5 The FileSystemWritableFileStream interface</see>
/// </remarks>
[String]
[ESName("WriteCommandType")]
public enum WriteCommandType
{
    /// <summary>
    /// JavaScript 字符串取值 “write”；属于 WriteCommandType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fs.spec.whatwg.org/#dom-writecommandtype-write">File System Standard: 2.5 The FileSystemWritableFileStream interface</see>
    /// </remarks>
    /// <example>
    /// <code>await stream.write({ type: &quot;write&quot;, data: data })</code>
    /// </example>
    [ESName("write")]
    Write = 0,

    /// <summary>
    /// JavaScript 字符串取值 “seek”；属于 WriteCommandType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fs.spec.whatwg.org/#dom-writecommandtype-seek">File System Standard: 2.5 The FileSystemWritableFileStream interface</see>
    /// </remarks>
    /// <example>
    /// <code>await stream.write({ type: &quot;seek&quot;, position: position })</code>
    /// </example>
    [ESName("seek")]
    Seek = 1,

    /// <summary>
    /// JavaScript 字符串取值 “truncate”；属于 WriteCommandType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://fs.spec.whatwg.org/#dom-writecommandtype-truncate">File System Standard: 2.5 The FileSystemWritableFileStream interface</see>
    /// </remarks>
    /// <example>
    /// <code>await stream.write({ type: &quot;truncate&quot;, size: size })</code>
    /// </example>
    [ESName("truncate")]
    Truncate = 2
}

/// <summary>
/// WebIDL enum WriterFormat。定义于 Writing Assistance APIs。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#enumdef-writerformat">Writing Assistance APIs: 3 The writer API</see>
/// </remarks>
[String]
[ESName("WriterFormat")]
public enum WriterFormat
{
    /// <summary>
    /// JavaScript 字符串取值 “plain-text”；属于 WriterFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-writerformat-plain-text">Writing Assistance APIs: 3.4.3 Options</see>
    /// </remarks>
    [ESName("plain-text")]
    PlainText = 0,

    /// <summary>
    /// JavaScript 字符串取值 “markdown”；属于 WriterFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-writerformat-markdown">Writing Assistance APIs: 3.4.3 Options</see>
    /// </remarks>
    [ESName("markdown")]
    Markdown = 1
}

/// <summary>
/// WebIDL enum WriterLength。定义于 Writing Assistance APIs。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#enumdef-writerlength">Writing Assistance APIs: 3 The writer API</see>
/// </remarks>
[String]
[ESName("WriterLength")]
public enum WriterLength
{
    /// <summary>
    /// JavaScript 字符串取值 “short”；属于 WriterLength 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-writerlength-short">Writing Assistance APIs: 3.4.3 Options</see>
    /// </remarks>
    [ESName("short")]
    Short = 0,

    /// <summary>
    /// JavaScript 字符串取值 “medium”；属于 WriterLength 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-writerlength-medium">Writing Assistance APIs: 3.4.3 Options</see>
    /// </remarks>
    [ESName("medium")]
    Medium = 1,

    /// <summary>
    /// JavaScript 字符串取值 “long”；属于 WriterLength 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-writerlength-long">Writing Assistance APIs: 3.4.3 Options</see>
    /// </remarks>
    [ESName("long")]
    Long = 2
}

/// <summary>
/// WebIDL enum WriterTone。定义于 Writing Assistance APIs。
/// </summary>
/// <remarks>
/// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#enumdef-writertone">Writing Assistance APIs: 3 The writer API</see>
/// </remarks>
[String]
[ESName("WriterTone")]
public enum WriterTone
{
    /// <summary>
    /// JavaScript 字符串取值 “formal”；属于 WriterTone 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-writertone-formal">Writing Assistance APIs: 3.4.3 Options</see>
    /// </remarks>
    [ESName("formal")]
    Formal = 0,

    /// <summary>
    /// JavaScript 字符串取值 “neutral”；属于 WriterTone 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-writertone-neutral">Writing Assistance APIs: 3.4.3 Options</see>
    /// </remarks>
    [ESName("neutral")]
    Neutral = 1,

    /// <summary>
    /// JavaScript 字符串取值 “casual”；属于 WriterTone 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://webmachinelearning.github.io/writing-assistance-apis/#dom-writertone-casual">Writing Assistance APIs: 3.4.3 Options</see>
    /// </remarks>
    [ESName("casual")]
    Casual = 2
}

/// <summary>
/// Note: This feature is available in Web Workers, except for Service Workers. The XMLHttpRequest property responseType is an enumerated string value specifying the type of data contained in the response. It also lets the author change the response type. If an empty string is set as the value of responseType, the default value of text is used.
/// </summary>
/// <remarks>
/// <see href="https://developer.mozilla.org/en-US/docs/Web/API/XMLHttpRequest/responseType">MDN Web Docs: XMLHttpRequestResponseType</see>
/// </remarks>
[String]
[ESName("XMLHttpRequestResponseType")]
public enum XMLHttpRequestResponseType
{
    /// <summary>
    /// JavaScript 字符串取值 “”；属于 XMLHttpRequestResponseType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://xhr.spec.whatwg.org/">XMLHttpRequest Standard: XMLHttpRequestResponseType.</see>
    /// </remarks>
    [ESName("")]
    Empty = 0,

    /// <summary>
    /// JavaScript 字符串取值 “arraybuffer”；属于 XMLHttpRequestResponseType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://xhr.spec.whatwg.org/#dom-xmlhttprequestresponsetype-arraybuffer">XMLHttpRequest Standard: 3 Interface XMLHttpRequest</see>
    /// </remarks>
    [ESName("arraybuffer")]
    Arraybuffer = 1,

    /// <summary>
    /// JavaScript 字符串取值 “blob”；属于 XMLHttpRequestResponseType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://xhr.spec.whatwg.org/#dom-xmlhttprequestresponsetype-blob">XMLHttpRequest Standard: 3 Interface XMLHttpRequest</see>
    /// </remarks>
    [ESName("blob")]
    Blob = 2,

    /// <summary>
    /// JavaScript 字符串取值 “document”；属于 XMLHttpRequestResponseType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://xhr.spec.whatwg.org/#dom-xmlhttprequestresponsetype-document">XMLHttpRequest Standard: 3 Interface XMLHttpRequest</see>
    /// </remarks>
    [ESName("document")]
    Document = 3,

    /// <summary>
    /// JavaScript 字符串取值 “json”；属于 XMLHttpRequestResponseType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://xhr.spec.whatwg.org/#dom-xmlhttprequestresponsetype-json">XMLHttpRequest Standard: 3 Interface XMLHttpRequest</see>
    /// </remarks>
    [ESName("json")]
    Json = 4,

    /// <summary>
    /// JavaScript 字符串取值 “text”；属于 XMLHttpRequestResponseType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://xhr.spec.whatwg.org/#dom-xmlhttprequestresponsetype-text">XMLHttpRequest Standard: 3 Interface XMLHttpRequest</see>
    /// </remarks>
    [ESName("text")]
    Text = 5
}

/// <summary>
/// WebIDL enum XRBodyJoint。定义于 WebXR Body Tracking Module - Level 1。
/// </summary>
/// <remarks>
/// <see href="https://immersive-web.github.io/body-tracking/#enumdef-xrbodyjoint">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
/// </remarks>
[String]
[ESName("XRBodyJoint")]
public enum XRBodyJoint
{
    /// <summary>
    /// JavaScript 字符串取值 “hips”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-hips">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("hips")]
    Hips = 0,

    /// <summary>
    /// JavaScript 字符串取值 “spine-lower”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-spine-lower">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("spine-lower")]
    SpineLower = 1,

    /// <summary>
    /// JavaScript 字符串取值 “spine-middle”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-spine-middle">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("spine-middle")]
    SpineMiddle = 2,

    /// <summary>
    /// JavaScript 字符串取值 “spine-upper”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-spine-upper">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("spine-upper")]
    SpineUpper = 3,

    /// <summary>
    /// JavaScript 字符串取值 “chest”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-chest">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("chest")]
    Chest = 4,

    /// <summary>
    /// JavaScript 字符串取值 “neck”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-neck">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("neck")]
    Neck = 5,

    /// <summary>
    /// JavaScript 字符串取值 “head”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-head">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("head")]
    Head = 6,

    /// <summary>
    /// JavaScript 字符串取值 “left-shoulder”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-shoulder">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-shoulder")]
    LeftShoulder = 7,

    /// <summary>
    /// JavaScript 字符串取值 “left-scapula”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-scapula">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-scapula")]
    LeftScapula = 8,

    /// <summary>
    /// JavaScript 字符串取值 “left-arm-upper”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-arm-upper">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-arm-upper")]
    LeftArmUpper = 9,

    /// <summary>
    /// JavaScript 字符串取值 “left-arm-lower”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-arm-lower">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-arm-lower")]
    LeftArmLower = 10,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-wrist-twist”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-wrist-twist">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-wrist-twist")]
    LeftHandWristTwist = 11,

    /// <summary>
    /// JavaScript 字符串取值 “right-shoulder”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-shoulder">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-shoulder")]
    RightShoulder = 12,

    /// <summary>
    /// JavaScript 字符串取值 “right-scapula”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-scapula">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-scapula")]
    RightScapula = 13,

    /// <summary>
    /// JavaScript 字符串取值 “right-arm-upper”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-arm-upper">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-arm-upper")]
    RightArmUpper = 14,

    /// <summary>
    /// JavaScript 字符串取值 “right-arm-lower”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-arm-lower">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-arm-lower")]
    RightArmLower = 15,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-wrist-twist”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-wrist-twist">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-wrist-twist")]
    RightHandWristTwist = 16,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-palm”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-palm">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-palm")]
    LeftHandPalm = 17,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-wrist”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-wrist">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-wrist")]
    LeftHandWrist = 18,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-thumb-metacarpal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-thumb-metacarpal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-thumb-metacarpal")]
    LeftHandThumbMetacarpal = 19,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-thumb-phalanx-proximal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-thumb-phalanx-proximal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-thumb-phalanx-proximal")]
    LeftHandThumbPhalanxProximal = 20,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-thumb-phalanx-distal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-thumb-phalanx-distal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-thumb-phalanx-distal")]
    LeftHandThumbPhalanxDistal = 21,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-thumb-tip”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-thumb-tip">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-thumb-tip")]
    LeftHandThumbTip = 22,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-index-metacarpal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-index-metacarpal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-index-metacarpal")]
    LeftHandIndexMetacarpal = 23,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-index-phalanx-proximal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-index-phalanx-proximal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-index-phalanx-proximal")]
    LeftHandIndexPhalanxProximal = 24,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-index-phalanx-intermediate”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-index-phalanx-intermediate">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-index-phalanx-intermediate")]
    LeftHandIndexPhalanxIntermediate = 25,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-index-phalanx-distal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-index-phalanx-distal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-index-phalanx-distal")]
    LeftHandIndexPhalanxDistal = 26,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-index-tip”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-index-tip">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-index-tip")]
    LeftHandIndexTip = 27,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-middle-phalanx-metacarpal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-middle-phalanx-metacarpal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-middle-phalanx-metacarpal")]
    LeftHandMiddlePhalanxMetacarpal = 28,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-middle-phalanx-proximal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-middle-phalanx-proximal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-middle-phalanx-proximal")]
    LeftHandMiddlePhalanxProximal = 29,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-middle-phalanx-intermediate”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-middle-phalanx-intermediate">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-middle-phalanx-intermediate")]
    LeftHandMiddlePhalanxIntermediate = 30,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-middle-phalanx-distal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-middle-phalanx-distal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-middle-phalanx-distal")]
    LeftHandMiddlePhalanxDistal = 31,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-middle-tip”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-middle-tip">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-middle-tip")]
    LeftHandMiddleTip = 32,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-ring-metacarpal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-ring-metacarpal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-ring-metacarpal")]
    LeftHandRingMetacarpal = 33,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-ring-phalanx-proximal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-ring-phalanx-proximal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-ring-phalanx-proximal")]
    LeftHandRingPhalanxProximal = 34,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-ring-phalanx-intermediate”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-ring-phalanx-intermediate">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-ring-phalanx-intermediate")]
    LeftHandRingPhalanxIntermediate = 35,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-ring-phalanx-distal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-ring-phalanx-distal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-ring-phalanx-distal")]
    LeftHandRingPhalanxDistal = 36,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-ring-tip”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-ring-tip">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-ring-tip")]
    LeftHandRingTip = 37,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-little-metacarpal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-little-metacarpal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-little-metacarpal")]
    LeftHandLittleMetacarpal = 38,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-little-phalanx-proximal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-little-phalanx-proximal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-little-phalanx-proximal")]
    LeftHandLittlePhalanxProximal = 39,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-little-phalanx-intermediate”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-little-phalanx-intermediate">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-little-phalanx-intermediate")]
    LeftHandLittlePhalanxIntermediate = 40,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-little-phalanx-distal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-little-phalanx-distal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-little-phalanx-distal")]
    LeftHandLittlePhalanxDistal = 41,

    /// <summary>
    /// JavaScript 字符串取值 “left-hand-little-tip”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-hand-little-tip">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-hand-little-tip")]
    LeftHandLittleTip = 42,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-palm”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-palm">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-palm")]
    RightHandPalm = 43,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-wrist”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-wrist">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-wrist")]
    RightHandWrist = 44,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-thumb-metacarpal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-thumb-metacarpal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-thumb-metacarpal")]
    RightHandThumbMetacarpal = 45,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-thumb-phalanx-proximal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-thumb-phalanx-proximal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-thumb-phalanx-proximal")]
    RightHandThumbPhalanxProximal = 46,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-thumb-phalanx-distal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-thumb-phalanx-distal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-thumb-phalanx-distal")]
    RightHandThumbPhalanxDistal = 47,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-thumb-tip”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-thumb-tip">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-thumb-tip")]
    RightHandThumbTip = 48,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-index-metacarpal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-index-metacarpal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-index-metacarpal")]
    RightHandIndexMetacarpal = 49,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-index-phalanx-proximal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-index-phalanx-proximal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-index-phalanx-proximal")]
    RightHandIndexPhalanxProximal = 50,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-index-phalanx-intermediate”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-index-phalanx-intermediate">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-index-phalanx-intermediate")]
    RightHandIndexPhalanxIntermediate = 51,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-index-phalanx-distal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-index-phalanx-distal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-index-phalanx-distal")]
    RightHandIndexPhalanxDistal = 52,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-index-tip”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-index-tip">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-index-tip")]
    RightHandIndexTip = 53,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-middle-metacarpal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-middle-metacarpal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-middle-metacarpal")]
    RightHandMiddleMetacarpal = 54,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-middle-phalanx-proximal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-middle-phalanx-proximal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-middle-phalanx-proximal")]
    RightHandMiddlePhalanxProximal = 55,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-middle-phalanx-intermediate”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-middle-phalanx-intermediate">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-middle-phalanx-intermediate")]
    RightHandMiddlePhalanxIntermediate = 56,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-middle-phalanx-distal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-middle-phalanx-distal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-middle-phalanx-distal")]
    RightHandMiddlePhalanxDistal = 57,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-middle-tip”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-middle-tip">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-middle-tip")]
    RightHandMiddleTip = 58,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-ring-metacarpal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-ring-metacarpal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-ring-metacarpal")]
    RightHandRingMetacarpal = 59,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-ring-phalanx-proximal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-ring-phalanx-proximal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-ring-phalanx-proximal")]
    RightHandRingPhalanxProximal = 60,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-ring-phalanx-intermediate”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-ring-phalanx-intermediate">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-ring-phalanx-intermediate")]
    RightHandRingPhalanxIntermediate = 61,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-ring-phalanx-distal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-ring-phalanx-distal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-ring-phalanx-distal")]
    RightHandRingPhalanxDistal = 62,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-ring-tip”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-ring-tip">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-ring-tip")]
    RightHandRingTip = 63,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-little-metacarpal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-little-metacarpal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-little-metacarpal")]
    RightHandLittleMetacarpal = 64,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-little-phalanx-proximal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-little-phalanx-proximal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-little-phalanx-proximal")]
    RightHandLittlePhalanxProximal = 65,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-little-phalanx-intermediate”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-little-phalanx-intermediate">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-little-phalanx-intermediate")]
    RightHandLittlePhalanxIntermediate = 66,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-little-phalanx-distal”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-little-phalanx-distal">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-little-phalanx-distal")]
    RightHandLittlePhalanxDistal = 67,

    /// <summary>
    /// JavaScript 字符串取值 “right-hand-little-tip”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-hand-little-tip">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-hand-little-tip")]
    RightHandLittleTip = 68,

    /// <summary>
    /// JavaScript 字符串取值 “left-upper-leg”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-upper-leg">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-upper-leg")]
    LeftUpperLeg = 69,

    /// <summary>
    /// JavaScript 字符串取值 “left-lower-leg”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-lower-leg">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-lower-leg")]
    LeftLowerLeg = 70,

    /// <summary>
    /// JavaScript 字符串取值 “left-foot-ankle-twist”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-foot-ankle-twist">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-foot-ankle-twist")]
    LeftFootAnkleTwist = 71,

    /// <summary>
    /// JavaScript 字符串取值 “left-foot-ankle”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-foot-ankle">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-foot-ankle")]
    LeftFootAnkle = 72,

    /// <summary>
    /// JavaScript 字符串取值 “left-foot-subtalar”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-foot-subtalar">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-foot-subtalar")]
    LeftFootSubtalar = 73,

    /// <summary>
    /// JavaScript 字符串取值 “left-foot-transverse”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-foot-transverse">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-foot-transverse")]
    LeftFootTransverse = 74,

    /// <summary>
    /// JavaScript 字符串取值 “left-foot-ball”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-left-foot-ball">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("left-foot-ball")]
    LeftFootBall = 75,

    /// <summary>
    /// JavaScript 字符串取值 “right-upper-leg”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-upper-leg">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-upper-leg")]
    RightUpperLeg = 76,

    /// <summary>
    /// JavaScript 字符串取值 “right-lower-leg”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-lower-leg">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-lower-leg")]
    RightLowerLeg = 77,

    /// <summary>
    /// JavaScript 字符串取值 “right-foot-ankle-twist”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-foot-ankle-twist">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-foot-ankle-twist")]
    RightFootAnkleTwist = 78,

    /// <summary>
    /// JavaScript 字符串取值 “right-foot-ankle”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-foot-ankle">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-foot-ankle")]
    RightFootAnkle = 79,

    /// <summary>
    /// JavaScript 字符串取值 “right-foot-subtalar”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-foot-subtalar">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-foot-subtalar")]
    RightFootSubtalar = 80,

    /// <summary>
    /// JavaScript 字符串取值 “right-foot-transverse”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-foot-transverse">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-foot-transverse")]
    RightFootTransverse = 81,

    /// <summary>
    /// JavaScript 字符串取值 “right-foot-ball”；属于 XRBodyJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/body-tracking/#dom-xrbodyjoint-right-foot-ball">WebXR Body Tracking Module - Level 1: 2.3 XRBody</see>
    /// </remarks>
    [ESName("right-foot-ball")]
    RightFootBall = 82
}

/// <summary>
/// WebIDL enum XRDOMOverlayType。定义于 WebXR DOM Overlays Module。
/// </summary>
/// <remarks>
/// <see href="https://immersive-web.github.io/dom-overlays/#enumdef-xrdomoverlaytype">WebXR DOM Overlays Module: WebXR DOM Overlays Module</see>
/// </remarks>
[String]
[ESName("XRDOMOverlayType")]
public enum XRDOMOverlayType
{
    /// <summary>
    /// JavaScript 字符串取值 “screen”；属于 XRDOMOverlayType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/dom-overlays/#dom-xrdomoverlaytype-screen">WebXR DOM Overlays Module: WebXR DOM Overlays Module</see>
    /// </remarks>
    [ESName("screen")]
    Screen = 0,

    /// <summary>
    /// JavaScript 字符串取值 “floating”；属于 XRDOMOverlayType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/dom-overlays/#dom-xrdomoverlaytype-floating">WebXR DOM Overlays Module: WebXR DOM Overlays Module</see>
    /// </remarks>
    [ESName("floating")]
    Floating = 1,

    /// <summary>
    /// JavaScript 字符串取值 “head-locked”；属于 XRDOMOverlayType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/dom-overlays/#dom-xrdomoverlaytype-head-locked">WebXR DOM Overlays Module: WebXR DOM Overlays Module</see>
    /// </remarks>
    [ESName("head-locked")]
    HeadLocked = 2
}

/// <summary>
/// WebIDL enum XRDepthDataFormat。定义于 WebXR Depth Sensing Module。
/// </summary>
/// <remarks>
/// <see href="https://immersive-web.github.io/depth-sensing/#enumdef-xrdepthdataformat">WebXR Depth Sensing Module: 2.2 Intended depth type, data usage, and data formats</see>
/// </remarks>
[String]
[ESName("XRDepthDataFormat")]
public enum XRDepthDataFormat
{
    /// <summary>
    /// JavaScript 字符串取值 “luminance-alpha”；属于 XRDepthDataFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/depth-sensing/#dom-xrdepthdataformat-luminance-alpha">WebXR Depth Sensing Module: 2.2 Intended depth type, data usage, and data formats</see>
    /// </remarks>
    [ESName("luminance-alpha")]
    LuminanceAlpha = 0,

    /// <summary>
    /// JavaScript 字符串取值 “float32”；属于 XRDepthDataFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/depth-sensing/#dom-xrdepthdataformat-float32">WebXR Depth Sensing Module: 2.2 Intended depth type, data usage, and data formats</see>
    /// </remarks>
    [ESName("float32")]
    Float32 = 1,

    /// <summary>
    /// JavaScript 字符串取值 “unsigned-short”；属于 XRDepthDataFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/depth-sensing/#dom-xrdepthdataformat-unsigned-short">WebXR Depth Sensing Module: 2.2 Intended depth type, data usage, and data formats</see>
    /// </remarks>
    [ESName("unsigned-short")]
    UnsignedShort = 2
}

/// <summary>
/// WebIDL enum XRDepthType。定义于 WebXR Depth Sensing Module。
/// </summary>
/// <remarks>
/// <see href="https://immersive-web.github.io/depth-sensing/#enumdef-xrdepthtype">WebXR Depth Sensing Module: 2.2 Intended depth type, data usage, and data formats</see>
/// </remarks>
[String]
[ESName("XRDepthType")]
public enum XRDepthType
{
    /// <summary>
    /// JavaScript 字符串取值 “raw”；属于 XRDepthType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/depth-sensing/#dom-xrdepthtype-raw">WebXR Depth Sensing Module: 2.2 Intended depth type, data usage, and data formats</see>
    /// </remarks>
    [ESName("raw")]
    Raw = 0,

    /// <summary>
    /// JavaScript 字符串取值 “smooth”；属于 XRDepthType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/depth-sensing/#dom-xrdepthtype-smooth">WebXR Depth Sensing Module: 2.2 Intended depth type, data usage, and data formats</see>
    /// </remarks>
    [ESName("smooth")]
    Smooth = 1
}

/// <summary>
/// WebIDL enum XRDepthUsage。定义于 WebXR Depth Sensing Module。
/// </summary>
/// <remarks>
/// <see href="https://immersive-web.github.io/depth-sensing/#enumdef-xrdepthusage">WebXR Depth Sensing Module: 2.2 Intended depth type, data usage, and data formats</see>
/// </remarks>
[String]
[ESName("XRDepthUsage")]
public enum XRDepthUsage
{
    /// <summary>
    /// JavaScript 字符串取值 “cpu-optimized”；属于 XRDepthUsage 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/depth-sensing/#dom-xrdepthusage-cpu-optimized">WebXR Depth Sensing Module: 2.2 Intended depth type, data usage, and data formats</see>
    /// </remarks>
    [ESName("cpu-optimized")]
    CpuOptimized = 0,

    /// <summary>
    /// JavaScript 字符串取值 “gpu-optimized”；属于 XRDepthUsage 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/depth-sensing/#dom-xrdepthusage-gpu-optimized">WebXR Depth Sensing Module: 2.2 Intended depth type, data usage, and data formats</see>
    /// </remarks>
    [ESName("gpu-optimized")]
    GpuOptimized = 1
}

/// <summary>
/// Experimental: This is an experimental technologyCheck the Browser compatibility table carefully before using this in production. Secure context: This feature is available only in secure contexts (HTTPS), in some or all supporting browsers. The XRSession interface&apos;s read-only environmentBlendMode property identifies if, and to what degree, the computer-generated imagery is overlaid atop the real world. This is used to differentiate between fully-immersive VR sessions and AR sessions which render over a pass-through image of the real world, possibly partially transparently.
/// </summary>
/// <remarks>
/// <see href="https://developer.mozilla.org/en-US/docs/Web/API/XRSession/environmentBlendMode">MDN Web Docs: XREnvironmentBlendMode</see>
/// </remarks>
[String]
[ESName("XREnvironmentBlendMode")]
public enum XREnvironmentBlendMode
{
    /// <summary>
    /// JavaScript 字符串取值 “opaque”；属于 XREnvironmentBlendMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-ar-module/#dom-xrenvironmentblendmode-opaque">WebXR Augmented Reality Module - Level 1: 2.2 XREnvironmentBlendMode</see>
    /// </remarks>
    [ESName("opaque")]
    Opaque = 0,

    /// <summary>
    /// JavaScript 字符串取值 “alpha-blend”；属于 XREnvironmentBlendMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-ar-module/#dom-xrenvironmentblendmode-alpha-blend">WebXR Augmented Reality Module - Level 1: 2.2 XREnvironmentBlendMode</see>
    /// </remarks>
    [ESName("alpha-blend")]
    AlphaBlend = 1,

    /// <summary>
    /// JavaScript 字符串取值 “additive”；属于 XREnvironmentBlendMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-ar-module/#dom-xrenvironmentblendmode-additive">WebXR Augmented Reality Module - Level 1: 2.2 XREnvironmentBlendMode</see>
    /// </remarks>
    [ESName("additive")]
    Additive = 2
}

/// <summary>
/// Experimental: This is an experimental technologyCheck the Browser compatibility table carefully before using this in production. Secure context: This feature is available only in secure contexts (HTTPS), in some or all supporting browsers. The XRView interface&apos;s read-only eye property is a string indicating which eye&apos;s viewpoint the XRView represents: left or right. For views which represent neither eye, such as monoscopic views, this property&apos;s value is none.
/// </summary>
/// <remarks>
/// <see href="https://developer.mozilla.org/en-US/docs/Web/API/XRView/eye">MDN Web Docs: XREye</see>
/// </remarks>
[String]
[ESName("XREye")]
public enum XREye
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 XREye 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xreye-none">WebXR Device API: 7.2 XRView</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “left”；属于 XREye 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xreye-left">WebXR Device API: 7.2 XRView</see>
    /// </remarks>
    [ESName("left")]
    Left = 1,

    /// <summary>
    /// JavaScript 字符串取值 “right”；属于 XREye 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xreye-right">WebXR Device API: 7.2 XRView</see>
    /// </remarks>
    [ESName("right")]
    Right = 2
}

/// <summary>
/// WebIDL enum XRFisheyeModel。定义于 WebXR Layers API Level 1。
/// </summary>
/// <remarks>
/// <see href="https://immersive-web.github.io/layers/#enumdef-xrfisheyemodel">WebXR Layers API Level 1: 3.10.1 XRFisheyeLens</see>
/// </remarks>
[String]
[ESName("XRFisheyeModel")]
public enum XRFisheyeModel
{
    /// <summary>
    /// JavaScript 字符串取值 “equidistant”；属于 XRFisheyeModel 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/layers/#dom-xrfisheyemodel-equidistant">WebXR Layers API Level 1: 3.10.1 XRFisheyeLens</see>
    /// </remarks>
    [ESName("equidistant")]
    Equidistant = 0,

    /// <summary>
    /// JavaScript 字符串取值 “equisolid”；属于 XRFisheyeModel 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/layers/#dom-xrfisheyemodel-equisolid">WebXR Layers API Level 1: 3.10.1 XRFisheyeLens</see>
    /// </remarks>
    [ESName("equisolid")]
    Equisolid = 1,

    /// <summary>
    /// JavaScript 字符串取值 “polynomial”；属于 XRFisheyeModel 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/layers/#dom-xrfisheyemodel-polynomial">WebXR Layers API Level 1: 3.10.1 XRFisheyeLens</see>
    /// </remarks>
    [ESName("polynomial")]
    Polynomial = 2,

    /// <summary>
    /// JavaScript 字符串取值 “omnidirectional”；属于 XRFisheyeModel 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/layers/#dom-xrfisheyemodel-omnidirectional">WebXR Layers API Level 1: 3.10.1 XRFisheyeLens</see>
    /// </remarks>
    [ESName("omnidirectional")]
    Omnidirectional = 3
}

/// <summary>
/// WebIDL enum XRHandJoint。定义于 WebXR Hand Input Module - Level 1。
/// </summary>
/// <remarks>
/// <see href="https://immersive-web.github.io/webxr-hand-input/#enumdef-xrhandjoint">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
/// </remarks>
[String]
[ESName("XRHandJoint")]
public enum XRHandJoint
{
    /// <summary>
    /// JavaScript 字符串取值 “wrist”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-wrist">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("wrist")]
    Wrist = 0,

    /// <summary>
    /// JavaScript 字符串取值 “thumb-metacarpal”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-thumb-metacarpal">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("thumb-metacarpal")]
    ThumbMetacarpal = 1,

    /// <summary>
    /// JavaScript 字符串取值 “thumb-phalanx-proximal”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-thumb-phalanx-proximal">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("thumb-phalanx-proximal")]
    ThumbPhalanxProximal = 2,

    /// <summary>
    /// JavaScript 字符串取值 “thumb-phalanx-distal”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-thumb-phalanx-distal">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("thumb-phalanx-distal")]
    ThumbPhalanxDistal = 3,

    /// <summary>
    /// JavaScript 字符串取值 “thumb-tip”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-thumb-tip">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("thumb-tip")]
    ThumbTip = 4,

    /// <summary>
    /// JavaScript 字符串取值 “index-finger-metacarpal”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-index-finger-metacarpal">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("index-finger-metacarpal")]
    IndexFingerMetacarpal = 5,

    /// <summary>
    /// JavaScript 字符串取值 “index-finger-phalanx-proximal”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-index-finger-phalanx-proximal">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("index-finger-phalanx-proximal")]
    IndexFingerPhalanxProximal = 6,

    /// <summary>
    /// JavaScript 字符串取值 “index-finger-phalanx-intermediate”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-index-finger-phalanx-intermediate">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("index-finger-phalanx-intermediate")]
    IndexFingerPhalanxIntermediate = 7,

    /// <summary>
    /// JavaScript 字符串取值 “index-finger-phalanx-distal”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-index-finger-phalanx-distal">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("index-finger-phalanx-distal")]
    IndexFingerPhalanxDistal = 8,

    /// <summary>
    /// JavaScript 字符串取值 “index-finger-tip”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-index-finger-tip">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("index-finger-tip")]
    IndexFingerTip = 9,

    /// <summary>
    /// JavaScript 字符串取值 “middle-finger-metacarpal”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-middle-finger-metacarpal">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("middle-finger-metacarpal")]
    MiddleFingerMetacarpal = 10,

    /// <summary>
    /// JavaScript 字符串取值 “middle-finger-phalanx-proximal”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-middle-finger-phalanx-proximal">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("middle-finger-phalanx-proximal")]
    MiddleFingerPhalanxProximal = 11,

    /// <summary>
    /// JavaScript 字符串取值 “middle-finger-phalanx-intermediate”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-middle-finger-phalanx-intermediate">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("middle-finger-phalanx-intermediate")]
    MiddleFingerPhalanxIntermediate = 12,

    /// <summary>
    /// JavaScript 字符串取值 “middle-finger-phalanx-distal”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-middle-finger-phalanx-distal">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("middle-finger-phalanx-distal")]
    MiddleFingerPhalanxDistal = 13,

    /// <summary>
    /// JavaScript 字符串取值 “middle-finger-tip”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-middle-finger-tip">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("middle-finger-tip")]
    MiddleFingerTip = 14,

    /// <summary>
    /// JavaScript 字符串取值 “ring-finger-metacarpal”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-ring-finger-metacarpal">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("ring-finger-metacarpal")]
    RingFingerMetacarpal = 15,

    /// <summary>
    /// JavaScript 字符串取值 “ring-finger-phalanx-proximal”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-ring-finger-phalanx-proximal">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("ring-finger-phalanx-proximal")]
    RingFingerPhalanxProximal = 16,

    /// <summary>
    /// JavaScript 字符串取值 “ring-finger-phalanx-intermediate”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-ring-finger-phalanx-intermediate">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("ring-finger-phalanx-intermediate")]
    RingFingerPhalanxIntermediate = 17,

    /// <summary>
    /// JavaScript 字符串取值 “ring-finger-phalanx-distal”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-ring-finger-phalanx-distal">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("ring-finger-phalanx-distal")]
    RingFingerPhalanxDistal = 18,

    /// <summary>
    /// JavaScript 字符串取值 “ring-finger-tip”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-ring-finger-tip">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("ring-finger-tip")]
    RingFingerTip = 19,

    /// <summary>
    /// JavaScript 字符串取值 “pinky-finger-metacarpal”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-pinky-finger-metacarpal">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("pinky-finger-metacarpal")]
    PinkyFingerMetacarpal = 20,

    /// <summary>
    /// JavaScript 字符串取值 “pinky-finger-phalanx-proximal”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-pinky-finger-phalanx-proximal">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("pinky-finger-phalanx-proximal")]
    PinkyFingerPhalanxProximal = 21,

    /// <summary>
    /// JavaScript 字符串取值 “pinky-finger-phalanx-intermediate”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-pinky-finger-phalanx-intermediate">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("pinky-finger-phalanx-intermediate")]
    PinkyFingerPhalanxIntermediate = 22,

    /// <summary>
    /// JavaScript 字符串取值 “pinky-finger-phalanx-distal”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-pinky-finger-phalanx-distal">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("pinky-finger-phalanx-distal")]
    PinkyFingerPhalanxDistal = 23,

    /// <summary>
    /// JavaScript 字符串取值 “pinky-finger-tip”；属于 XRHandJoint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandjoint-pinky-finger-tip">WebXR Hand Input Module - Level 1: 3.3 XRHand</see>
    /// </remarks>
    [ESName("pinky-finger-tip")]
    PinkyFingerTip = 24
}

/// <summary>
/// WebIDL enum XRHandTrackingFrequencyHint。定义于 WebXR Hand Input Module - Level 1。
/// </summary>
/// <remarks>
/// <see href="https://immersive-web.github.io/webxr-hand-input/#enumdef-xrhandtrackingfrequencyhint">WebXR Hand Input Module - Level 1: 2.1 Hand-tracking configuration</see>
/// </remarks>
[String]
[ESName("XRHandTrackingFrequencyHint")]
public enum XRHandTrackingFrequencyHint
{
    /// <summary>
    /// JavaScript 字符串取值 “default”；属于 XRHandTrackingFrequencyHint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandtrackingfrequencyhint-default">WebXR Hand Input Module - Level 1: 2.1 Hand-tracking configuration</see>
    /// </remarks>
    [ESName("default")]
    Default = 0,

    /// <summary>
    /// JavaScript 字符串取值 “high”；属于 XRHandTrackingFrequencyHint 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-hand-input/#dom-xrhandtrackingfrequencyhint-high">WebXR Hand Input Module - Level 1: 2.1 Hand-tracking configuration</see>
    /// </remarks>
    [ESName("high")]
    High = 1
}

/// <summary>
/// Secure context: This feature is available only in secure contexts (HTTPS), in some or all supporting browsers. The read-only XRInputSource property handedness indicates which of the user&apos;s hands the WebXR input source is associated with, or if it&apos;s not associated with a hand at all.
/// </summary>
/// <remarks>
/// <see href="https://developer.mozilla.org/en-US/docs/Web/API/XRInputSource/handedness">MDN Web Docs: XRHandedness</see>
/// </remarks>
[String]
[ESName("XRHandedness")]
public enum XRHandedness
{
    /// <summary>
    /// JavaScript 字符串取值 “none”；属于 XRHandedness 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrhandedness-none">WebXR Device API: 10.1 XRInputSource</see>
    /// </remarks>
    [ESName("none")]
    None = 0,

    /// <summary>
    /// JavaScript 字符串取值 “left”；属于 XRHandedness 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrhandedness-left">WebXR Device API: 10.1 XRInputSource</see>
    /// </remarks>
    [ESName("left")]
    Left = 1,

    /// <summary>
    /// JavaScript 字符串取值 “right”；属于 XRHandedness 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrhandedness-right">WebXR Device API: 10.1 XRInputSource</see>
    /// </remarks>
    [ESName("right")]
    Right = 2
}

/// <summary>
/// WebIDL enum XRHitTestTrackableType。定义于 WebXR Hit Test Module。
/// </summary>
/// <remarks>
/// <see href="https://immersive-web.github.io/hit-test/#enumdef-xrhittesttrackabletype">WebXR Hit Test Module: WebXR Hit Test Module</see>
/// </remarks>
[String]
[ESName("XRHitTestTrackableType")]
public enum XRHitTestTrackableType
{
    /// <summary>
    /// JavaScript 字符串取值 “point”；属于 XRHitTestTrackableType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/hit-test/#dom-xrhittesttrackabletype-point">WebXR Hit Test Module: WebXR Hit Test Module</see>
    /// </remarks>
    [ESName("point")]
    Point = 0,

    /// <summary>
    /// JavaScript 字符串取值 “plane”；属于 XRHitTestTrackableType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/hit-test/#dom-xrhittesttrackabletype-plane">WebXR Hit Test Module: WebXR Hit Test Module</see>
    /// </remarks>
    [ESName("plane")]
    Plane = 1,

    /// <summary>
    /// JavaScript 字符串取值 “mesh”；属于 XRHitTestTrackableType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/hit-test/#dom-xrhittesttrackabletype-mesh">WebXR Hit Test Module: WebXR Hit Test Module</see>
    /// </remarks>
    [ESName("mesh")]
    Mesh = 2
}

/// <summary>
/// WebIDL enum XRInteractionMode。定义于 WebXR Augmented Reality Module - Level 1。
/// </summary>
/// <remarks>
/// <see href="https://immersive-web.github.io/webxr-ar-module/#enumdef-xrinteractionmode">WebXR Augmented Reality Module - Level 1: 2.3 XRInteractionMode</see>
/// </remarks>
[String]
[ESName("XRInteractionMode")]
public enum XRInteractionMode
{
    /// <summary>
    /// JavaScript 字符串取值 “screen-space”；属于 XRInteractionMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-ar-module/#dom-xrinteractionmode-screen-space">WebXR Augmented Reality Module - Level 1: 2.3 XRInteractionMode</see>
    /// </remarks>
    [ESName("screen-space")]
    ScreenSpace = 0,

    /// <summary>
    /// JavaScript 字符串取值 “world-space”；属于 XRInteractionMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr-ar-module/#dom-xrinteractionmode-world-space">WebXR Augmented Reality Module - Level 1: 2.3 XRInteractionMode</see>
    /// </remarks>
    [ESName("world-space")]
    WorldSpace = 1
}

/// <summary>
/// WebIDL enum XRLayerLayout。定义于 WebXR Layers API Level 1。
/// </summary>
/// <remarks>
/// <see href="https://immersive-web.github.io/layers/#enumdef-xrlayerlayout">WebXR Layers API Level 1: 3.2 XRLayerLayout</see>
/// </remarks>
[String]
[ESName("XRLayerLayout")]
public enum XRLayerLayout
{
    /// <summary>
    /// JavaScript 字符串取值 “default”；属于 XRLayerLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/layers/#dom-xrlayerlayout-default">WebXR Layers API Level 1: 3.2 XRLayerLayout</see>
    /// </remarks>
    [ESName("default")]
    Default = 0,

    /// <summary>
    /// JavaScript 字符串取值 “mono”；属于 XRLayerLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/layers/#dom-xrlayerlayout-mono">WebXR Layers API Level 1: 3.2 XRLayerLayout</see>
    /// </remarks>
    [ESName("mono")]
    Mono = 1,

    /// <summary>
    /// JavaScript 字符串取值 “stereo”；属于 XRLayerLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/layers/#dom-xrlayerlayout-stereo">WebXR Layers API Level 1: 3.2 XRLayerLayout</see>
    /// </remarks>
    [ESName("stereo")]
    Stereo = 2,

    /// <summary>
    /// JavaScript 字符串取值 “stereo-left-right”；属于 XRLayerLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/layers/#dom-xrlayerlayout-stereo-left-right">WebXR Layers API Level 1: 3.2 XRLayerLayout</see>
    /// </remarks>
    [ESName("stereo-left-right")]
    StereoLeftRight = 3,

    /// <summary>
    /// JavaScript 字符串取值 “stereo-top-bottom”；属于 XRLayerLayout 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/layers/#dom-xrlayerlayout-stereo-top-bottom">WebXR Layers API Level 1: 3.2 XRLayerLayout</see>
    /// </remarks>
    [ESName("stereo-top-bottom")]
    StereoTopBottom = 4
}

/// <summary>
/// WebIDL enum XRLayerQuality。定义于 WebXR Layers API Level 1。
/// </summary>
/// <remarks>
/// <see href="https://immersive-web.github.io/layers/#enumdef-xrlayerquality">WebXR Layers API Level 1: 3.3 XRLayerQuality</see>
/// </remarks>
[String]
[ESName("XRLayerQuality")]
public enum XRLayerQuality
{
    /// <summary>
    /// JavaScript 字符串取值 “default”；属于 XRLayerQuality 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/layers/#dom-xrlayerquality-default">WebXR Layers API Level 1: 3.3 XRLayerQuality</see>
    /// </remarks>
    [ESName("default")]
    Default = 0,

    /// <summary>
    /// JavaScript 字符串取值 “text-optimized”；属于 XRLayerQuality 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/layers/#dom-xrlayerquality-text-optimized">WebXR Layers API Level 1: 3.3 XRLayerQuality</see>
    /// </remarks>
    [ESName("text-optimized")]
    TextOptimized = 1,

    /// <summary>
    /// JavaScript 字符串取值 “graphics-optimized”；属于 XRLayerQuality 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/layers/#dom-xrlayerquality-graphics-optimized">WebXR Layers API Level 1: 3.3 XRLayerQuality</see>
    /// </remarks>
    [ESName("graphics-optimized")]
    GraphicsOptimized = 2
}

/// <summary>
/// WebIDL enum XRPlaneOrientation。定义于 WebXR Plane Detection Module。
/// </summary>
/// <remarks>
/// <see href="https://immersive-web.github.io/plane-detection/#enumdef-xrplaneorientation">WebXR Plane Detection Module: 3.1 XRPlaneOrientation</see>
/// </remarks>
[String]
[ESName("XRPlaneOrientation")]
public enum XRPlaneOrientation
{
    /// <summary>
    /// JavaScript 字符串取值 “horizontal”；属于 XRPlaneOrientation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/plane-detection/#dom-xrplaneorientation-horizontal">WebXR Plane Detection Module: 3.1 XRPlaneOrientation</see>
    /// </remarks>
    [ESName("horizontal")]
    Horizontal = 0,

    /// <summary>
    /// JavaScript 字符串取值 “vertical”；属于 XRPlaneOrientation 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/plane-detection/#dom-xrplaneorientation-vertical">WebXR Plane Detection Module: 3.1 XRPlaneOrientation</see>
    /// </remarks>
    [ESName("vertical")]
    Vertical = 1
}

/// <summary>
/// Experimental: This is an experimental technologyCheck the Browser compatibility table carefully before using this in production. Secure context: This feature is available only in secure contexts (HTTPS), in some or all supporting browsers. The requestReferenceSpace() method of the XRSession interface returns a Promise that resolves with an instance of either XRReferenceSpace or XRBoundedReferenceSpace as appropriate given the type of reference space requested.
/// </summary>
/// <remarks>
/// <see href="https://developer.mozilla.org/en-US/docs/Web/API/XRSession/requestReferenceSpace">MDN Web Docs: XRReferenceSpaceType</see>
/// </remarks>
[String]
[ESName("XRReferenceSpaceType")]
public enum XRReferenceSpaceType
{
    /// <summary>
    /// JavaScript 字符串取值 “viewer”；属于 XRReferenceSpaceType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrreferencespacetype-viewer">WebXR Device API: 6.2 XRReferenceSpace</see>
    /// </remarks>
    [ESName("viewer")]
    Viewer = 0,

    /// <summary>
    /// JavaScript 字符串取值 “local”；属于 XRReferenceSpaceType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrreferencespacetype-local">WebXR Device API: 6.2 XRReferenceSpace</see>
    /// </remarks>
    [ESName("local")]
    Local = 1,

    /// <summary>
    /// JavaScript 字符串取值 “local-floor”；属于 XRReferenceSpaceType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrreferencespacetype-local-floor">WebXR Device API: 6.2 XRReferenceSpace</see>
    /// </remarks>
    [ESName("local-floor")]
    LocalFloor = 2,

    /// <summary>
    /// JavaScript 字符串取值 “bounded-floor”；属于 XRReferenceSpaceType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrreferencespacetype-bounded-floor">WebXR Device API: 6.2 XRReferenceSpace</see>
    /// </remarks>
    [ESName("bounded-floor")]
    BoundedFloor = 3,

    /// <summary>
    /// JavaScript 字符串取值 “unbounded”；属于 XRReferenceSpaceType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrreferencespacetype-unbounded">WebXR Device API: 6.2 XRReferenceSpace</see>
    /// </remarks>
    [ESName("unbounded")]
    Unbounded = 4
}

/// <summary>
/// WebIDL enum XRReflectionFormat。定义于 WebXR Lighting Estimation API Level 1。
/// </summary>
/// <remarks>
/// <see href="https://immersive-web.github.io/lighting-estimation/#enumdef-xrreflectionformat">WebXR Lighting Estimation API Level 1: 2.2 XRReflectionFormat</see>
/// </remarks>
[String]
[ESName("XRReflectionFormat")]
public enum XRReflectionFormat
{
    /// <summary>
    /// JavaScript 字符串取值 “srgba8”；属于 XRReflectionFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/lighting-estimation/#dom-xrreflectionformat-srgba8">WebXR Lighting Estimation API Level 1: 2.2 XRReflectionFormat</see>
    /// </remarks>
    [ESName("srgba8")]
    Srgba8 = 0,

    /// <summary>
    /// JavaScript 字符串取值 “rgba16f”；属于 XRReflectionFormat 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/lighting-estimation/#dom-xrreflectionformat-rgba16f">WebXR Lighting Estimation API Level 1: 2.2 XRReflectionFormat</see>
    /// </remarks>
    [ESName("rgba16f")]
    Rgba16f = 1
}

/// <summary>
/// Experimental: This is an experimental technologyCheck the Browser compatibility table carefully before using this in production. Secure context: This feature is available only in secure contexts (HTTPS), in some or all supporting browsers. The XRSystem interface&apos;s requestSession() method returns a Promise which resolves to an XRSession object through which you can manage the requested type of WebXR session. While only one immersive VR session can be active at a time, multiple inline sessions can be in progress at once.
/// </summary>
/// <remarks>
/// <see href="https://developer.mozilla.org/en-US/docs/Web/API/XRSystem/requestSession">MDN Web Docs: XRSessionMode</see>
/// </remarks>
[String]
[ESName("XRSessionMode")]
public enum XRSessionMode
{
    /// <summary>
    /// JavaScript 字符串取值 “inline”；属于 XRSessionMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrsessionmode-inline">WebXR Device API: 3.3 XRSessionMode</see>
    /// </remarks>
    [ESName("inline")]
    Inline = 0,

    /// <summary>
    /// JavaScript 字符串取值 “immersive-vr”；属于 XRSessionMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrsessionmode-immersive-vr">WebXR Device API: 3.3 XRSessionMode</see>
    /// </remarks>
    [ESName("immersive-vr")]
    ImmersiveVr = 1,

    /// <summary>
    /// JavaScript 字符串取值 “immersive-ar”；属于 XRSessionMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrsessionmode-immersive-ar">WebXR Device API: 3.3 XRSessionMode</see>
    /// </remarks>
    [ESName("immersive-ar")]
    ImmersiveAr = 2
}

/// <summary>
/// Secure context: This feature is available only in secure contexts (HTTPS), in some or all supporting browsers. The read-only XRInputSource property targetRayMode indicates the method by which the target ray for the input source should be generated and how it should be presented to the user. Typically a target ray is drawn from the source of the targeting system along the target ray in the direction in which the user is looking or pointing. The style of the ray is generally up to you, as is the method for indicating the endpoint of the ray. The targeted point or object might be indicated by drawing a shape or highlighting the targeted surface or object. A target ray emitted by a hand controller: The target ray can be anything from a simple line (ideally fading over distance) to an animated effect, such as the science-fiction &quot;phaser&quot; style shown in the screenshot above.
/// </summary>
/// <remarks>
/// <see href="https://developer.mozilla.org/en-US/docs/Web/API/XRInputSource/targetRayMode">MDN Web Docs: XRTargetRayMode</see>
/// </remarks>
[String]
[ESName("XRTargetRayMode")]
public enum XRTargetRayMode
{
    /// <summary>
    /// JavaScript 字符串取值 “gaze”；属于 XRTargetRayMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrtargetraymode-gaze">WebXR Device API: 10.1 XRInputSource</see>
    /// </remarks>
    [ESName("gaze")]
    Gaze = 0,

    /// <summary>
    /// JavaScript 字符串取值 “tracked-pointer”；属于 XRTargetRayMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrtargetraymode-tracked-pointer">WebXR Device API: 10.1 XRInputSource</see>
    /// </remarks>
    [ESName("tracked-pointer")]
    TrackedPointer = 1,

    /// <summary>
    /// JavaScript 字符串取值 “screen”；属于 XRTargetRayMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrtargetraymode-screen">WebXR Device API: 10.1 XRInputSource</see>
    /// </remarks>
    [ESName("screen")]
    Screen = 2,

    /// <summary>
    /// JavaScript 字符串取值 “transient-pointer”；属于 XRTargetRayMode 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrtargetraymode-transient-pointer">WebXR Device API: 10.1 XRInputSource</see>
    /// </remarks>
    [ESName("transient-pointer")]
    TransientPointer = 3
}

/// <summary>
/// WebIDL enum XRTextureType。定义于 WebXR Layers API Level 1。
/// </summary>
/// <remarks>
/// <see href="https://immersive-web.github.io/layers/#enumdef-xrtexturetype">WebXR Layers API Level 1: 5.3 XRTextureType</see>
/// </remarks>
[String]
[ESName("XRTextureType")]
public enum XRTextureType
{
    /// <summary>
    /// JavaScript 字符串取值 “texture”；属于 XRTextureType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/layers/#dom-xrtexturetype-texture">WebXR Layers API Level 1: 5.3 XRTextureType</see>
    /// </remarks>
    [ESName("texture")]
    Texture = 0,

    /// <summary>
    /// JavaScript 字符串取值 “texture-array”；属于 XRTextureType 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/layers/#dom-xrtexturetype-texture-array">WebXR Layers API Level 1: 5.3 XRTextureType</see>
    /// </remarks>
    [ESName("texture-array")]
    TextureArray = 1
}

/// <summary>
/// Experimental: This is an experimental technologyCheck the Browser compatibility table carefully before using this in production. Secure context: This feature is available only in secure contexts (HTTPS), in some or all supporting browsers. The read-only visibilityState property of the XRSession interface is a string indicating whether the WebXR content is currently visible to the user, and if it is, whether it&apos;s the primary focus. Every time the visibility state changes, a visibilitychange event is fired on the XRSession object.
/// </summary>
/// <remarks>
/// <see href="https://developer.mozilla.org/en-US/docs/Web/API/XRSession/visibilityState">MDN Web Docs: XRVisibilityState</see>
/// </remarks>
[String]
[ESName("XRVisibilityState")]
public enum XRVisibilityState
{
    /// <summary>
    /// JavaScript 字符串取值 “visible”；属于 XRVisibilityState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrvisibilitystate-visible">WebXR Device API: 4.1 XRSession</see>
    /// </remarks>
    [ESName("visible")]
    Visible = 0,

    /// <summary>
    /// JavaScript 字符串取值 “visible-blurred”；属于 XRVisibilityState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrvisibilitystate-visible-blurred">WebXR Device API: 4.1 XRSession</see>
    /// </remarks>
    [ESName("visible-blurred")]
    VisibleBlurred = 1,

    /// <summary>
    /// JavaScript 字符串取值 “hidden”；属于 XRVisibilityState 的规范取值域。
    /// </summary>
    /// <remarks>
    /// <see href="https://immersive-web.github.io/webxr/#dom-xrvisibilitystate-hidden">WebXR Device API: 4.1 XRSession</see>
    /// </remarks>
    [ESName("hidden")]
    Hidden = 2
}
