using Generic_Library_Prog24.Data;
using Generic_Library_Prog24.Dtos;
using Generic_Library_Prog24.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Generic_Library_Prog24.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibraryItemsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public LibraryItemsController(ApplicationDbContext db)
        {
            _db = db;
        }

        private static LibraryItemReadDto ToDto(LibraryItem item) =>
            new LibraryItemReadDto
            {
                Id = item.Id,
                UserId = item.UserId,
                TitleTypeId = item.TitleTypeId,
                TitleName = item.TitleType?.Name ?? string.Empty,
                Content = item.Content,
                UserName = item.User?.Name
            };

        // GET: api/libraryitems
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LibraryItemReadDto>>> Get()
        {
            var items = await _db.LibraryItems
                .Include(li => li.User)
                .Include(li => li.TitleType)
                .Select(li => new LibraryItemReadDto
                {
                    Id = li.Id,
                    UserId = li.UserId,
                    TitleTypeId = li.TitleTypeId,
                    TitleName = li.TitleType != null ? li.TitleType.Name : string.Empty,
                    Content = li.Content,
                    UserName = li.User != null ? li.User.Name : null
                })
                .ToListAsync();

            return Ok(items);
        }

        // GET: api/libraryitems/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<LibraryItemReadDto>> Get(Guid id)
        {
            var item = await _db.LibraryItems
                .Include(li => li.User)
                .Include(li => li.TitleType)
                .FirstOrDefaultAsync(li => li.Id == id);

            if (item == null) return NotFound();

            return ToDto(item);
        }

        // POST: api/libraryitems
        [HttpPost]
        public async Task<ActionResult<LibraryItemReadDto>> Post([FromBody] LibraryItemCreateDto dto)
        {
            var user = await _db.Users.FindAsync(dto.UserId);
            if (user == null) return BadRequest($"User with id {dto.UserId} not found.");

            var titleName = dto.TitleName?.Trim();
            if (string.IsNullOrWhiteSpace(titleName))
                return BadRequest("TitleName is required.");

            var normalized = titleName.ToLowerInvariant();
            var titleType = await _db.TitleTypes.FirstOrDefaultAsync(t => t.Name.ToLower() == normalized);

            if (titleType == null)
            {
                titleType = new TitleType { Name = titleName };
                _db.TitleTypes.Add(titleType);
            }

            var item = new LibraryItem
            {
                Id = Guid.NewGuid(),
                UserId = dto.UserId,
                TitleType = titleType,
                Content = dto.Content
            };

            _db.LibraryItems.Add(item);
            await _db.SaveChangesAsync();

            var readDto = new LibraryItemReadDto
            {
                Id = item.Id,
                UserId = item.UserId,
                TitleTypeId = titleType.Id,
                TitleName = titleType.Name,
                Content = item.Content,
                UserName = user.Name
            };

            return CreatedAtAction(nameof(Get), new { id = item.Id }, readDto);
        }

        // PUT: api/libraryitems/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] LibraryItemUpdateDto dto)
        {
            var item = await _db.LibraryItems.FindAsync(id);
            if (item == null) return NotFound();

            if (!await _db.Users.AnyAsync(u => u.Id == dto.UserId))
                return BadRequest($"User with id {dto.UserId} not found.");

            var titleName = dto.TitleName?.Trim();
            if (string.IsNullOrWhiteSpace(titleName))
                return BadRequest("TitleName is required.");

            var normalized = titleName.ToLowerInvariant();
            var titleType = await _db.TitleTypes.FirstOrDefaultAsync(t => t.Name.ToLower() == normalized);

            if (titleType == null)
            {
                titleType = new TitleType { Name = titleName };
                _db.TitleTypes.Add(titleType);
            }

            item.UserId = dto.UserId;
            item.TitleType = titleType;
            item.Content = dto.Content;

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _db.LibraryItems.AnyAsync(e => e.Id == id)) return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/libraryitems/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var item = await _db.LibraryItems.FindAsync(id);
            if (item == null) return NotFound();

            _db.LibraryItems.Remove(item);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}