
#nullable enable

namespace Weave
{
    /// <summary>
    /// Filter by live tag assignments on a conversation or trace.
    /// </summary>
    public sealed partial class AgentConversationTagFilter
    {
        /// <summary>
        /// Match live assignments of any listed tag.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tag_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::System.Guid> TagIds { get; set; }

        /// <summary>
        /// Exclude matches instead of including them.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("exclude")]
        public bool? Exclude { get; set; }

        /// <summary>
        /// Match tags on any trace in the conversation or on the queried trace.<br/>
        /// Default Value: any_trace_in_conversation
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Weave.JsonConverters.AgentConversationTagFilterScopeJsonConverter))]
        public global::Weave.AgentConversationTagFilterScope? Scope { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentConversationTagFilter" /> class.
        /// </summary>
        /// <param name="tagIds">
        /// Match live assignments of any listed tag.
        /// </param>
        /// <param name="exclude">
        /// Exclude matches instead of including them.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="scope">
        /// Match tags on any trace in the conversation or on the queried trace.<br/>
        /// Default Value: any_trace_in_conversation
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentConversationTagFilter(
            global::System.Collections.Generic.IList<global::System.Guid> tagIds,
            bool? exclude,
            global::Weave.AgentConversationTagFilterScope? scope)
        {
            this.TagIds = tagIds ?? throw new global::System.ArgumentNullException(nameof(tagIds));
            this.Exclude = exclude;
            this.Scope = scope;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentConversationTagFilter" /> class.
        /// </summary>
        public AgentConversationTagFilter()
        {
        }

    }
}