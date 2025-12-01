using System.Threading.Tasks;
using LoanManagement.Models;
using LoanManagement.DTOs;

namespace LoanManagement.Repository.Interfaces
{
    public interface IUserRepository
    {
        Task<User> Authenticate(string email, string password);
        Task<User> GetById(int id);
        Task<User> GetByEmail(string email);
        Task<User> CreateUser(User user, string password);
        Task UpdateUser(User user);
        Task ChangePassword(int userId, string newPassword);
        Task<bool> UserExists(string email);
    }
}