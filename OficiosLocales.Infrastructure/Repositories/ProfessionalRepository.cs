using Microsoft.EntityFrameworkCore;
using OficiosLocales.Domain.Entities;
using OficiosLocales.Domain.Interfaces;
using OficiosLocales.Infrastructure.Contexts;

namespace OficiosLocales.Infrastructure.Repositories
{
    public class ProfessionalRepository : IProfessionalRepository
    {
        private readonly OficiosContext _context;

        public ProfessionalRepository(OficiosContext context)
        {
            _context = context;
        }

        public async Task<List<Professional>> GetAllAsync(string? name, int? cityId, string? specialty, int? tradeId, int pageNumber, int pageSize)
        {
            var query = _context.Professionals
                .Include(p => p.City)
                .Include(p => p.Trades)
                .Where(p => p.Active && !p.IsDeleted)
                .AsQueryable();

            if (!string.IsNullOrEmpty(name)) query = query.Where(p => p.FullName.Contains(name));
            if (cityId.HasValue) query = query.Where(p => p.CityId == cityId.Value);
            if (!string.IsNullOrEmpty(specialty)) query = query.Where(p => p.Specialty.Contains(specialty));
            if (tradeId.HasValue) query = query.Where(p => p.Trades.Any(t => t.Id == tradeId.Value));

            return await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<Professional?> GetByIdAsync(int id)
        {
            return await _context.Professionals
                .Include(p => p.City)
                .Include(p => p.Trades)
                .FirstOrDefaultAsync(p => p.Id == id && p.Active && !p.IsDeleted);
        }

        public async Task AddAsync(Professional professional, List<int> tradeIds)
        {
            var cityExists = await _context.Cities.AnyAsync(c => c.Id == professional.CityId);

            if (!cityExists)
            {
                throw new Exception($"La ciudad con ID {professional.CityId} no existe. Operación cancelada.");
            }

            if (tradeIds != null && tradeIds.Any())
            {
                foreach (var id in tradeIds)
                {
                    var trade = await _context.Trades.FindAsync(id);
                    if (trade != null) professional.Trades.Add(trade);
                }
            }

            await _context.Professionals.AddAsync(professional);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Professional professional, List<int> tradeIds)
        {
            var existing = await _context.Professionals
                .Include(p => p.Trades)
                .FirstOrDefaultAsync(p => p.Id == professional.Id);

            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(professional);

                existing.UpdatedAt = DateTime.Now;

                existing.Trades.Clear();
                if (tradeIds != null && tradeIds.Any())
                {
                    var newTrades = await _context.Trades.Where(t => tradeIds.Contains(t.Id)).ToListAsync();
                    foreach (var t in newTrades) existing.Trades.Add(t);
                }

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var p = await _context.Professionals.FindAsync(id);
            if (p != null)
            {
                p.Active = false;
                p.IsDeleted = true;
                p.DeletedAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Professional>> GetByTradeAsync(int tradeId)
        {
            return await _context.Professionals
                .Where(p => p.Trades.Any(t => t.Id == tradeId) && p.Active && !p.IsDeleted)
                .Include(p => p.City)
                .Include(p => p.Trades)
                .ToListAsync();
        }
    }
}