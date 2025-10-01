using Atividade__23_09.Models;
using Microsoft.EntityFrameworkCore;
namespace Atividade__23_09.DataContexts

{
    public class AppDbContexts:DbContext
    {

        public AppDbContexts(DbContextOptions options) : base(options)
        {


        }
        public DbSet<DadosEmpresa> dadosEmpresas { get; set; }
    }
}
