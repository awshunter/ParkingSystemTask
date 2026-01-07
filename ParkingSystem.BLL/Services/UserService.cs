using ParkingSystem.DAL.Models;
using ParkingSystem.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ParkingSystem.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IRepository<User> _userRepo;

        public UserService(IRepository<User> userRepo)
        {
            _userRepo = userRepo;
        }

        // تسجيل دخول
        public async Task<User?> LoginAsync(string username, string password)
        {
            // FindAsync ترجع IEnumerable<User>
            var users = await _userRepo.FindAsync(u => u.Name == username && u.Password == password);

            // نأخذ المستخدم الأول أو null
            var user = users.FirstOrDefault();

            return user;
        }

        // إضافة مستخدم جديد
        public async Task AddUserAsync(User user)
        {
            user.Id = Guid.NewGuid(); // تأكد من وجود Id
            await _userRepo.AddAsync(user);
        }

        // جلب كل المستخدمين
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepo.GetAllAsync();
        }

        // جلب مستخدم حسب Id
        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            return await _userRepo.GetByIdAsync(id);
        }
    }
}
