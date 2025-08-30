using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using M3_MG_API_v4.Context;
using M3_MG_API_v4.Models;
using System.Runtime.CompilerServices;

namespace M3_MG_API_v4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : Controller
    {
        private readonly Sessao3 _context;

        public ClientesController(Sessao3 context)
        {
            _context = context;
        }

        [HttpGet]
        // GET: Clientes
        public async Task<IActionResult> Index()
        {
            var sessao3 = _context.Clientes
                .Include(c => c.IdNavigation)
                .ToList();
            return View(sessao3);
        }

        [HttpGet("{id:int}")]
        // GET: Clientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .Include(c => c.IdNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cliente == null)
            {
                return NotFound();
            }

            return Ok(cliente);
        }

        public class ClienteDTO
        {
            public int Id { get; set; }
            public DateOnly DataNascimento { get; set; }

            public string Cpf { get; set; } = null!;

            public int? ResponsavelId { get; set; }
        }

        // POST: Clientes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public async Task<IActionResult> Create(Cliente cliente)
        {
            if (cliente != null)
            {
                Cliente cliente1 = new Cliente 
                {
                    Id = cliente.Id,
                    DataNascimento = cliente.DataNascimento,
                    Cpf = cliente.Cpf,
                    ResponsavelId = cliente.ResponsavelId
                };
                _context.Add(cliente1);
                await _context.SaveChangesAsync();
                return Ok(cliente1);
            }
            return BadRequest();
        }

        // POST: Clientes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Edit(int id, Cliente cliente)
        {
            if (id != cliente.Id || cliente == null)
            {
                return NotFound();
            }

            try
            {
                _context.Update(cliente);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClienteExists(cliente.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            } 
            return Ok(cliente);
        }

        private bool ClienteExists(int id)
        {
            return _context.Clientes.Any(e => e.Id == id);
        }
    }
}
