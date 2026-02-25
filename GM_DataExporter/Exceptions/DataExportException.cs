using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GM_DataExporter.Exceptions;

public class DataExportException : Exception
{
    public DataExportException(string message) : base(message) { }
}
