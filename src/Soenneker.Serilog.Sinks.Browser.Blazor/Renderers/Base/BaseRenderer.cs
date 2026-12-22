using System.Collections.Generic;
using Serilog.Events;

namespace Soenneker.Serilog.Sinks.Browser.Blazor.Renderers.Base;

internal abstract class BaseRenderer
{
    internal abstract void Render(LogEvent logEvent, List<object?> output);
}