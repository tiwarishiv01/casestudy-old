using HotelSysAPI.src.Data;
using HotelSysAPI.src.Models.Entities;
using HotelSysAPI.src.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace HotelSysAPI.src.Repositories
{
    public class GuestRepository : IGuestRepository
    {
        private readonly HotelDbContext _context;

        public GuestRepository(HotelDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Guest> GetAll() => _context.Guests.ToList();

        public Guest? GetById(int id) => _context.Guests.Find(id);

        public void Add(Guest guest)
        {
            _context.Guests.Add(guest);
        }

        public void Update(Guest guest)
        {
            _context.Guests.Update(guest);
        }

        public void Delete(Guest guest)
        {
            _context.Guests.Remove(guest);
        }

        public bool Exists(int id) => _context.Guests.Any(g => g.GuestId == id);

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}