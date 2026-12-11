
#nullable enable

namespace Weave
{
    /// <summary>
    /// Match tags on any trace in the conversation or on the queried trace.<br/>
    /// Default Value: any_trace_in_conversation
    /// </summary>
    public enum AgentConversationTagFilterScope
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
    public static class AgentConversationTagFilterScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentConversationTagFilterScope value)
        {
            return value switch
            {
                AgentConversationTagFilterScope.AnyTraceInConversation => "any_trace_in_conversation",
                AgentConversationTagFilterScope.Trace => "trace",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentConversationTagFilterScope? ToEnum(string value)
        {
            return value switch
            {
                "any_trace_in_conversation" => AgentConversationTagFilterScope.AnyTraceInConversation,
                "trace" => AgentConversationTagFilterScope.Trace,
                _ => null,
            };
        }
    }
}