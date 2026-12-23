
#nullable enable

namespace Synthesia
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateWebhookRequestEvent
    {
        /// <summary>
        ///
        /// </summary>
        AttemptCompleted,
        /// <summary>
        ///
        /// </summary>
        VideoCompleted,
        /// <summary>
        ///
        /// </summary>
        VideoFailed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateWebhookRequestEventExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateWebhookRequestEvent value)
        {
            return value switch
            {
                CreateWebhookRequestEvent.AttemptCompleted => "attempt.completed",
                CreateWebhookRequestEvent.VideoCompleted => "video.completed",
                CreateWebhookRequestEvent.VideoFailed => "video.failed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateWebhookRequestEvent? ToEnum(string value)
        {
            return value switch
            {
                "attempt.completed" => CreateWebhookRequestEvent.AttemptCompleted,
                "video.completed" => CreateWebhookRequestEvent.VideoCompleted,
                "video.failed" => CreateWebhookRequestEvent.VideoFailed,
                _ => null,
            };
        }
    }
}