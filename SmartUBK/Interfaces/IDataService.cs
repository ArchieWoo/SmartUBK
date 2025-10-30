using System.Collections.Generic;
using SmartUBK.Models;

namespace SmartUBK.Interfaces
{
    public interface IDataService
    {
        bool HasData { get; }
        string StatusMessage { get; }
        
        IEnumerable<UBKItemModel> GetAll();
        void SaveAll(IEnumerable<UBKItemModel> items);
        void Add(UBKItemModel item);
        void Remove(UBKItemModel item);
        
        /// <summary>
        /// Reload data from JSON file
        /// </summary>
        void ReloadData();
    }
}