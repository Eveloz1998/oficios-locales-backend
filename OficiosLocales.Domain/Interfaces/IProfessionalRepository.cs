using OficiosLocales.Domain.Entities;

namespace OficiosLocales.Domain.Interfaces
{
    public interface IProfessionalRepository
    {
        Task<List<Professional>> GetAllAsync(
            string? name = null,
            int? cityId = null,
            string? specialty = null,
            int? tradeId = null,
            int pageNumber = 1,
            int pageSize = 10
        );
        Task<Professional?> GetByIdAsync(int id);
        Task<List<Professional>> GetByTradeAsync(int tradeId);
        Task AddAsync(Professional professional, List<int> tradeIds);
        Task UpdateAsync(Professional professional, List<int> tradeIds);
        Task DeleteAsync(int id);
    }
}