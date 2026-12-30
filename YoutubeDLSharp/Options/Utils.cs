using System;
using System.Globalization;
using System.Linq;

namespace YoutubeDLSharp.Options
{
    internal static class Utils
    {
        internal static T OptionValueFromString<T>(string stringValue)
        {
            if (typeof(T) == typeof(bool))
            {
                return (T)(object)true;
            }
            else if (typeof(T) == typeof(DateTime))
            {
                return (T)(object)DateTime.ParseExact(stringValue, "yyyyMMdd", null);
            }
            else if (typeof(T) == typeof(StringVals))
            {
                return (T)(object)new StringVals(stringValue.Split().Select(v => v.Trim('"')).ToArray());
            }
            else
            {
                // Not TypeDescriptor: it finds converters by reflection, which trimming removes.
                Type type = Nullable.GetUnderlyingType(typeof(T));
                if (type != null && stringValue.Length == 0)
                    return default(T);
                type = type ?? typeof(T);
                if (type.IsEnum)
                    return (T)Enum.Parse(type, stringValue, true);
                return (T)Convert.ChangeType(stringValue, type, CultureInfo.CurrentCulture);
            }
        }

        internal static string OptionValueToString<T>(T value)
        {
            string val;
            if (value is bool)
                val = String.Empty;
            else if (value is Enum)
                val = $" \"{value.ToString().ToLower()}\"";
            else if (value is DateTime dateTime)
                val = $" {dateTime.ToString("yyyyMMdd")}";
            else if (value is StringVals)
                val = $" {value}";
            else if (value is string)
                val = $" \"{value}\"";
            else val = " " + value;
            return val;
        }
    }
}
