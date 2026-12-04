using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentFavoritesApi.Data;
using StudentFavoritesApi.Models;

namespace StudentFavoritesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentProfilesController(AppDbContext db) : ControllerBase
{
    // GET: api/StudentProfiles? id=1 (omit or use 0 to return all)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentProfile>>> Get(int? id)
    {
        if (id.HasValue && id.Value > 0)
        {
            var one = await db.StudentProfiles.FindAsync(id.Value);
            return one is null ? NotFound() : Ok(one);
        }
        return Ok(await db.StudentProfiles.ToListAsync());
    }

    [HttpPost]
    public async Task<ActionResult<StudentProfile>> Create(StudentProfile item)
    {
        db.StudentProfiles.Add(item);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, StudentProfile item)
    {
        if (id != item.Id) return BadRequest("Route id must match item id.");
        if (!await db.StudentProfiles.AnyAsync(x => x.Id == id)) return NotFound();
        db.Entry(item).State = EntityState.Modified;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.StudentProfiles.FindAsync(id);
        if (item is null) return NotFound();
        db.StudentProfiles.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
