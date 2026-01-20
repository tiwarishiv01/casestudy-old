using HotelSysAPI.src.Data;
using HotelSysAPI.src.Models.Entities;
using HotelSysAPI.src.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace HotelSysAPI.src.Repositories
{
    public class RoomRepository : IRoomRepository
    {
        private readonly HotelDbContext _context;

        public RoomRepository(HotelDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Room> GetAll() => _context.Rooms.ToList();

        public Room? GetById(int id) => _context.Rooms.Find(id);

        public void Add(Room room)
        {
            _context.Rooms.Add(room);
        }

        public void Update(Room room)
        {
            _context.Rooms.Update(room);
        }

        public void Delete(Room room)
        {
            _context.Rooms.Remove(room);
        }

        public bool Exists(int id) => _context.Rooms.Any(r => r.RoomId == id);

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}