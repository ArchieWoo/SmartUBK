using System.Collections.Generic;

namespace SmartUBK.Services
{
    public class CsvMapping
    {
        // Map property name to column index (0-based)
        public Dictionary<string, int> ColumnIndex { get; } = new Dictionary<string, int>();
    }
}