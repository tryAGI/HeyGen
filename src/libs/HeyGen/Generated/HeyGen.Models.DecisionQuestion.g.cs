
#nullable enable

namespace HeyGen
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionQuestion
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HeyGen.JsonConverters.DecisionTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HeyGen.DecisionType Type { get; set; }

        /// <summary>
        /// The question or rule, as text or JSON. The question name is used without it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public object? Instructions { get; set; }

        /// <summary>
        /// noul: optional "true" and "false" descriptions. choice: 1 to 255 named options. score: an array of 1 to 10 level descriptions from low to high.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        public object? Criteria { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionQuestion" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="instructions">
        /// The question or rule, as text or JSON. The question name is used without it.
        /// </param>
        /// <param name="criteria">
        /// noul: optional "true" and "false" descriptions. choice: 1 to 255 named options. score: an array of 1 to 10 level descriptions from low to high.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionQuestion(
            global::HeyGen.DecisionType type,
            object? instructions,
            object? criteria)
        {
            this.Type = type;
            this.Instructions = instructions;
            this.Criteria = criteria;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionQuestion" /> class.
        /// </summary>
        public DecisionQuestion()
        {
        }

    }
}