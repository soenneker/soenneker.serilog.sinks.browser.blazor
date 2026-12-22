using System.Collections.Generic;
using System;
using System.IO;
using Serilog.Events;
using Serilog.Parsing;
using Soenneker.Serilog.Sinks.Browser.Blazor.Extensions;
using Soenneker.Serilog.Sinks.Browser.Blazor.Renderers.Base;
using Soenneker.Utils.ReusableStringWriter;
using Soenneker.Serilog.Sinks.Browser.Blazor.Internal;

namespace Soenneker.Serilog.Sinks.Browser.Blazor.Renderers;

internal sealed class EventRenderer : BaseRenderer
{
    private readonly PropertyToken _token;
    private string? _padding;
    private readonly IFormatProvider? _formatProvider;

    public EventRenderer(PropertyToken token, IFormatProvider? formatProvider)
    {
        _token = token;
        _formatProvider = formatProvider;
    }

    internal override void Render(LogEvent logEvent, List<object?> output)
    {
        // If the property is missing, render nothing (but respect alignment if present).
        if (!logEvent.Properties.TryGetValue(_token.PropertyName, out LogEventPropertyValue? propertyValue))
        {
            if (_token.Alignment is not null)
            {
                int width = _token.Alignment.Value.Width;
                output.Add(width <= 256 ? _padding ??= new string(' ', width) : new string(' ', width));
            }
            return;
        }

        string result;

        // Handle string values with custom casing
        if (propertyValue is ScalarValue {Value: string literalString})
        {
            result = literalString.Format(_token.Format);
        }
        else
        {
            ReusableStringWriter writer = ReusableStringWriterCache.Get();
            try
            {
                propertyValue.Render(writer, _token.Format, _formatProvider);
                result = writer.Finish();
            }
            finally
            {
                ReusableStringWriterCache.Return(writer);
            }
        }

        // Apply alignment efficiently
        if (_token.Alignment is not null && result.Length < _token.Alignment.Value.Width)
            result = result.PadLeft(_token.Alignment.Value.Width);

        output.Add(result);
    }
}
