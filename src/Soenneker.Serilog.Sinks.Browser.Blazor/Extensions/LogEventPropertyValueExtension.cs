using System.IO;
using System.Collections.Generic;
using System.Text;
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
				var array = new object?[sqv.Elements.Count];

				for (var i = 0; i < sqv.Elements.Count; i++)
				{
					array[i] = sqv.Elements[i].ToInteropValue();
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

				foreach (KeyValuePair<ScalarValue, LogEventPropertyValue> kv in dv.Elements)
				{
					resultDict[kv.Key.ToInteropValue()!] = kv.Value.ToInteropValue();
				}

				return resultDict;

			default:
				return value;
		}
	}
}
