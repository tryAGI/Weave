#nullable enable

namespace Weave
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Genai Spans Query<br/>
        /// Query agent spans, either as raw rows or grouped aggregates.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Weave.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Weave.AgentSpansQueryRes> GenaiSpansQueryAgentsSpansQueryPostAsync(

            global::Weave.AgentSpansQueryReq request,
            global::Weave.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Genai Spans Query<br/>
        /// Query agent spans, either as raw rows or grouped aggregates.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Weave.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Weave.AutoSDKHttpResponse<global::Weave.AgentSpansQueryRes>> GenaiSpansQueryAgentsSpansQueryPostAsResponseAsync(

            global::Weave.AgentSpansQueryReq request,
            global::Weave.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Genai Spans Query<br/>
        /// Query agent spans, either as raw rows or grouped aggregates.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Weave.AgentSpansQueryRes> GenaiSpansQueryAgentsSpansQueryPostAsync(
            string projectId,
            global::Weave.Query? query = default,
            global::System.Collections.Generic.IList<global::Weave.AgentGroupByRef>? groupBy = default,
            global::System.Collections.Generic.IList<global::Weave.AgentSpanMeasureSpec>? measures = default,
            global::System.Collections.Generic.IList<global::Weave.AgentSpanGroupFilter>? groupFilters = default,
            global::System.Collections.Generic.IList<global::Weave.AgentSpanGroupDistributionSpec>? groupDistributions = default,
            global::System.Collections.Generic.IList<global::Weave.AgentSpanValueRef>? customAttrColumns = default,
            bool? includeDetails = default,
            bool? includeCosts = default,
            bool? includeMessagePreviews = default,
            global::System.Collections.Generic.IList<global::Weave.AgentSortBy>? sortBy = default,
            int? limit = default,
            int? offset = default,
            global::System.DateTime? startedAfter = default,
            global::System.DateTime? startedBefore = default,
            global::Weave.AgentSignalFilter? signalFilters = default,
            global::System.Collections.Generic.IList<global::Weave.AgentInsightFilter>? insightFilters = default,
            global::Weave.AgentSpansQueryReqInsightFilterScope? insightFilterScope = default,
            global::Weave.AgentConversationTagFilter? tagFilter = default,
            global::Weave.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}