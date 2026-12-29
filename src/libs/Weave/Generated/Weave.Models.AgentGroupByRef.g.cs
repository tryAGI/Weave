
#nullable enable

namespace Weave
{
    /// <summary>
    /// Reference to a field or map-key that spans should be grouped by.<br/>
    /// `source="field"` targets a semantic span field (`agent.name`) or direct<br/>
    /// span column (`agent_name`), allowlisted server-side. `source="column"` is<br/>
    /// accepted for existing callers.<br/>
    /// The other sources target keys inside the typed custom attribute Map columns,<br/>
    /// which accept arbitrary user-defined keys.
    /// </summary>
    public sealed partial class AgentGroupByRef
    {
        /// <summary>
        /// Default Value: field
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Weave.JsonConverters.AgentGroupByRefSourceJsonConverter))]
        public global::Weave.AgentGroupByRefSource? Source { get; set; }

        /// <summary>
        /// Field or map key to group by. For `source="field"` (or `"column"`), allowed span columns: agent_id, agent_name, agent_version, conversation_id, error_type, eval_evaluation_name, eval_example_id, eval_kind, eval_predict_and_score_call_id, eval_row_digest, eval_run_id, eval_trial_index, main_agent_id, main_agent_name, operation_name, parent_call_id, parent_call_trace_id, provider_name, request_model, response_model, span_id, span_kind, span_name, status_code, tool_call_id, tool_name, tool_type, trace_id, user_email, user_id, wb_run_id, wb_user_id, workflow_name. Dotted semantic-convention aliases that resolve to one of those columns (e.g. `agent.name`, `operation.name`) are also accepted. For `custom_attrs_*` sources, any user-defined custom attribute key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alias")]
        public string? Alias { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentGroupByRef" /> class.
        /// </summary>
        /// <param name="key">
        /// Field or map key to group by. For `source="field"` (or `"column"`), allowed span columns: agent_id, agent_name, agent_version, conversation_id, error_type, eval_evaluation_name, eval_example_id, eval_kind, eval_predict_and_score_call_id, eval_row_digest, eval_run_id, eval_trial_index, main_agent_id, main_agent_name, operation_name, parent_call_id, parent_call_trace_id, provider_name, request_model, response_model, span_id, span_kind, span_name, status_code, tool_call_id, tool_name, tool_type, trace_id, user_email, user_id, wb_run_id, wb_user_id, workflow_name. Dotted semantic-convention aliases that resolve to one of those columns (e.g. `agent.name`, `operation.name`) are also accepted. For `custom_attrs_*` sources, any user-defined custom attribute key.
        /// </param>
        /// <param name="source">
        /// Default Value: field
        /// </param>
        /// <param name="alias"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentGroupByRef(
            string key,
            global::Weave.AgentGroupByRefSource? source,
            string? alias)
        {
            this.Source = source;
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Alias = alias;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentGroupByRef" /> class.
        /// </summary>
        public AgentGroupByRef()
        {
        }

    }
}