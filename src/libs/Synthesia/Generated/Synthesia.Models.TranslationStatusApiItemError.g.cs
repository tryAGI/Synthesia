
#nullable enable

namespace Synthesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class TranslationStatusApiItemError
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Language { get; set; }

        /// <summary>
        /// The ID of the translated video, or null if it does not exist yet or cannot be found. The video can be fetched through `GET /v2/videos/{video_id}` once `status` is `complete` and `step` is `generation`. Drafts (`status` is `complete` and `step` is `translation`) are not returned there.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("videoId")]
        public global::System.Guid? VideoId { get; set; }

        /// <summary>
        /// Default Value: error
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Synthesia.JsonConverters.TranslationStatusApiItemErrorStatusJsonConverter))]
        public global::Synthesia.TranslationStatusApiItemErrorStatus? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("errorCode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Synthesia.JsonConverters.TranslationStatusApiItemErrorErrorCodeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Synthesia.TranslationStatusApiItemErrorErrorCode ErrorCode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TranslationStatusApiItemError" /> class.
        /// </summary>
        /// <param name="language"></param>
        /// <param name="errorCode"></param>
        /// <param name="videoId">
        /// The ID of the translated video, or null if it does not exist yet or cannot be found. The video can be fetched through `GET /v2/videos/{video_id}` once `status` is `complete` and `step` is `generation`. Drafts (`status` is `complete` and `step` is `translation`) are not returned there.
        /// </param>
        /// <param name="status">
        /// Default Value: error
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TranslationStatusApiItemError(
            string language,
            global::Synthesia.TranslationStatusApiItemErrorErrorCode errorCode,
            global::System.Guid? videoId,
            global::Synthesia.TranslationStatusApiItemErrorStatus? status)
        {
            this.Language = language ?? throw new global::System.ArgumentNullException(nameof(language));
            this.VideoId = videoId;
            this.Status = status;
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TranslationStatusApiItemError" /> class.
        /// </summary>
        public TranslationStatusApiItemError()
        {
        }

    }
}