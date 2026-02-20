using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Entities.EyeCareTips;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPortal.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EyeCareTipsController : ControllerBase
    {
        private readonly IEyeCareTipService _service;

        public EyeCareTipsController(IEyeCareTipService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
            => Ok(await _service.GetActiveAsync());

        [HttpPost]
        public async Task<IActionResult> Create(EyeCareTip model)
        {
            var id = await _service.CreateAsync(model);
            return Ok(new { id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, EyeCareTip model)
        {
            await _service.UpdateAsync(id, model);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }

}
