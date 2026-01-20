using HotelSysAPI.src.Models.Entities;
using System.Collections.Generic;

namespace HotelSysAPI.src.Repositories.Interfaces
{
    public interface IBillRepository
    {
        IEnumerable<Bill> GetAll();
        Bill? GetById(int id);
        void Add(Bill bill);
        void Update(Bill bill);
        void Delete(Bill bill);
        bool Exists(int id);
        void Save();
    }
}