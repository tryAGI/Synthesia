
#nullable enable

namespace Synthesia
{
    /// <summary>
    /// The engine EXPRESS avatars are rendered with: `express_3` (the default when omitted) or `express_3_turbo` (EXPRESS-3 Turbo, opt-in). Requires the expressive avatars API entitlement for the workspace.
    /// </summary>
    public enum VideoFromTemplateApiAvatarEngine
    {
        /// <summary>
        /// `express_3` (the default when omitted) or `express_3_turbo` (EXPRESS-3 Turbo, opt-in). Requires the expressive avatars API entitlement for the workspace.
        /// </summary>
        Express3,
        /// <summary>
        /// `express_3` (the default when omitted) or `express_3_turbo` (EXPRESS-3 Turbo, opt-in). Requires the expressive avatars API entitlement for the workspace.
        /// </summary>
        Express3Turbo,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoFromTemplateApiAvatarEngineExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoFromTemplateApiAvatarEngine value)
        {
            return value switch
            {
                VideoFromTemplateApiAvatarEngine.Express3 => "express_3",
                VideoFromTemplateApiAvatarEngine.Express3Turbo => "express_3_turbo",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoFromTemplateApiAvatarEngine? ToEnum(string value)
        {
            return value switch
            {
                "express_3" => VideoFromTemplateApiAvatarEngine.Express3,
                "express_3_turbo" => VideoFromTemplateApiAvatarEngine.Express3Turbo,
                _ => null,
            };
        }
    }
}