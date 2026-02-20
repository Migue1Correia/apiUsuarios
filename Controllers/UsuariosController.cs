using apiUsuarios.Data;
using apiUsuarios.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace apiUsuarios.Controllers
{
    [ApiController]
    [Route("[controller]")] // Define a rota para o controlador, por exemplo, "api/usuarios"
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _appDbContext; // Propriedade para acessar o contexto do banco de dados
        public UsuariosController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext; // Injeção de dependência do contexto do banco de dados
        }

        [HttpGet("getAll")] // Define que este método responde a requisições GET
        public async Task<IActionResult> GetAllAsync() // Método
        {

            List<Usuario> userList = await _appDbContext.Usuarios.ToListAsync(); // Consulta para obter todos os usuários do banco de dados

            return Ok(userList); // Retorna a lista de usuários com status 200 OK     
        }

        [HttpPost("create")] // Define que este método responde a requisições POST
        public async Task<IActionResult> CreateUserAsync([FromBody] CreateUserDTO dadosUsuario) // Método para criar um novo usuário
        {
            if (!ModelState.IsValid) // Verifica se os dados recebidos no corpo da requisição são válidos

            { 
            return BadRequest("Dados Invalidos"); // Retorna status 200 OK, mas o método ainda não implementa a lógica para criar um usuário
            }

            Usuario usuarioSalvar = new Usuario // Cria um novo objeto Usuario com os dados recebidos no corpo da requisição
            {
                Nome = dadosUsuario.Nome, // Atribui o nome do DTO ao objeto Usuario
                Email = dadosUsuario.Email, // Atribui o email do DTO ao objeto Usuario
                Senha = dadosUsuario.Senha,  // Atribui a senha do DTO ao objeto Usuario
                CPF = dadosUsuario.CPF,  // Atribui o CPF do DTO ao objeto Usuario
                DataCriacao = DateTime.Now  // Atribui a data de criação como a data atual
            };

            _appDbContext.Usuarios.Add(usuarioSalvar); // Adiciona o novo usuário ao contexto do banco de dados
            int result =  await _appDbContext.SaveChangesAsync(); // Salva as alterações no banco de dados

            if (result > 0)
            {
                return Ok("Usuario Criado com Suce"); // Retorna o usuário criado com status 200 OK
            }

            return BadRequest("Erro ao criar usuario "); // Retorna status 400 Bad Request se houver um erro ao criar o usuário
        }

        [HttpPost("login")] // Define que este método responde a requisições POST para a rota "login"
        public async Task<IActionResult> LoginAsync([FromBody] LoginDTO dadosLogin) // Método para realizar o login de um usuário
        {
            if (!ModelState.IsValid) // Verifica se os dados de login são válidos
            {
                return BadRequest(" Dados de login Invalido"); // Retorna status 400 Bad Request se os dados de login forem inválidos

            }

            Usuario? usuarioEmcontrato = await _appDbContext.Usuarios.FirstOrDefaultAsync(usuario => usuario.Email == dadosLogin.Email); // Consulta para encontrar um usuário no banco de dados com o email fornecido nos dados de login

            if (usuarioEmcontrato == null) // Verifica se o usuário foi encontrado no banco de dados
            {
                return NotFound("Usuario Não encontrato"); // Retorna status 404 Not Found se o usuário não for encontrado
            }

            if (usuarioEmcontrato.Senha == dadosLogin.Senha) // Verifica se a senha fornecida nos dados de login corresponde à senha do usuário encontrado no banco de dados
            {
                return Ok("Login Realizado"); // Retorna status 200 OK se o login for bem-sucedido

            }

            return Unauthorized("Dados de Login Incorreto"); // Retorna status 401 Unauthorized se a senha fornecida for incorreta





        }


    }
}
