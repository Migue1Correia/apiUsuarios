
using apiUsuarios.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore; // Importa o namespace para usar o Scalar API Reference

namespace apiUsuarios
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddCors(options => // Permite o acesso de aquisiçoes de outros servidores para texte 
            {
                options.AddPolicy("AllowAll", policy =>  // 
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            }); // Configura a política de CORS para permitir todas as origens, métodos e cabeçalhos

            builder.Services.AddDbContext<AppDbContext>(opitions => opitions.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); // Configura o contexto do banco de dados para usar SQLite e obter a string de conexão do arquivo de configuração

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();// Configura o pipeline de requisições para usar o OpenAPI e o Scalar API Reference apenas em ambiente de desenvolvimento
            }

            app.UseCors("AllowAll"); 

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
