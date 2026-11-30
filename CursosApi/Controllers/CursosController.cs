using CursosApi.Data;
using CursosApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CursosApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CursosController : ControllerBase
{
    private readonly AppDbContext _context;

    public CursosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Curso>>> GetCursos()
    {
        return await _context.Cursos.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Curso>> GetCurso(int id)
    {
        var curso = await _context.Cursos.FindAsync(id);
        if (curso == null)
        {
            return NotFound();
        }

        return Ok(curso);
    }

    [HttpPost]
    public async Task<ActionResult<Curso>> PostCurso([FromBody] Curso curso)
    {
        _context.Cursos.Add(curso);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCurso), new { id = curso.Id }, curso);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutCurso(int id, [FromBody] Curso cursoActualizado)
    {
        if (id != cursoActualizado.Id)
        {
            return BadRequest("El ID de la ruta no coincide con el ID del curso.");
        }

        var existente = await _context.Cursos.FindAsync(id);
        if (existente == null)
        {
            return NotFound();
        }

        existente.Nombre = cursoActualizado.Nombre;
        existente.Instructor = cursoActualizado.Instructor;
        existente.Creditos = cursoActualizado.Creditos;

        await _context.SaveChangesAsync();

        return Ok(existente);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCurso(int id)
    {
        var curso = await _context.Cursos.FindAsync(id);
        if (curso == null)
        {
            return NotFound();
        }

        _context.Cursos.Remove(curso);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}