namespace OficiosLocales.Application.DTOs.Professional
{
    public class ProfessionalResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string LocationName { get; set; }
        public string Specialty { get; set; }
        public int ExperienceYears { get; set; }
        public bool IsAvailable { get; set; }
        public bool Active { get; set; }

        public List<string> Trades { get; set; } = new List<string>();

        public DateTime CreatedAt { get; set; }
    }
}