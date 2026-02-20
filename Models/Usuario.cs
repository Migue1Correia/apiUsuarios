using System.ComponentModel.DataAnnotations;

namespace apiUsuarios.Models
{
    public class Usuario
    {
        [Key] // Chave Primarias 
        public int Id { get; set; }

        [Required(ErrorMessage ="Nome e um campo obrigatorio")] // Campo Obrigatorio
        [StringLength(100, MinimumLength = 3,ErrorMessage ="Deve conter de 03 a 100 caracter" )] // Tamanho maximo e minimo do campo
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email e um campo obrigatorio")] // Campo Obrigatorio
        [EmailAddress(ErrorMessage = "Email invalido")] // Valida o formato do email
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Senha e um campo obrigatorio")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve conter de 06 a 100 caracteres")] // Tamanho maximo e minimo do campo
        public string Senha { get; set; } = string.Empty;

        [Required(ErrorMessage ="CPF e um campo obrigatorio")]
        [RegularExpression(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$", ErrorMessage = "CPF deve estar no formato XXX.XXX.XXX-XX")] // Valida o formato do CPF
        public string CPF { get; set; } = string.Empty;

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        
    }
}
