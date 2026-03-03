using System.ComponentModel.DataAnnotations;

namespace apiUsuarios.Models
{
    public class LocatarioUser : User
    {
        


        [Required(ErrorMessage ="CNPJ e um campo obrigatorio")]
        [StringLength(14 , ErrorMessage ="Necessario 14 Digitos para CNPJ")] // Valida o formato do CPF
        public string CNPJ { get; set; } = string.Empty;

        public int TipoUsuario { get; set; } = 2; // 1 para Locador, 2 para Locatario



    }
}
