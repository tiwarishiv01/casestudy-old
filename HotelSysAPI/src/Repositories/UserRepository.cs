using HotelSysAPI.src.Data;
using HotelSysAPI.src.Models.Entities;
using HotelSysAPI.src.Repositories.Interfaces;
using System.Linq;

namespace HotelSysAPI.src.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly HotelDbContext _context;

        public UserRepository(HotelDbContext context)
        {
            _context = context;
        }

        public User? GetByUserName(string userName)
            => _context.Users.FirstOrDefault(u => u.UserName == userName);

        public User? GetById(int id)
            => _context.Users.Find(id);

        public void Add(User user)
        {
            _context.Users.Add(user);
        }

        public bool Exists(string userName)
            => _context.Users.Any(u => u.UserName == userName);

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}