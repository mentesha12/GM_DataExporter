using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GM_DataExporter.Interfaces
{
    public interface IDataWriter<T>
    {
        void Write(string path, List<T> data);
    }
}
