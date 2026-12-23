
#nullable enable

namespace HeyGen
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionAssetType
    {
        /// <summary>
        ///
        /// </summary>
        AssetId,
        /// <summary>
        ///
        /// </summary>
        Base64,
        /// <summary>
        ///
        /// </summary>
        Url,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionAssetTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionAssetType value)
        {
            return value switch
            {
                DecisionAssetType.AssetId => "asset_id",
                DecisionAssetType.Base64 => "base64",
                DecisionAssetType.Url => "url",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionAssetType? ToEnum(string value)
        {
            return value switch
            {
                "asset_id" => DecisionAssetType.AssetId,
                "base64" => DecisionAssetType.Base64,
                "url" => DecisionAssetType.Url,
                _ => null,
            };
        }
    }
}