using System;
using System.Collections.Generic;
using System.Linq;
using Serilog.Events;
using Serilog.Formatting.Display;
using Serilog.Parsing;
using Soenneker.Serilog.Sinks.Browser.Blazor.Renderers;
using Soenneker.Serilog.Sinks.Browser.Blazor.Renderers.Base;

namespace Soenneker.Serilog.Sinks.Browser.Blazor;

internal sealed class OutputFormatter
{
    [ThreadStatic]
    private static List<object?>? _threadOutput;

    private readonly BaseRenderer[] _renderers;

    internal OutputFormatter(string outputTemplate, IFormatProvider? formatProvider)
    {
        MessageTemplate template = new MessageTemplateParser().Parse(outputTemplate);
        MessageTemplateToken[] tokens = template.Tokens as MessageTemplateToken[] ?? template.Tokens.ToArray();
        _renderers = new BaseRenderer[tokens.Length];

        for (int i = 0; i < tokens.Length; i++)
        {
            _renderers[i] = tokens[i] switch
            {
                TextToken text => new TextRenderer(text.Text),
                PropertyToken property => CreateRenderer(property, formatProvider, template),
                _ => throw new InvalidOperationException($"Unsupported token type: {tokens[i].GetType().Name}")
            };
        }
    }

    private static BaseRenderer CreateRenderer(PropertyToken token, IFormatProvider? formatProvider, MessageTemplate template)
    {
        return token.PropertyName switch
        {
            OutputProperties.LevelPropertyName => new LevelRenderer(token),
            OutputProperties.NewLinePropertyName => new NewLineRenderer(token.Alignment),
            OutputProperties.ExceptionPropertyName => new ExceptionRenderer(),
            OutputProperties.MessagePropertyName => new MessageTemplateRenderer(),
            OutputProperties.TimestampPropertyName => new TimestampRenderer(token, formatProvider),
            OutputProperties.PropertiesPropertyName => new PropertiesRenderer(token, template),
            _ => new EventRenderer(token, formatProvider)
        };
    }

    internal object?[] Format(LogEvent logEvent)
    {
        // A renderer can log recursively. Only idle buffers are available to nested calls.
        List<object?> output = _threadOutput ?? new List<object?>(_renderers.Length * 2);
        _threadOutput = null;
        try
        {
            foreach (BaseRenderer renderer in _renderers)
                renderer.Render(logEvent, output);

            return output.ToArray();
        }
        finally
        {
            if (output.Capacity <= 4096)
            {
                output.Clear();
                _threadOutput = output;
            }
        }
    }
}
