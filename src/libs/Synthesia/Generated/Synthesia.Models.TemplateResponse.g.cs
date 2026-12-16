
#nullable enable

namespace Synthesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class TemplateResponse
    {
        /// <summary>
        /// Optional folder ID. If provided, the new video will be created under this folder and inherit its permissions.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("folderId")]
        public global::System.Guid? FolderId { get; set; }

        /// <summary>
        /// A callback ID that you may attach to the Video object. This is useful in the scenario where you need to store additional metadata on the video.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("callbackId")]
        public string? CallbackId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ctaSettings")]
        public global::Synthesia.CtaSettings? CtaSettings { get; set; }

        /// <summary>
        /// Description of the video (used on the video's share page). Defaults to the template description.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Unique identifier of the template from which to create this video. This may be retrieved from the templates page in STUDIO.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("templateId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid TemplateId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("templateData")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object TemplateData { get; set; }

        /// <summary>
        /// Describes if the video is a test video. Test videos do not count towards your quota but are rendered with a watermark.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("test")]
        public bool? Test { get; set; }

        /// <summary>
        /// Title of the video (used on the video's share page). Defaults to the template title.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// Describes the private settings of the video. - If public, the video's share page is active. - If private, the video's share page is not active; visitors will receive a 404 Not Found response.<br/>
        /// Default Value: private
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("visibility")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Synthesia.JsonConverters.TemplateResponseVisibilityJsonConverter))]
        public global::Synthesia.TemplateResponseVisibility? Visibility { get; set; }

        /// <summary>
        /// The engine EXPRESS avatars are rendered with: `express_3` (the default when omitted) or `express_3_turbo` (EXPRESS-3 Turbo, opt-in). Requires the expressive avatars API entitlement for the workspace.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("avatarEngine")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Synthesia.JsonConverters.TemplateResponseAvatarEngineJsonConverter))]
        public global::Synthesia.TemplateResponseAvatarEngine? AvatarEngine { get; set; }

        /// <summary>
        /// Brand kit ID for the video. Defaults to 'workspace_default' if not set: the workspace's default brand kit is applied, and it can replace the template's avatars and styling. Use 'no_brand_kit' to keep the template's own styling and avatars, or a UUID for a custom brand kit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("brandKitId")]
        public string? BrandKitId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public int? CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("download")]
        public string? Download { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration")]
        public string? Duration { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public global::System.Guid? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastUpdatedAt")]
        public int? LastUpdatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("variables")]
        public global::System.Collections.Generic.IList<object>? Variables { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TemplateResponse" /> class.
        /// </summary>
        /// <param name="templateId">
        /// Unique identifier of the template from which to create this video. This may be retrieved from the templates page in STUDIO.
        /// </param>
        /// <param name="templateData"></param>
        /// <param name="userId"></param>
        /// <param name="folderId">
        /// Optional folder ID. If provided, the new video will be created under this folder and inherit its permissions.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="callbackId">
        /// A callback ID that you may attach to the Video object. This is useful in the scenario where you need to store additional metadata on the video.
        /// </param>
        /// <param name="ctaSettings"></param>
        /// <param name="description">
        /// Description of the video (used on the video's share page). Defaults to the template description.
        /// </param>
        /// <param name="test">
        /// Describes if the video is a test video. Test videos do not count towards your quota but are rendered with a watermark.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="title">
        /// Title of the video (used on the video's share page). Defaults to the template title.
        /// </param>
        /// <param name="visibility">
        /// Describes the private settings of the video. - If public, the video's share page is active. - If private, the video's share page is not active; visitors will receive a 404 Not Found response.<br/>
        /// Default Value: private
        /// </param>
        /// <param name="avatarEngine">
        /// The engine EXPRESS avatars are rendered with: `express_3` (the default when omitted) or `express_3_turbo` (EXPRESS-3 Turbo, opt-in). Requires the expressive avatars API entitlement for the workspace.
        /// </param>
        /// <param name="brandKitId">
        /// Brand kit ID for the video. Defaults to 'workspace_default' if not set: the workspace's default brand kit is applied, and it can replace the template's avatars and styling. Use 'no_brand_kit' to keep the template's own styling and avatars, or a UUID for a custom brand kit.
        /// </param>
        /// <param name="createdAt"></param>
        /// <param name="download"></param>
        /// <param name="duration"></param>
        /// <param name="id"></param>
        /// <param name="lastUpdatedAt"></param>
        /// <param name="variables"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TemplateResponse(
            global::System.Guid templateId,
            object templateData,
            string userId,
            global::System.Guid? folderId,
            string? callbackId,
            global::Synthesia.CtaSettings? ctaSettings,
            string? description,
            bool? test,
            string? title,
            global::Synthesia.TemplateResponseVisibility? visibility,
            global::Synthesia.TemplateResponseAvatarEngine? avatarEngine,
            string? brandKitId,
            int? createdAt,
            string? download,
            string? duration,
            global::System.Guid? id,
            int? lastUpdatedAt,
            global::System.Collections.Generic.IList<object>? variables)
        {
            this.FolderId = folderId;
            this.CallbackId = callbackId;
            this.CtaSettings = ctaSettings;
            this.Description = description;
            this.TemplateId = templateId;
            this.TemplateData = templateData ?? throw new global::System.ArgumentNullException(nameof(templateData));
            this.Test = test;
            this.Title = title;
            this.Visibility = visibility;
            this.AvatarEngine = avatarEngine;
            this.BrandKitId = brandKitId;
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
            this.CreatedAt = createdAt;
            this.Download = download;
            this.Duration = duration;
            this.Id = id;
            this.LastUpdatedAt = lastUpdatedAt;
            this.Variables = variables;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TemplateResponse" /> class.
        /// </summary>
        public TemplateResponse()
        {
        }

    }
}