using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Atividade__23_09.Models.Dtos
{
    public class CriarEmpresaDto
    {

        [Required(ErrorMessage = "Razão Social é obrigatória")]
        public string RazaoSocial { get; set; }

        [Required(ErrorMessage = "Nome Fantasia é obrigatório")]
        public string NomeFantasia { get; set; } 

        [Required(ErrorMessage = "CNPJ é obrigatório")]
        [StringLength(14, ErrorMessage = "O CNPJ deve ter 14 caracteres numéricos")]
        public string Cnpj { get; set; } 

        public string InscricaoEstadual { get; set; }

        [Required(ErrorMessage = "Telefone é obrigatório")]
        public string Telefone { get; set; } 
        [Required(ErrorMessage = "E-mail é obrigatório")]
       
        public string Email { get; set; } 

        [Required(ErrorMessage = "Cidade é obrigatória")]
        public string Cidade { get; set; } 

        [Required(ErrorMessage = "Estado (UF) é obrigatório")]
        [RegularExpression(@"^(AC|AL|AP|AM|BA|CE|DF|ES|GO|MA|MT|MS|MG|PA|PB|PR|PE|PI|RJ|RN|RS|RO|RR|SC|SP|SE|TO)$",
            ErrorMessage = "Estado deve ser uma UF válida do Brasil (ex: SP, RJ, MG)")]
        public string Estado { get; set; } 

        [Required(ErrorMessage = "CEP é obrigatório")]
        public string Cep { get; set; } 


    }
}
