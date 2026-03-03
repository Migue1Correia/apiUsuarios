using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using apiUsuarios.Models;


namespace apiUsuarios.Data
{
    public class AppDbContext : DbContext // Herdar de DbContext para criar o contexto do banco de dados 
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) // Construtor para receber as opções de configuração do banco de dados
        {

        }
        public DbSet<Models.LocatarioUser> Usuarios { get; set; } // Propriedade para acessar a tabela de usuários no banco de dados
    }
}
