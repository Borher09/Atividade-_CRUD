using Atividade__23_09.DataContexts;
using Atividade__23_09.Models;
using Atividade__23_09.Models.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.EntityFrameworkCore;
using System.Runtime.ConstrainedExecution;

namespace Atividade__23_09.Controllers
{
    [Route("/empresas")]
    [ApiController]
    public class empresaController : ControllerBase
    {

        private readonly AppDbContexts _context;
        public empresaController(AppDbContexts contexts)
        {
            _context = contexts;
        }

        [HttpGet]
        public async Task<IActionResult> ListagemGet()
        {
            var empresas = await _context.dadosEmpresas
                .Select(empresa => new EmpresaDto
               {
                    id =empresa.Id,
                    razaoSocial=empresa.RazaoSocial,
                    nomeFantasia= empresa.NomeFantasia,
                    cnpj = empresa.Cnpj,
                    telefone = empresa.Telefone,
                    email = empresa.Email,
                })
                .ToListAsync();

            return Ok(empresas);
        }

        [HttpGet("/Buscar")]
        public async Task<IActionResult> BuscarTodos([FromQuery] string? nomeFantasia, [FromQuery] string? razaoSocial)
            {
                var query = _context.dadosEmpresas.AsQueryable();


                if (razaoSocial is not null)
                {
                    query = query.Where(x => x.RazaoSocial.Contains(razaoSocial));

                }
                if (nomeFantasia is not null)
                {
                    query = query.Where(x => x.NomeFantasia.Equals(nomeFantasia));
                }
                var chamados = await query.ToListAsync();

                return Ok(chamados);
            }

        
        [HttpPost]
        public async Task<IActionResult> CriarEmpresa([FromBody] CriarEmpresaDto novaEmpresa)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var empresa = new DadosEmpresa
            {
                RazaoSocial = novaEmpresa.RazaoSocial,
                NomeFantasia = novaEmpresa.NomeFantasia,
                Cnpj = novaEmpresa.Cnpj,
                InscricaoEstadual = novaEmpresa.InscricaoEstadual,
                Telefone = novaEmpresa.Telefone,
                Email = novaEmpresa.Email,
                Cidade = novaEmpresa.Cidade,
                Estado = novaEmpresa.Estado,
                Cep = novaEmpresa.Cep
                
            };

            await _context.dadosEmpresas.AddAsync(empresa);
            await _context.SaveChangesAsync();


            return Ok(empresa);
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Atualizar(int id, [FromBody] CriarEmpresaDto atualizarEmpresa)
        {
            var empresas = await _context.dadosEmpresas.FirstOrDefaultAsync(x => x.Id == id);


            if (empresas is null)
            {
                return NotFound();
            }

            empresas.RazaoSocial = atualizarEmpresa.RazaoSocial;
            empresas.NomeFantasia = atualizarEmpresa.NomeFantasia;
            empresas.Cnpj = atualizarEmpresa.Cnpj;
            empresas.InscricaoEstadual = atualizarEmpresa.InscricaoEstadual;
            empresas.Telefone = atualizarEmpresa.Telefone;
            empresas.Email = atualizarEmpresa.Email;
            empresas.Cidade = atualizarEmpresa.Cidade;
            empresas.Estado = atualizarEmpresa.Estado;
            empresas.Cep = atualizarEmpresa.Cep;

            _context.dadosEmpresas.Update(empresas);
            await _context.SaveChangesAsync();

            return Ok(empresas);
        }

        [HttpDelete("{id}")] 

        public async Task<IActionResult> Remover(int id, [FromBody] CriarEmpresaDto atualizarChamado)
        {
            var empresas = await _context.dadosEmpresas.FirstOrDefaultAsync(x => x.Id == id);


            if (empresas is null)
            {
                return NotFound();
            }

            _context.dadosEmpresas.Remove(empresas);
            await _context.SaveChangesAsync();

            return Ok(empresas);
        }

    }
}
