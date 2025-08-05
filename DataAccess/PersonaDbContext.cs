using Crud_AppPersona.Models;
using Microsoft.EntityFrameworkCore;

namespace Crud_AppPersona.DataAccess
{
    public class PersonaDbContext : DbContext
    {
        public PersonaDbContext(DbContextOptions<PersonaDbContext> op) : base(op)
        {

        }

        // Agregar tablas / entidades al contexto

        public DbSet<Persona> Personas { get; set; }
    }
}
