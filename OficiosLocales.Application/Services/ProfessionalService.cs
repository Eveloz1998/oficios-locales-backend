using OficiosLocales.Application.DTOs.Professional;
using OficiosLocales.Application.Interfaces;
using OficiosLocales.Application.Wrappers;
using OficiosLocales.Domain.Entities;
using OficiosLocales.Domain.Interfaces;

namespace OficiosLocales.Application.Services
{
    public class ProfessionalService : IProfessionalService
    {
        private readonly IProfessionalRepository _repository;

        public ProfessionalService(IProfessionalRepository repository)
        {
            _repository = repository;
        }

        public async Task<Response<List<ProfessionalResponseDto>>> GetAllProfessionalsAsync(ProfessionalFilterDto filters)
        {
            var result = await _repository.GetAllAsync(filters.Name, filters.CityId, filters.Specialty, filters.TradeId, filters.PageNumber, filters.PageSize);
            var dtos = result.Select(MapToDto).ToList();
            return new Response<List<ProfessionalResponseDto>>(dtos);
        }

        public async Task<Response<ProfessionalResponseDto>> GetProfessionalByIdAsync(int id)
        {
            var p = await _repository.GetByIdAsync(id);
            if (p == null) return new Response<ProfessionalResponseDto>("Professional not found.");

            return new Response<ProfessionalResponseDto>(MapToDto(p));
        }

        public async Task<Response<int>> CreateProfessionalAsync(CreateProfessionalDto dto)
        {
            var p = new Professional
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Specialty = dto.Specialty,
                ExperienceYears = dto.ExperienceYears,
                IsAvailable = dto.IsAvailable,
                CityId = dto.CityId
            };

            await _repository.AddAsync(p, dto.TradeIds);
            return new Response<int>(p.Id, "Professional created successfully.");
        }

        public async Task<Response<bool>> UpdateProfessionalAsync(int id, CreateProfessionalDto dto)
        {
            var p = new Professional
            {
                Id = id,
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Specialty = dto.Specialty,
                ExperienceYears = dto.ExperienceYears,
                IsAvailable = dto.IsAvailable,
                CityId = dto.CityId
            };

            await _repository.UpdateAsync(p, dto.TradeIds);
            return new Response<bool>(true, "Updated successfully.");
        }

        public async Task<Response<bool>> DeleteProfessionalAsync(int id)
        {
            await _repository.DeleteAsync(id);
            return new Response<bool>(true, "Deleted successfully.");
        }

        public async Task<Response<List<ProfessionalResponseDto>>> GetProfessionalsByTradeAsync(int tradeId)
        {
            var res = await _repository.GetByTradeAsync(tradeId);
            var dtos = res.Select(MapToDto).ToList();
            return new Response<List<ProfessionalResponseDto>>(dtos);
        }

        private ProfessionalResponseDto MapToDto(Professional p) => new ProfessionalResponseDto
        {
            Id = p.Id,
            FullName = p.FullName,
            Email = p.Email,
            PhoneNumber = p.PhoneNumber,
            LocationName = p.City?.Name ?? "N/A",
            Specialty = p.Specialty,
            ExperienceYears = p.ExperienceYears,
            IsAvailable = p.IsAvailable,
            Active = p.Active,
            CreatedAt = p.CreatedAt,
            Trades = p.Trades?.Select(t => t.Name).ToList() ?? new List<string>()
        };
    }
}