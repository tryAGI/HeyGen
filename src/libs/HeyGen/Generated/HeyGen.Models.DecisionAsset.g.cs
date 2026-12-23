
#nullable enable

namespace HeyGen
{
    /// <summary>
    /// One asset. Set the field that its type names; base64 also needs media_type.
    /// </summary>
    public sealed partial class DecisionAsset
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HeyGen.JsonConverters.DecisionAssetTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HeyGen.DecisionAssetType Type { get; set; }

        /// <summary>
        /// Public HTTPS address, for type url.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// Uploaded asset, for type asset_id.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("asset_id")]
        public string? AssetId { get; set; }

        /// <summary>
        /// MIME type of data, for type base64.<br/>
        /// Example: audio/wav
        /// </summary>
        /// <example>audio/wav</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("media_type")]
        public string? MediaType { get; set; }

        /// <summary>
        /// Base64 text, for type base64. The whole request can have at most 32 MiB.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public string? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionAsset" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="url">
        /// Public HTTPS address, for type url.
        /// </param>
        /// <param name="assetId">
        /// Uploaded asset, for type asset_id.
        /// </param>
        /// <param name="mediaType">
        /// MIME type of data, for type base64.<br/>
        /// Example: audio/wav
        /// </param>
        /// <param name="data">
        /// Base64 text, for type base64. The whole request can have at most 32 MiB.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionAsset(
            global::HeyGen.DecisionAssetType type,
            string? url,
            string? assetId,
            string? mediaType,
            string? data)
        {
            this.Type = type;
            this.Url = url;
            this.AssetId = assetId;
            this.MediaType = mediaType;
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionAsset" /> class.
        /// </summary>
        public DecisionAsset()
        {
        }

    }
}