
#nullable enable

namespace HeyGen
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionType
    {
        /// <summary>
        ///
        /// </summary>
        Choice,
        /// <summary>
        ///
        /// </summary>
        Noul,
        /// <summary>
        ///
        /// </summary>
        Score,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionType value)
        {
            return value switch
            {
                DecisionType.Choice => "choice",
                DecisionType.Noul => "noul",
                DecisionType.Score => "score",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionType? ToEnum(string value)
        {
            return value switch
            {
                "choice" => DecisionType.Choice,
                "noul" => DecisionType.Noul,
                "score" => DecisionType.Score,
                _ => null,
            };
        }
    }
}