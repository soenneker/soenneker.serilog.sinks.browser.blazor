using System.Collections.Generic;
using Serilog.Events;
using Soenneker.Serilog.Sinks.Browser.Blazor.Renderers.Base;

namespace Soenneker.Serilog.Sinks.Browser.Blazor.Renderers;

internal sealed class ExceptionRenderer : BaseRenderer
{
    internal override void Render(LogEvent logEvent, List<object?> output)
    {
        if (logEvent.Exception is not null)
            output.Add(logEvent.Exception.ToString());
    }
}