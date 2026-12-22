using System.Runtime.CompilerServices;
using System.Collections.Generic;
using Serilog.Events;
using Serilog.Parsing;
using Soenneker.Serilog.Sinks.Browser.Blazor.Extensions;
using Soenneker.Serilog.Sinks.Browser.Blazor.Renderers.Base;

namespace Soenneker.Serilog.Sinks.Browser.Blazor.Renderers;

internal sealed class PropertiesRenderer : BaseRenderer
{
    private static readonly ConditionalWeakTable<MessageTemplate, HashSet<string>> _messageProperties = new();
    private readonly PropertyToken _token;
    private readonly HashSet<string> _templatePropertyNames;

    internal PropertiesRenderer(PropertyToken token, MessageTemplate outputTemplate)
    {
        _token = token;

        // Precompute property names in the template for fast lookup
        _templatePropertyNames = GetTemplatePropertyNames(outputTemplate);
    }

    internal override void Render(LogEvent logEvent, List<object?> output)
    {
        if (logEvent.Properties.Count == 0)
            return;

        // Literal messages have no property names to cache or exclude.
        HashSet<string>? messageTemplateProperties = null;
        MessageTemplate template = logEvent.MessageTemplate;
        bool literal = template.Tokens is MessageTemplateToken[] tokens && tokens is [] or [TextToken];
        if (!literal &&
            !_messageProperties.TryGetValue(template, out messageTemplateProperties))
            messageTemplateProperties = _messageProperties.GetValue(template, GetTemplatePropertyNames);

        if (logEvent.Properties is Dictionary<string, LogEventPropertyValue> properties)
        {
            foreach (var property in properties)
                RenderProperty(property);
            return;
        }

        foreach (var property in logEvent.Properties)
            RenderProperty(property);

        void RenderProperty(KeyValuePair<string, LogEventPropertyValue> property)
        {
            if (messageTemplateProperties?.Contains(property.Key) != true && !_templatePropertyNames.Contains(property.Key))
                output.Add(property.Value.ToInteropValue(_token.Format));
        }
    }

    private static HashSet<string> GetTemplatePropertyNames(MessageTemplate template)
    {
        var propertyNames = new HashSet<string>();

        if (template.Tokens is MessageTemplateToken[] tokens)
        {
            foreach (MessageTemplateToken token in tokens)
                if (token is PropertyToken property)
                    propertyNames.Add(property.PropertyName);
        }
        else
        {
            foreach (MessageTemplateToken token in template.Tokens)
                if (token is PropertyToken property)
                    propertyNames.Add(property.PropertyName);
        }

        return propertyNames;
    }
}
