using HotelSysAPI.src.Data;
using HotelSysAPI.src.Models.Entities;
using HotelSysAPI.src.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace HotelSysAPI.src.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly HotelDbContext _context;

        public InventoryRepository(HotelDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Inventory> GetAll() => _context.Inventory.ToList();

        public Inventory? GetById(int id) => _context.Inventory.Find(id);

        public void Add(Inventory inventory)
        {
            _context.Inventory.Add(inventory);
        }

        public void Update(Inventory inventory)
        {
            _context.Inventory.Update(inventory);
        }

        public void Delete(Inventory inventory)
        {
            _context.Inventory.Remove(inventory);
        }

        public bool Exists(int id) => _context.Inventory.Any(i => i.InventoryId == id);

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}