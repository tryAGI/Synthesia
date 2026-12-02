
#nullable enable

namespace Synthesia
{
    /// <summary>
    /// The stage of a dub's generation that the frontend shows.
    /// </summary>
    public enum DubbingGenerationStage
    {
        /// <summary>
        ///
        /// </summary>
        Finalizing,
        /// <summary>
        ///
        /// </summary>
        Pending,
        /// <summary>
        ///
        /// </summary>
        Processing,
        /// <summary>
        ///
        /// </summary>
        Transforming,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DubbingGenerationStageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DubbingGenerationStage value)
        {
            return value switch
            {
                DubbingGenerationStage.Finalizing => "finalizing",
                DubbingGenerationStage.Pending => "pending",
                DubbingGenerationStage.Processing => "processing",
                DubbingGenerationStage.Transforming => "transforming",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DubbingGenerationStage? ToEnum(string value)
        {
            return value switch
            {
                "finalizing" => DubbingGenerationStage.Finalizing,
                "pending" => DubbingGenerationStage.Pending,
                "processing" => DubbingGenerationStage.Processing,
                "transforming" => DubbingGenerationStage.Transforming,
                _ => null,
            };
        }
    }
}