using Microsoft.AspNetCore.Mvc;
using FinalProject.Data;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Controllers
{
    [Route("api/getname")]
    [ApiController]
    public class getnameAPIController : ControllerBase
    {
        private readonly FinalProjectContext _context;

        public getnameAPIController(FinalProjectContext context)
        {
            _context = context;
        }

        // GET: /api/getname?role=admin
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return Ok(new List<string>());

            var names = await _context.useraccounts
                .Where(u => u.role == role)
                .Select(u => u.name)
                .ToListAsync();

            return Ok(names);
        }
    }
}
