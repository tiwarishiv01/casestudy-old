using HotelSysAPI.src.Models.Entities;
using System.Collections.Generic;

namespace HotelSysAPI.src.Repositories.Interfaces
{
    public interface IRoomRepository
    {
        IEnumerable<Room> GetAll();
        Room? GetById(int id);
        void Add(Room room);
        void Update(Room room);
        void Delete(Room room);
        bool Exists(int id);
        void Save();
    }
}