using System.Collections.Generic;
using SmartUBK.Models;

namespace SmartUBK.Interfaces
{
    public interface IJsonService
    {
        void SaveToJson(string filePath, IEnumerable<UBKItemModel> items);
        IEnumerable<UBKItemModel> LoadFromJson(string filePath);
    }
}