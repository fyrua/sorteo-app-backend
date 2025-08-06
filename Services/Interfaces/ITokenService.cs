using SorteoApp.Models.Entities;

namespace SorteoApp.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(Admin admin);
    }
}
