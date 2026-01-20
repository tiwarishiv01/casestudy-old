using HotelSysAPI.src.Models.Entities;
using System.Collections.Generic;

namespace HotelSysAPI.src.Repositories.Interfaces
{
    public interface IInventoryRepository
    {
        IEnumerable<Inventory> GetAll();
        Inventory? GetById(int id);
        void Add(Inventory inventory);
        void Update(Inventory inventory);
        void Delete(Inventory inventory);
        bool Exists(int id);
        void Save();
    }
}