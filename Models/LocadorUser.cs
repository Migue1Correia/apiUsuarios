using System.ComponentModel.DataAnnotations;

namespace apiUsuarios.Models
{
    public class LocadorUser
    {
        [Key] // Chave Primarias 
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome e um campo obrigatorio")] // Campo Obrigatorio
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Deve conter de 03 a 100 caracter")] // Tamanho maximo e minimo do campo
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email e um campo obrigatorio")] // Campo Obrigatorio
        [EmailAddress(ErrorMessage = "Email invalido")] // Valida o formato do email
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Senha e um campo obrigatorio")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve conter de 06 a 100 caracteres")] // Tamanho maximo e minimo do campo
        public string Senha { get; set; } = string.Empty;

        [Required(ErrorMessage = "CPF e um campo obrigatorio")]
        [StringLength(11, ErrorMessage = "Necessario 11 Digitos para CPF")] // Valida o formato do CPF
        public string CNPJ { get; set; } = string.Empty;

        [Required(ErrorMessage = "Endereco e um campo obrigatorio")]
        public string Endereco { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefone e um campo obrigatorio")]
        public int Telefone { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.Now;


    }
}

