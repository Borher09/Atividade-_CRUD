using Atividade__23_09.Models;
using Atividade__23_09.Models.Dtos;
using System.ComponentModel.DataAnnotations.Schema;

namespace Atividade__23_09.Models
{
    [Table("empresa")]
    public class DadosEmpresa
    {
        [Column("id")]          
        public int Id { get; set; }

        [Column("razaoSocial")]
        public required string RazaoSocial { get; set; }

        [Column("nomeFantasia")]
        public required string NomeFantasia { get; set; }

        [Column("cnpj")]
        public required string Cnpj {  get; set; }

        [Column("inscricaoEstadual")]
        public required string InscricaoEstadual { get; set; }

        [Column("telefone")]
        public required string Telefone { get; set; }

        [Column("email")]
        public required string Email { get; set; }

        [Column("cidade")]
        public required string Cidade { get; set; }

        [Column("estado")]
        public required string Estado { get; set; }

        [Column("cep")]
        public required string Cep { get; set; }

        [Column("dataCadastro")]
        public DateTime DataCadastro { get; set; }

    }
}
