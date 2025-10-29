using System.Collections.Generic;
using SmartUBK.Models;
using SmartUBK.Services;

namespace SmartUBK.Services
{
    public interface ICsvService
    {
        IEnumerable<UBKItemModel> ParseCsv(string csvContent, CsvMapping? mapping = null);
    }
}