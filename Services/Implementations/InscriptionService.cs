using Microsoft.EntityFrameworkCore;
using SorteoApp.Data;
using SorteoApp.Models.Entities;
using SorteoApp.Services.Interfaces;

namespace SorteoApp.Services
{
    public class InscriptionService : IInscriptionService
    {
        private readonly ApplicationDbContext _context;

        public InscriptionService(ApplicationDbContext context)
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
            inscription.RequestDate = DateTime.UtcNow;
            _context.Inscriptions.Add(inscription);
            await _context.SaveChangesAsync();
            return inscription;
        }

        public async Task<bool> UpdateAsync(int id, Inscription inscription)
        {
            var existing = await _context.Inscriptions.FindAsync(id);
            if (existing == null)
                return false;

            _context.Entry(existing).CurrentValues.SetValues(inscription);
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

        public async Task<bool> UpdateStatusAsync(int id, string newStatus)
        {
            var inscription = await _context.Inscriptions.FindAsync(id);
            if (inscription == null)
                return false;

            inscription.Status = newStatus;
            _context.Inscriptions.Update(inscription);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
