using SorteoApp.Models.Entities;

public interface IInscriptionRepository
{
    Task<IEnumerable<Inscription>> GetAllAsync();
    Task<Inscription?> GetByIdAsync(int id);
    Task AddAsync(Inscription inscription);
    Task UpdateAsync(Inscription inscription);
    Task DeleteAsync(Inscription inscription);
    Task<bool> ExistsAsync(int id);

    Task<bool> UpdateStatusAsync(int id, string newStatus);

}
