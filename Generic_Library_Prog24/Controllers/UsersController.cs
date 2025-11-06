using Generic_Library_Prog24.Data;
using Generic_Library_Prog24.Dtos;
using Generic_Library_Prog24.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Generic_Library_Prog24.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public UsersController(ApplicationDbContext db)
        {
            _db = db;
        }

        private static UserReadDto ToDto(User u) =>
            new UserReadDto
            {
                Id = u.Id,
                Name = u.Name ?? string.Empty,
                LibraryItemsCount = u.LibraryItems?.Count ?? 0
            };

        // GET: api/users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserReadDto>>> Get()
        {
            var users = await _db.Users
                .Include(u => u.LibraryItems)
                .Select(u => new UserReadDto
                {
                    Id = u.Id,
                    Name = u.Name ?? string.Empty,
                    LibraryItemsCount = u.LibraryItems.Count
                })
                .ToListAsync();

            return Ok(users);
        }

        // GET: api/users/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<UserReadDto>> Get(Guid id)
        {
            var user = await _db.Users
                .Include(u => u.LibraryItems)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return NotFound();

            return ToDto(user);
        }

        // POST: api/users
        [HttpPost]
        public async Task<ActionResult<UserReadDto>> Post([FromBody] UserCreateDto dto)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = dto.Name
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            var readDto = new UserReadDto
            {
                Id = user.Id,
                Name = user.Name ?? string.Empty,
                LibraryItemsCount = 0
            };

            return CreatedAtAction(nameof(Get), new { id = user.Id }, readDto);
        }

        // DELETE: api/users/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = await _db.Users
                .Include(u => u.LibraryItems)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return NotFound();

            if (user.LibraryItems != null && user.LibraryItems.Count > 0)
                return BadRequest("User has library items. Delete them first or enable cascade deletes.");

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}