using Microsoft.AspNetCore.Mvc;
using SimpleApi.Data;

namespace SimpleApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UsersController(AppDbContext context) => _context = context;

        // GET /api/users
        [HttpGet]
        public IActionResult GetUsers() => Ok(_context.Users.ToList());

        // GET /api/users/{id}
        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound(new { message = $"User {id} not found" });
            return Ok(user);
        }
    }
}
