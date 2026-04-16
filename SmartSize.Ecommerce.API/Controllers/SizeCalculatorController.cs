using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartSize.Ecommerce.API.Data;
using SmartSize.Ecommerce.API.DTOs;

namespace SmartSize.Ecommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SizeCalculatorController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SizeCalculatorController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("calculate")] 
        public async Task<IActionResult> CalculateSize([FromQuery] double height, [FromQuery] double weight)
        {
            var result = await _context.SizeMaps
                .FirstOrDefaultAsync(s =>
                    height >= s.MinHeight && height <= s.MaxHeight &&
                    weight >= s.MinWeight && weight <= s.MaxWeight);

            if (result == null)
            {
                return NotFound(new { message = "المقاس المطلوب غير متوفر في الجدول الحالي" });
            }

            return Ok(new
            {
                sizeName = result.SizeName,
                modelImageUrl = result.ModelImageUrl
            });
        }
    }
    }