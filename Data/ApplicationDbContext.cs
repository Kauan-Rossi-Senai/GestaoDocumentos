using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GestaoDocumentos.Models;

namespace GestaoDocumentos.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<GestaoDocumentos.Models.Cliente> Cliente { get; set; } = default!;
        public DbSet<GestaoDocumentos.Models.Gestor> Gestor { get; set; } = default!;
        public DbSet<GestaoDocumentos.Models.Empresa> Empresa { get; set; } = default!;
        public DbSet<GestaoDocumentos.Models.TerceiroSetor> TerceiroSetor { get; set; } = default!;
        public DbSet<GestaoDocumentos.Models.DocumentoTemporario> DocumentoTemporario { get; set; } = default!;
        public DbSet<GestaoDocumentos.Models.DocumentoDefinitivo> DocumentoDefinitivo { get; set; } = default!;
    }
}
