using HotelSysAPI.src.Models.Entities;
using System.Collections.Generic;

namespace HotelSysAPI.src.Repositories.Interfaces
{
    public interface IStaffRepository
    {
        IEnumerable<Staff> GetAll();
        Staff? GetById(int id);
        void Add(Staff staff);
        void Update(Staff staff);
        void Delete(Staff staff);
        bool Exists(int id);
        void Save();
    }
}