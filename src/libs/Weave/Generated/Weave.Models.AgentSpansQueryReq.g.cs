
#nullable enable

namespace Weave
{
    /// <summary>
    /// Request to query agent spans for a project.<br/>
    /// When `group_by` is empty (or omitted), returns raw span rows in the<br/>
    /// response's `spans` field. When `group_by` is non-empty, returns<br/>
    /// aggregate group rows in the response's `groups` field.
    /// </summary>
    public sealed partial class AgentSpansQueryReq
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProjectId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("query")]
        public global::Weave.Query? Query { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("group_by")]
        public global::System.Collections.Generic.IList<global::Weave.AgentGroupByRef>? GroupBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("measures")]
        public global::System.Collections.Generic.IList<global::Weave.AgentSpanMeasureSpec>? Measures { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("group_filters")]
        public global::System.Collections.Generic.IList<global::Weave.AgentSpanGroupFilter>? GroupFilters { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("group_distributions")]
        public global::System.Collections.Generic.IList<global::Weave.AgentSpanGroupDistributionSpec>? GroupDistributions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_attr_columns")]
        public global::System.Collections.Generic.IList<global::Weave.AgentSpanValueRef>? CustomAttrColumns { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_details")]
        public bool? IncludeDetails { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_costs")]
        public bool? IncludeCosts { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_message_previews")]
        public bool? IncludeMessagePreviews { get; set; }

        /// <summary>
        /// Without `group_by`, sorts span rows by a span column such as `started_at`, `ended_at` or `input_tokens`; the default is `started_at` descending. With `group_by`, sorts groups by a group key alias, a measure alias, or an aggregate: `last_seen`, `first_seen`, `span_count`, `invocation_count`, `conversation_count`, `error_count`, `total_duration_ms` or a `total_*_tokens` sum; the default is the first measure, else `last_seen` descending. Span columns such as `started_at` are rejected for grouped queries.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sort_by")]
        public global::System.Collections.Generic.IList<global::Weave.AgentSortBy>? SortBy { get; set; }

        /// <summary>
        /// Default Value: 100
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit")]
        public int? Limit { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("offset")]
        public int? Offset { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("started_after")]
        public global::System.DateTime? StartedAfter { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("started_before")]
        public global::System.DateTime? StartedBefore { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("signal_filters")]
        public global::Weave.AgentSignalFilter? SignalFilters { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("insight_filters")]
        public global::System.Collections.Generic.IList<global::Weave.AgentInsightFilter>? InsightFilters { get; set; }

        /// <summary>
        /// Match each Insights filter on any trace in the conversation or all filters on the queried trace. At trace scope, failures match the turns they are attributed to.<br/>
        /// Default Value: any_trace_in_conversation
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("insight_filter_scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Weave.JsonConverters.AgentSpansQueryReqInsightFilterScopeJsonConverter))]
        public global::Weave.AgentSpansQueryReqInsightFilterScope? InsightFilterScope { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tag_filter")]
        public global::Weave.AgentConversationTagFilter? TagFilter { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSpansQueryReq" /> class.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="query"></param>
        /// <param name="groupBy"></param>
        /// <param name="measures"></param>
        /// <param name="groupFilters"></param>
        /// <param name="groupDistributions"></param>
        /// <param name="customAttrColumns"></param>
        /// <param name="includeDetails">
        /// Default Value: false
        /// </param>
        /// <param name="includeCosts">
        /// Default Value: false
        /// </param>
        /// <param name="includeMessagePreviews">
        /// Default Value: true
        /// </param>
        /// <param name="sortBy">
        /// Without `group_by`, sorts span rows by a span column such as `started_at`, `ended_at` or `input_tokens`; the default is `started_at` descending. With `group_by`, sorts groups by a group key alias, a measure alias, or an aggregate: `last_seen`, `first_seen`, `span_count`, `invocation_count`, `conversation_count`, `error_count`, `total_duration_ms` or a `total_*_tokens` sum; the default is the first measure, else `last_seen` descending. Span columns such as `started_at` are rejected for grouped queries.
        /// </param>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="offset">
        /// Default Value: 0
        /// </param>
        /// <param name="startedAfter"></param>
        /// <param name="startedBefore"></param>
        /// <param name="signalFilters"></param>
        /// <param name="insightFilters"></param>
        /// <param name="insightFilterScope">
        /// Match each Insights filter on any trace in the conversation or all filters on the queried trace. At trace scope, failures match the turns they are attributed to.<br/>
        /// Default Value: any_trace_in_conversation
        /// </param>
        /// <param name="tagFilter"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentSpansQueryReq(
            string projectId,
            global::Weave.Query? query,
            global::System.Collections.Generic.IList<global::Weave.AgentGroupByRef>? groupBy,
            global::System.Collections.Generic.IList<global::Weave.AgentSpanMeasureSpec>? measures,
            global::System.Collections.Generic.IList<global::Weave.AgentSpanGroupFilter>? groupFilters,
            global::System.Collections.Generic.IList<global::Weave.AgentSpanGroupDistributionSpec>? groupDistributions,
            global::System.Collections.Generic.IList<global::Weave.AgentSpanValueRef>? customAttrColumns,
            bool? includeDetails,
            bool? includeCosts,
            bool? includeMessagePreviews,
            global::System.Collections.Generic.IList<global::Weave.AgentSortBy>? sortBy,
            int? limit,
            int? offset,
            global::System.DateTime? startedAfter,
            global::System.DateTime? startedBefore,
            global::Weave.AgentSignalFilter? signalFilters,
            global::System.Collections.Generic.IList<global::Weave.AgentInsightFilter>? insightFilters,
            global::Weave.AgentSpansQueryReqInsightFilterScope? insightFilterScope,
            global::Weave.AgentConversationTagFilter? tagFilter)
        {
            this.ProjectId = projectId ?? throw new global::System.ArgumentNullException(nameof(projectId));
            this.Query = query;
            this.GroupBy = groupBy;
            this.Measures = measures;
            this.GroupFilters = groupFilters;
            this.GroupDistributions = groupDistributions;
            this.CustomAttrColumns = customAttrColumns;
            this.IncludeDetails = includeDetails;
            this.IncludeCosts = includeCosts;
            this.IncludeMessagePreviews = includeMessagePreviews;
            this.SortBy = sortBy;
            this.Limit = limit;
            this.Offset = offset;
            this.StartedAfter = startedAfter;
            this.StartedBefore = startedBefore;
            this.SignalFilters = signalFilters;
            this.InsightFilters = insightFilters;
            this.InsightFilterScope = insightFilterScope;
            this.TagFilter = tagFilter;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSpansQueryReq" /> class.
        /// </summary>
        public AgentSpansQueryReq()
        {
        }

    }
}