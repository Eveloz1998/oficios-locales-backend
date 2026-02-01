using OficiosLocales.Application.DTOs.Professional;
using OficiosLocales.Application.Wrappers;

namespace OficiosLocales.Application.Interfaces
{
    public interface IProfessionalService
    {
        Task<Response<List<ProfessionalResponseDto>>> GetAllProfessionalsAsync(ProfessionalFilterDto filters);
        Task<Response<ProfessionalResponseDto>> GetProfessionalByIdAsync(int id);
        Task<Response<List<ProfessionalResponseDto>>> GetProfessionalsByTradeAsync(int tradeId);

        Task<Response<int>> CreateProfessionalAsync(CreateProfessionalDto professionalDto);
        Task<Response<bool>> UpdateProfessionalAsync(int id, CreateProfessionalDto professionalDto);
        Task<Response<bool>> DeleteProfessionalAsync(int id);
    }
}