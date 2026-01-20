using HotelSysAPI.src.Data;
using HotelSysAPI.src.Models.Entities;
using HotelSysAPI.src.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace HotelSysAPI.src.Repositories
{
    public class StaffRepository : IStaffRepository
    {
        private readonly HotelDbContext _context;

        public StaffRepository(HotelDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Staff> GetAll() => _context.Staff.ToList();

        public Staff? GetById(int id) => _context.Staff.Find(id);

        public void Add(Staff staff)
        {
            _context.Staff.Add(staff);
        }

        public void Update(Staff staff)
        {
            _context.Staff.Update(staff);
        }

        public void Delete(Staff staff)
        {
            _context.Staff.Remove(staff);
        }

        public bool Exists(int id) => _context.Staff.Any(s => s.StaffId == id);

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}