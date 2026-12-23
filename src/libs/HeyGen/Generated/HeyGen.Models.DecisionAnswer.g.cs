
#nullable enable

namespace HeyGen
{
    /// <summary>
    /// One answer. The field that its type names has the value.
    /// </summary>
    public sealed partial class DecisionAnswer
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::HeyGen.JsonConverters.DecisionTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::HeyGen.DecisionType Type { get; set; }

        /// <summary>
        /// Probability that the statement is true, from 0 to 1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("noul")]
        public double? Noul { get; set; }

        /// <summary>
        /// The option with the highest probability.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("choice")]
        public string? Choice { get; set; }

        /// <summary>
        /// Probability-weighted level index.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("score")]
        public double? Score { get; set; }

        /// <summary>
        /// Probability of each option or level index.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("probabilities")]
        public global::System.Collections.Generic.Dictionary<string, double>? Probabilities { get; set; }

        /// <summary>
        /// Level description by index.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("legend")]
        public global::System.Collections.Generic.Dictionary<string, string>? Legend { get; set; }

        /// <summary>
        /// Concentration of the distribution. Absent for noul.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confidence")]
        public double? Confidence { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionAnswer" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="noul">
        /// Probability that the statement is true, from 0 to 1.
        /// </param>
        /// <param name="choice">
        /// The option with the highest probability.
        /// </param>
        /// <param name="score">
        /// Probability-weighted level index.
        /// </param>
        /// <param name="probabilities">
        /// Probability of each option or level index.
        /// </param>
        /// <param name="legend">
        /// Level description by index.
        /// </param>
        /// <param name="confidence">
        /// Concentration of the distribution. Absent for noul.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionAnswer(
            global::HeyGen.DecisionType type,
            double? noul,
            string? choice,
            double? score,
            global::System.Collections.Generic.Dictionary<string, double>? probabilities,
            global::System.Collections.Generic.Dictionary<string, string>? legend,
            double? confidence)
        {
            this.Type = type;
            this.Noul = noul;
            this.Choice = choice;
            this.Score = score;
            this.Probabilities = probabilities;
            this.Legend = legend;
            this.Confidence = confidence;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionAnswer" /> class.
        /// </summary>
        public DecisionAnswer()
        {
        }

    }
}