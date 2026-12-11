
#nullable enable

namespace Weave
{
    /// <summary>
    /// Match each Insights filter on any trace in the conversation or all filters on the queried trace. At trace scope, failures match the turns they are attributed to.<br/>
    /// Default Value: any_trace_in_conversation
    /// </summary>
    public enum AgentSpansQueryReqInsightFilterScope
    {
        /// <summary>
        ///
        /// </summary>
        AnyTraceInConversation,
        /// <summary>
        ///
        /// </summary>
        Trace,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentSpansQueryReqInsightFilterScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentSpansQueryReqInsightFilterScope value)
        {
            return value switch
            {
                AgentSpansQueryReqInsightFilterScope.AnyTraceInConversation => "any_trace_in_conversation",
                AgentSpansQueryReqInsightFilterScope.Trace => "trace",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentSpansQueryReqInsightFilterScope? ToEnum(string value)
        {
            return value switch
            {
                "any_trace_in_conversation" => AgentSpansQueryReqInsightFilterScope.AnyTraceInConversation,
                "trace" => AgentSpansQueryReqInsightFilterScope.Trace,
                _ => null,
            };
        }
    }
}