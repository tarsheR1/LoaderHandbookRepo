using Microsoft.AspNetCore.Mvc;
using LoaderHandbookProject.Application.Services.Interfaces;
using LoaderHandbookProject.Application.DTOs.Loader;

namespace LoaderHandbookProject.API.Controllers
{
    [ApiController]
    [Route("api/loaders")]
    public class LoadersController : ControllerBase
    {
        private readonly ILoaderService _loaderService;

        public LoadersController(ILoaderService loaderService)
        {
            _loaderService = loaderService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var loaders = await _loaderService.GetAllAsync();
            return Ok(loaders);
        }

 
        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var loaders = await _loaderService.GetActiveLoadersAsync();
            return Ok(loaders);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var loader = await _loaderService.GetByIdAsync(id);
            if (loader == null)
                return NotFound($"Погрузчик с id {id} не найден");

            return Ok(loader);
        }

        [HttpGet("number/{number}")]
        public async Task<IActionResult> GetByNumber(string number)
        {
            var loader = await _loaderService.GetByNumberAsync(number);
            if (loader == null)
                return NotFound($"Погрузчик с номером {number} не найден");

            return Ok(loader);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLoaderDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var loader = await _loaderService.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = loader.Id }, loader);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateLoaderDto updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != updateDto.Id)
                return BadRequest("ID в пути и теле запроса не совпадают");

            try
            {
                var loader = await _loaderService.UpdateAsync(updateDto);
                return Ok(loader);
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
                await _loaderService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id:int}/exists")]
        public async Task<IActionResult> Exists(int id)
        {
            var exists = await _loaderService.ExistsAsync(id);
            return Ok(new { id, exists });
        }
    }
}
