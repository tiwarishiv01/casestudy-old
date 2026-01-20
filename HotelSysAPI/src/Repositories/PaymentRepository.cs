using HotelSysAPI.src.Data;
using HotelSysAPI.src.Models.Entities;
using HotelSysAPI.src.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace HotelSysAPI.src.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly HotelDbContext _context;

        public PaymentRepository(HotelDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Payment> GetAll() => _context.Payments.ToList();

        public Payment? GetById(int id) => _context.Payments.Find(id);

        public void Add(Payment payment)
        {
            _context.Payments.Add(payment);
        }

        public void Update(Payment payment)
        {
            _context.Payments.Update(payment);
        }

        public void Delete(Payment payment)
        {
            _context.Payments.Remove(payment);
        }

        public bool Exists(int id) => _context.Payments.Any(p => p.PaymentId == id);

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}