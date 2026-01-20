using HotelSysAPI.src.Models.Entities;
using System.Collections.Generic;

namespace HotelSysAPI.src.Repositories.Interfaces
{
    public interface IGuestRepository
    {
        IEnumerable<Guest> GetAll();
        Guest? GetById(int id);
        void Add(Guest guest);
        void Update(Guest guest);
        void Delete(Guest guest);
        bool Exists(int id);
        void Save();
    }
}