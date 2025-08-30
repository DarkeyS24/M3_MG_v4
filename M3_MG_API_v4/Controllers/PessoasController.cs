using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using M3_MG_API_v4.Context;
using M3_MG_API_v4.Models;

namespace M3_MG_API_v4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PessoasController : Controller
    {
        private readonly Sessao3 _context;

        public PessoasController(Sessao3 context)
        {
            _context = context;
        }

        public class PessoaDTO
        {
            public string Nome { get; set; } = null!;

            public string? Telefone { get; set; }
        }

        // POST: Pessoas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public async Task<IActionResult> Create(PessoaDTO pessoa)
        {
            if (pessoa != null)
            {
                Pessoa p = new Pessoa 
                {
                    Nome = pessoa.Nome,
                    Telefone = pessoa.Telefone
                };
                _context.Add(p);
                await _context.SaveChangesAsync();
                return Ok(p);
            }
            return BadRequest();
        }
    }
}
