
#nullable enable

namespace HeyGen
{
    /// <summary>
    /// Media shared by all questions, by name.
    /// </summary>
    public sealed partial class DecisionAssets
    {
        /// <summary>
        /// Up to 100 JPEG, PNG or WebP images.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("images")]
        public global::System.Collections.Generic.Dictionary<string, global::HeyGen.DecisionAsset>? Images { get; set; }

        /// <summary>
        /// Up to 10 MP4, WebM or MOV videos of 0.5 to 60 seconds, heard with their sound.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("videos")]
        public global::System.Collections.Generic.Dictionary<string, global::HeyGen.DecisionAsset>? Videos { get; set; }

        /// <summary>
        /// Up to 10 WAV, MP3, FLAC, OGG, M4A, AAC or WebM clips of at most 30 minutes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audios")]
        public global::System.Collections.Generic.Dictionary<string, global::HeyGen.DecisionAsset>? Audios { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionAssets" /> class.
        /// </summary>
        /// <param name="images">
        /// Up to 100 JPEG, PNG or WebP images.
        /// </param>
        /// <param name="videos">
        /// Up to 10 MP4, WebM or MOV videos of 0.5 to 60 seconds, heard with their sound.
        /// </param>
        /// <param name="audios">
        /// Up to 10 WAV, MP3, FLAC, OGG, M4A, AAC or WebM clips of at most 30 minutes.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionAssets(
            global::System.Collections.Generic.Dictionary<string, global::HeyGen.DecisionAsset>? images,
            global::System.Collections.Generic.Dictionary<string, global::HeyGen.DecisionAsset>? videos,
            global::System.Collections.Generic.Dictionary<string, global::HeyGen.DecisionAsset>? audios)
        {
            this.Images = images;
            this.Videos = videos;
            this.Audios = audios;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionAssets" /> class.
        /// </summary>
        public DecisionAssets()
        {
        }

    }
}