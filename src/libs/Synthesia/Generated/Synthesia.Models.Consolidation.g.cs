
#nullable enable

namespace Synthesia
{
    /// <summary>
    /// Marks the events a client may show as one line.<br/>
    /// The audit log stores every event on its own. Events with the same `key` belong together, for<br/>
    /// example the credit charges of one user for one video in one hour.
    /// </summary>
    public sealed partial class Consolidation
    {
        /// <summary>
        /// Events with the same key belong together
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// Identifies this event within its group. Count each one once.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("eventId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EventId { get; set; }

        /// <summary>
        /// Names of the numeric `details` fields to sum across the group
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sumFields")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> SumFields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Consolidation" /> class.
        /// </summary>
        /// <param name="key">
        /// Events with the same key belong together
        /// </param>
        /// <param name="eventId">
        /// Identifies this event within its group. Count each one once.
        /// </param>
        /// <param name="sumFields">
        /// Names of the numeric `details` fields to sum across the group
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Consolidation(
            string key,
            string eventId,
            global::System.Collections.Generic.IList<string> sumFields)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.EventId = eventId ?? throw new global::System.ArgumentNullException(nameof(eventId));
            this.SumFields = sumFields ?? throw new global::System.ArgumentNullException(nameof(sumFields));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Consolidation" /> class.
        /// </summary>
        public Consolidation()
        {
        }

    }
}