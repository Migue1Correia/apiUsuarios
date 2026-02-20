namespace apiUsuarios.Models
{
    public class CreateUserDTO // Classe para representar os dados necessários para criar um novo usuário
    {
        public string Nome { get; set; } = string.Empty; // Propriedade para o nome do usuário
        public string Email { get; set; } = string.Empty;// Propriedade para o email do usuário
        public string Senha { get; set; } = string.Empty; // Propriedade para a senha do usuário
        public string CPF { get; set; } = string.Empty;// Propriedade para o CPF do usuário
    }
}
