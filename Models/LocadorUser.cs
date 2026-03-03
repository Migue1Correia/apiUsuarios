using System.ComponentModel.DataAnnotations;

namespace apiUsuarios.Models
{
    public class LocadorUser: User
    {
        

        [Required(ErrorMessage = "CPF e um campo obrigatorio")]
        [StringLength(11, ErrorMessage = "Necessario 11 Digitos para CPF")] // Valida o formato do CPF
        public string CNPJ { get; set; } = string.Empty;

        public int TipoUsuario { get; set; } = 1; // 1 para Locador, 2 para Locatario





    }
}

