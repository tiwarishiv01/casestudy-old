using HotelSysAPI.src.Data;
using HotelSysAPI.src.Models.Entities;
using HotelSysAPI.src.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace HotelSysAPI.src.Repositories
{
    public class BillRepository : IBillRepository
    {
        private readonly HotelDbContext _context;

        public BillRepository(HotelDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Bill> GetAll() => _context.Bills.ToList();

        public Bill? GetById(int id) => _context.Bills.Find(id);

        public void Add(Bill bill)
        {
            _context.Bills.Add(bill);
        }

        public void Update(Bill bill)
        {
            _context.Bills.Update(bill);
        }

        public void Delete(Bill bill)
        {
            _context.Bills.Remove(bill);
        }

        public bool Exists(int id) => _context.Bills.Any(b => b.BillId == id);

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}