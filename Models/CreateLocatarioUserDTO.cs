namespace apiUsuarios.Models
{
    public class CreateLocatarioUserDTO // Classe para representar os dados necessários para criar um novo usuário
    {
        public string Nome { get; set; } = string.Empty; // Propriedade para o nome do usuário
        public string Email { get; set; } = string.Empty;// Propriedade para o email do usuário
        public string Senha { get; set; } = string.Empty; // Propriedade para a senha do usuário
        public string CNPJ { get; set; } = string.Empty;// Propriedade para o CPF do usuário.
        public string Endereco { get; set; } = string.Empty; // Propriedade para o endereço do usuário
        public int Telefone { get; set; } // Propriedade para o telefone do usuário

        public string Tipo { get; set; } = "Locatario"; // Propriedade para o tipo de usuário, com valor padrão "Locatario"
    }
}
