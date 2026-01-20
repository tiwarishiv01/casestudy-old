using HotelSysAPI.src.Models.Entities;
using System.Collections.Generic;

namespace HotelSysAPI.src.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        IEnumerable<Payment> GetAll();
        Payment? GetById(int id);
        void Add(Payment payment);
        void Update(Payment payment);
        void Delete(Payment payment);
        bool Exists(int id);
        void Save();
    }
}