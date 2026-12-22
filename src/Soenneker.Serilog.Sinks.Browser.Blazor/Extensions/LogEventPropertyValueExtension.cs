using System;
using System.Collections.Generic;
using Serilog.Events;
using Soenneker.Utils.ReusableStringWriter;
using Soenneker.Serilog.Sinks.Browser.Blazor.Internal;

namespace Soenneker.Serilog.Sinks.Browser.Blazor.Extensions;

internal static class LogEventPropertyValueExtension
{
	internal static object? ToInteropValue(this LogEventPropertyValue value, string? format = null)
	{
		switch (value)
		{
			case ScalarValue sv when format is null:
				return sv.Value;

			case ScalarValue sv:
				ReusableStringWriter sw = ReusableStringWriterCache.Get();
				try
				{
					sv.Render(sw, format);
					return sw.Finish();
				}
				finally
				{
					ReusableStringWriterCache.Return(sw);
				}

			case SequenceValue sqv:
				IReadOnlyList<LogEventPropertyValue> elements = sqv.Elements;
				if (elements.Count == 0)
					return Array.Empty<object?>();

				var array = new object?[elements.Count];

				for (var i = 0; i < array.Length; i++)
				{
					array[i] = elements[i].ToInteropValue();
				}
				return array;

			case StructureValue st:
				var dict = new Dictionary<string, object?>(st.Properties.Count);

				for (int i = 0; i < st.Properties.Count; i++)
				{
					LogEventProperty kv = st.Properties[i];
					dict[kv.Name] = kv.Value.ToInteropValue();
				}
				return dict;

			case DictionaryValue dv:
				var resultDict = new Dictionary<object, object?>(dv.Elements.Count);

				if (dv.Elements is Dictionary<ScalarValue, LogEventPropertyValue> entries)
				{
					foreach (var entry in entries)
						resultDict[entry.Key.Value!] = entry.Value.ToInteropValue();
				}
				else
				{
					foreach (var entry in dv.Elements)
						resultDict[entry.Key.Value!] = entry.Value.ToInteropValue();
				}

				return resultDict;

			default:
				return value;
		}
	}
}
