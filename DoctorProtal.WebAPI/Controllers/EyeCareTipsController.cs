using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Entities.EyeCareTips;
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

        // GET api/EyeCareTips?pageNumber=1&pageSize=3
        [HttpGet]
        public async Task<IActionResult> Get(int pageNumber = 1, int pageSize = 3)
        {
            var result = await _service.GetPagedAsync(pageNumber, pageSize);
            return Ok(result);
        }

        // GET api/EyeCareTips/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null)
                return NotFound();

            return Ok(item);
        }

        // GET api/EyeCareTips/active
        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var result = await _service.GetActiveAsync();
            return Ok(result);
        }

        // POST api/EyeCareTips
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EyeCareTip model)
        {
            var id = await _service.CreateAsync(model);
            return Ok(new { id });
        }

        // PUT api/EyeCareTips/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] EyeCareTip model)
        {
            await _service.UpdateAsync(id, model);
            return NoContent();
        }

        // DELETE api/EyeCareTips/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}