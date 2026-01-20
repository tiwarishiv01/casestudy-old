using HotelSysAPI.src.Models.Entities;

namespace HotelSysAPI.src.Repositories.Interfaces
{
    public interface IUserRepository
    {
        User? GetByUserName(string userName);
        User? GetById(int id);
        void Add(User user);
        bool Exists(string userName);
        void Save();
    }
}