using System.Collections.Generic;
using System;
using Serilog.Events;
using Serilog.Parsing;
using Soenneker.Serilog.Sinks.Browser.Blazor.Extensions;
using Soenneker.Serilog.Sinks.Browser.Blazor.Renderers.Base;

namespace Soenneker.Serilog.Sinks.Browser.Blazor.Renderers;

internal sealed class MessageTemplateRenderer : BaseRenderer
{
    internal override void Render(LogEvent logEvent, List<object?> output)
    {
        if (logEvent.MessageTemplate.Tokens is MessageTemplateToken[] tokens)
        {
            foreach (MessageTemplateToken token in tokens)
                RenderToken(token, logEvent, output);

            return;
        }

        foreach (MessageTemplateToken token in logEvent.MessageTemplate.Tokens)
            RenderToken(token, logEvent, output);
    }

    private static void RenderToken(MessageTemplateToken token, LogEvent logEvent, List<object?> output)
    {
        switch (token)
        {
            case TextToken tt:
                output.Add(tt.Text);
                break;
            case PropertyToken pt:
                if (logEvent.Properties.TryGetValue(pt.PropertyName, out LogEventPropertyValue? propertyValue))
                    output.Add(propertyValue.ToInteropValue());
                break;
            default:
                throw new InvalidOperationException();
        }
    }
}
