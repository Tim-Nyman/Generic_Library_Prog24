using Generic_Library_Prog24.Data;
using Generic_Library_Prog24.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Generic_Library_Prog24.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TitlesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public TitlesController(ApplicationDbContext db) => _db = db;

        // GET: api/titles
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TitleTypeReadDto>>> Get()
        {
            var titles = await _db.TitleTypes
                .Include(t => t.LibraryItems)
                .Select(t => new TitleTypeReadDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    LibraryItemsCount = t.LibraryItems.Count
                })
                .ToListAsync();

            return Ok(titles);
        }

        // GET: api/titles/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<TitleTypeReadDto>> Get(Guid id)
        {
            var title = await _db.TitleTypes
                .Include(t => t.LibraryItems)
                .Where(t => t.Id == id)
                .Select(t => new TitleTypeReadDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    LibraryItemsCount = t.LibraryItems.Count
                })
                .FirstOrDefaultAsync();

            if (title == null) return NotFound();
            return Ok(title);
        }
    }
}