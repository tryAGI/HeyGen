
#nullable enable

namespace HeyGen
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateDecisionRequest
    {
        /// <summary>
        /// heygen-decision-1-turbo (default) or heygen-decision-1.<br/>
        /// Example: heygen-decision-1-turbo
        /// </summary>
        /// <example>heygen-decision-1-turbo</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        /// The material to evaluate, as a string, a JSON object or a JSON array.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object State { get; set; }

        /// <summary>
        /// Media shared by all questions, by name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assets")]
        public global::HeyGen.DecisionAssets? Assets { get; set; }

        /// <summary>
        /// 1 to 400 questions by name. Each question reads the shared input again.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("questions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::HeyGen.DecisionQuestion> Questions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDecisionRequest" /> class.
        /// </summary>
        /// <param name="state">
        /// The material to evaluate, as a string, a JSON object or a JSON array.
        /// </param>
        /// <param name="questions">
        /// 1 to 400 questions by name. Each question reads the shared input again.
        /// </param>
        /// <param name="model">
        /// heygen-decision-1-turbo (default) or heygen-decision-1.<br/>
        /// Example: heygen-decision-1-turbo
        /// </param>
        /// <param name="assets">
        /// Media shared by all questions, by name.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateDecisionRequest(
            object state,
            global::System.Collections.Generic.Dictionary<string, global::HeyGen.DecisionQuestion> questions,
            string? model,
            global::HeyGen.DecisionAssets? assets)
        {
            this.Model = model;
            this.State = state ?? throw new global::System.ArgumentNullException(nameof(state));
            this.Assets = assets;
            this.Questions = questions ?? throw new global::System.ArgumentNullException(nameof(questions));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDecisionRequest" /> class.
        /// </summary>
        public CreateDecisionRequest()
        {
        }

    }
}