using Microsoft.AspNetCore.Mvc;
using OficiosLocales.Application.DTOs.Professional;
using OficiosLocales.Application.Interfaces;

namespace OficiosLocales.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfessionalsController : ControllerBase
    {
        private readonly IProfessionalService _professionalService;

        public ProfessionalsController(IProfessionalService professionalService)
        {
            _professionalService = professionalService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ProfessionalFilterDto filters)
        {
            var response = await _professionalService.GetAllProfessionalsAsync(filters);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _professionalService.GetProfessionalByIdAsync(id);
            return response.Succeeded ? Ok(response) : NotFound(response);
        }

        [HttpGet("trade/{tradeId}")]
        public async Task<IActionResult> GetByTrade(int tradeId)
        {
            var response = await _professionalService.GetProfessionalsByTradeAsync(tradeId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProfessionalDto createDto)
        {
            var response = await _professionalService.CreateProfessionalAsync(createDto);
            return response.Succeeded ? Ok(response) : BadRequest(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateProfessionalDto updateDto)
        {
            var response = await _professionalService.UpdateProfessionalAsync(id, updateDto);
            return response.Succeeded ? Ok(response) : NotFound(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _professionalService.DeleteProfessionalAsync(id);
            return response.Succeeded ? Ok(response) : NotFound(response);
        }
    }
}