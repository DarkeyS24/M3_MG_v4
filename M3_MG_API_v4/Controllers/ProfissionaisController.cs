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
    public class ProfissionaisController : Controller
    {
        private readonly Sessao3 _context;

        public ProfissionaisController(Sessao3 context)
        {
            _context = context;
        }

        [HttpGet]
        // GET: Profissionais
        public async Task<IActionResult> Index()
        {
            var sessao3 = _context.Profissionals
                .Include(p => p.IdNavigation)
                .ToList();
            return Ok(sessao3);
        }

        [HttpGet("{id:int}")]
        // GET: Profissionais/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var profissional = await _context.Profissionals
                .Include(p => p.IdNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (profissional == null)
            {
                return NotFound();
            }

            return Ok(profissional);
        }

        public class ProfissionalDTO 
        {
            public int Id { get; set; }
            public string TipoProfissional { get; set; } = null!;

            public string? ConselhoRegistro { get; set; }

            public string Cpf { get; set; } = null!;

        }

        // POST: Profissionais/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public async Task<IActionResult> Create(Profissional profissional)
        {
            if (profissional != null)
            {
                Profissional prof = new Profissional 
                {
                    Id = profissional.Id,
                    TipoProfissional = profissional.TipoProfissional,
                    ConselhoRegistro = profissional.ConselhoRegistro,
                    Cpf = profissional.Cpf  
                };

                _context.Add(prof);
                await _context.SaveChangesAsync();
                return Ok(prof);
            }
            return BadRequest();
        }
    }
}
