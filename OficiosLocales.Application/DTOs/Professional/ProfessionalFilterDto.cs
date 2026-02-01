using OficiosLocales.Application.DTOs.Common;

namespace OficiosLocales.Application.DTOs.Professional
{
    public class ProfessionalFilterDto : PaginationFilterDto
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public int? CityId { get; set; }
        public string? Specialty { get; set; }
        public int? TradeId { get; set; }

    }
}