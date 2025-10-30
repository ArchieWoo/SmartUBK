using System.Collections.Generic;
using SmartUBK.Models;
using SmartUBK.Services;

namespace SmartUBK.Interfaces
{
    public interface ICsvService
    {
        IEnumerable<UBKItemModel> ParseCsv(string csvContent, CsvMapping? mapping = null);
    }
}