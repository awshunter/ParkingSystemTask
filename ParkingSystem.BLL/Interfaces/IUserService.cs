using ParkingSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParkingSystem.BLL.Services
{
    public interface IUserService
    {

        Task<User?> LoginAsync(string username, string password);
        Task AddUserAsync(User user);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(Guid id);
    }
}
