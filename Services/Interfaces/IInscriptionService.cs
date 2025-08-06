using SorteoApp.Models.Entities;

namespace SorteoApp.Services.Interfaces
{
    public interface IInscriptionService
    {
        Task<IEnumerable<Inscription>> GetAllAsync();
        Task<Inscription?> GetByIdAsync(int id);
        Task<Inscription> CreateAsync(Inscription inscription);
        Task<bool> UpdateAsync(int id, Inscription inscription);
        Task<bool> DeleteAsync(int id);

        Task<bool> UpdateStatusAsync(int id, string newStatus);

    }
}
