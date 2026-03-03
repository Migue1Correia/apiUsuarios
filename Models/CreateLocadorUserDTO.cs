namespace apiUsuarios.Models
{
    public class CreateLocadorUserDTO
    {
        public string Nome { get; set; } = string.Empty; // Propriedade para o nome do usuário
        public string Email { get; set; } = string.Empty;// Propriedade para o email do usuário
        public string Senha { get; set; } = string.Empty; // Propriedade para a senha do usuário
        public string CPF { get; set; } = string.Empty;// Propriedade para o CPF do usuário.
        public string Endereco { get; set; } = string.Empty; // Propriedade para o endereço do usuário
        public int Telefone { get; set; } // Propriedade para o telefone do usuário

        public string Tipo { get; set; } = "Locador"; // Propriedade para o tipo de usuário, com valor padrão "Locador"

    }
}
