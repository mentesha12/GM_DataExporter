using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GM_DataExporter.Interfaces;

namespace GM_DataExporter.DataWriter;

public class TsvDataWriter<T> : IDataWriter<T>
{
    public void Write(string path, List<T> data)
    {
        using var writer = new StreamWriter(path);

        foreach (var item in data)
        {
            var properties = typeof(T).GetProperties();
            var values = properties.Select(p => p.GetValue(item)?.ToString());

            var line = string.Join("\t", values);
            writer.WriteLine(line);
        }
    }
}
