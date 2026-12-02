using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace Bo
{
    static internal class Tools
    {
        public static string ToStringProperty<T>(this T item)
        {
            if (item is null)
                return "null";

            string result = "";
            foreach (var prop in item.GetType().GetProperties())
            {
                var value = prop.GetValue(item);

                if (value is IEnumerable collection && value is not string)
                {
                    result += $"{prop.Name}:\n";

                    foreach (var element in collection)
                    {
                        result += $"  - {element}\n";
                    }
                }
                else
                {
                    result += $"{prop.Name}: {value}\n";
                }
            }

            return result;
        }
    }
    }
}
