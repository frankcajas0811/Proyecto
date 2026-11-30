using CursosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CursosApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Curso> Cursos => Set<Curso>();
}