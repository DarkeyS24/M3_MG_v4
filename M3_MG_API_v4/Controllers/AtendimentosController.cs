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
    public class AtendimentosController : Controller
    {
        private readonly Sessao3 _context;

        public AtendimentosController(Sessao3 context)
        {
            _context = context;
        }

        [HttpGet]
        // GET: Atendimentos
        public async Task<IActionResult> Index()
        {
            var sessao3 = _context.Atendimentos
                .Include(a => a.Cliente)
                .Include(a => a.Profissional)
                .Include(a => a.Servico)
                .ToList();
            return Ok(sessao3);
        }

        [HttpGet("{id:int}")]
        // GET: Atendimentos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var atendimento = await _context.Atendimentos
                .Include(a => a.Cliente)
                .ThenInclude(a => a.IdNavigation)
                .Include(a => a.Profissional)
                .ThenInclude(a => a.IdNavigation)
                .Include(a => a.Servico)
                .FirstOrDefaultAsync(m => m.ClienteId == id);
            if (atendimento == null)
            {
                return NotFound();
            }

            return Ok(atendimento);
        }

        public class AtendimentoDTO 
        {
            public int ClienteId { get; set; }

            public int ProfissionalId { get; set; }

            public int ServicoId { get; set; }

            public DateTime DataAgendada { get; set; }

            public int? Retorno { get; set; }

            public string Status { get; set; } = null!;
        }

        // POST: Atendimentos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public async Task<IActionResult> Create(AtendimentoDTO atendimento)
        {
            if (atendimento != null)
            {
                Atendimento atendimento1 = new Atendimento 
                {
                    ClienteId = atendimento.ClienteId,
                    ProfissionalId = atendimento.ProfissionalId,
                    ServicoId = atendimento.ServicoId,
                    DataAgendada = atendimento.DataAgendada,
                    Retorno = atendimento.Retorno,
                    Status = atendimento.Status
                };

                _context.Add(atendimento1);
                await _context.SaveChangesAsync();
                return Ok(atendimento1);
            }
            return BadRequest();
        }
    }
}
