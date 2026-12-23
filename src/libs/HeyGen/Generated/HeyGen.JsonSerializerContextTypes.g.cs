
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace HeyGen
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.CreateDecisionRequest? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.DecisionAssets? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::HeyGen.DecisionQuestion>? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.DecisionQuestion? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::HeyGen.DecisionAsset>? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.DecisionAsset? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.DecisionAssetType? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.DecisionType? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.CreateDecisionResponse? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.Decision? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::HeyGen.DecisionAnswer>? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.DecisionAnswer? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.DecisionUsage? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, double>? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.V2VideoGenerateRequest? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.V2VideoGenerateRequestDimension? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::HeyGen.V2VideoGenerateRequestVideoInput>? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.V2VideoGenerateRequestVideoInput? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.V2VideoGenerateRequestVideoInputCharacter? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.V2VideoGenerateRequestVideoInputVoice? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.V2TemplateGenerateRequest? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.V2TemplateGenerateRequestDimension? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.V2TemplateGenerateRequestVariables? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.V2TemplateGenerateRequestVariablesFirstName? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.V2TemplateGenerateRequestVariablesFirstNameProperties? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.V2VideoTranslateRequest? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.StreamingNewRequest? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.StreamingStartRequest? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.StreamingStartRequestSdp? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.StreamingIceRequest? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.StreamingIceRequestCandidate? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.StreamingTaskRequest? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.StreamingStopRequest? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.StreamingInterruptRequest? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.V1WebhookEndpointAddRequest? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.PersonalizedVideoAddContactRequest? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::HeyGen.PersonalizedVideoAddContactRequestVariablesListItem>? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::HeyGen.PersonalizedVideoAddContactRequestVariablesListItem? Type44 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::HeyGen.V2VideoGenerateRequestVideoInput>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::HeyGen.PersonalizedVideoAddContactRequestVariablesListItem>? ListType2 { get; set; }
    }
}