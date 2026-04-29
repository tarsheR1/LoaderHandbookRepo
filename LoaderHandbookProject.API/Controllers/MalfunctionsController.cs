using LoaderHandbookProject.Application.DTOs.LoaderMalfunction;
using LoaderHandbookProject.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LoaderHandbookProject.API.Controllers
{
    [ApiController]
    [Route("api/malfunctions")] 
    public class MalfunctionsController : ControllerBase
    {
        private readonly ILoaderMalfunctionService _malfunctionService;

        public MalfunctionsController(ILoaderMalfunctionService malfunctionService)
        {
            _malfunctionService = malfunctionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var malfunctions = await _malfunctionService.GetAllAsync();
            return Ok(malfunctions);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var malfunctions = await _malfunctionService.GetActiveMalfunctionsAsync();
            return Ok(malfunctions);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var malfunction = await _malfunctionService.GetByIdAsync(id);
            if (malfunction == null)
                return NotFound($"Неисправность с id {id} не найдена");

            return Ok(malfunction);
        }

        [HttpGet("/api/loaders/{loaderId:int}/malfunctions")]
        public async Task<IActionResult> GetByLoaderId(int loaderId)
        {
            var malfunctions = await _malfunctionService.GetByLoaderIdAsync(loaderId);
            return Ok(malfunctions);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLoaderMalfunctionDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var malfunction = await _malfunctionService.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = malfunction.Id }, malfunction);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}/resolve")]
        public async Task<IActionResult> Resolve(int id, [FromBody] ResolveMalfunctionDto resolveDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != resolveDto.Id)
                return BadRequest("ID в пути и теле запроса не совпадают");

            try
            {
                var malfunction = await _malfunctionService.ResolveAsync(resolveDto);
                return Ok(malfunction);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _malfunctionService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
