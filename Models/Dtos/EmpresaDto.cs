using System.ComponentModel.DataAnnotations.Schema;

namespace Atividade__23_09.Models.Dtos
{
    public class EmpresaDto
    {
        
        public int id { get; set; }

        public required string razaoSocial { get; set; }
   
        public required string nomeFantasia { get; set; }

        public required string cnpj { get; set; }
 
        public required string telefone { get; set; }

        public required string email { get; set; }


    }
}
