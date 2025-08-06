using Microsoft.EntityFrameworkCore;
using SorteoApp.Data;
using SorteoApp.Models.Entities;
using SorteoApp.Services.Interfaces;

namespace SorteoApp.Services
{
    public class InscriptionRepository : IInscriptionRepository
    {
        private readonly ApplicationDbContext _context;

        public InscriptionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Inscription>> GetAllAsync()
        {
            return await _context.Inscriptions.ToListAsync();
        }

        public async Task<Inscription?> GetByIdAsync(int id)
        {
            return await _context.Inscriptions.FindAsync(id);
        }

        public async Task<Inscription> CreateAsync(Inscription inscription)
        {
            _context.Inscriptions.Add(inscription);
            await _context.SaveChangesAsync();
            return inscription;
        }

        public async Task<bool> UpdateAsync(int id, Inscription updated)
        {
            var existing = await _context.Inscriptions.FindAsync(id);
            if (existing == null)
                return false;

            existing.DocumentType = updated.DocumentType;
            existing.DocumentNumber = updated.DocumentNumber;
            existing.FirstName = updated.FirstName;
            existing.LastName = updated.LastName;
            existing.BirthDate = updated.BirthDate;
            existing.Address = updated.Address;
            existing.Phone = updated.Phone;
            existing.Email = updated.Email;
            existing.Status = updated.Status;
            existing.DocumentPath = updated.DocumentPath;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateStatusAsync(int id, string newStatus)
        {
            var inscription = await _context.Inscriptions.FindAsync(id);
            if (inscription == null)
                return false;

            inscription.Status = newStatus;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var inscription = await _context.Inscriptions.FindAsync(id);
            if (inscription == null)
                return false;

            _context.Inscriptions.Remove(inscription);
            await _context.SaveChangesAsync();
            return true;
        }

        public Task AddAsync(Inscription inscription)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(Inscription inscription)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(Inscription inscription)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExistsAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
