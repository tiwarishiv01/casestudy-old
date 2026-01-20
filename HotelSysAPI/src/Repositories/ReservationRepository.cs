using HotelSysAPI.src.Data;
using HotelSysAPI.src.Models.Entities;
using HotelSysAPI.src.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace HotelSysAPI.src.Repositories
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly HotelDbContext _context;

        public ReservationRepository(HotelDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Reservation> GetAll() => _context.Reservations.ToList();

        public Reservation? GetById(int id) => _context.Reservations.Find(id);

        public void Add(Reservation reservation)
        {
            _context.Reservations.Add(reservation);
        }

        public void Update(Reservation reservation)
        {
            _context.Reservations.Update(reservation);
        }

        public void Delete(Reservation reservation)
        {
            _context.Reservations.Remove(reservation);
        }

        public bool Exists(int id) => _context.Reservations.Any(r => r.ReservationId == id);

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}