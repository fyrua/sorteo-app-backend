using SorteoApp.Models.Dtos;
using SorteoApp.Models.Entities;

namespace SorteoApp.Services.Interfaces
{
    public interface IAdminService
    {
        Task<Admin?> GetByUsernameAsync(string username);
        Task<Admin> CreateAsync(AdminRegisterDto dto);
        Task<string?> AuthenticateAsync(AdminLoginDto dto);
    }
}
