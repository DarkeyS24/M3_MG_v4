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
    public class DoseProdutosController : Controller
    {
        private readonly Sessao3 _context;

        public DoseProdutosController(Sessao3 context)
        {
            _context = context;
        }

        public class DoseProdutoDTO 
        {
            public int ClienteId { get; set; }

            public int ProdutoId { get; set; }

            public DateTime DataHoraDose { get; set; }
        }

        // POST: DoseProdutos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DoseProdutoDTO doseProduto)
        {
            if (doseProduto != null)
            {
                DoseProduto dose = new DoseProduto
                {
                    ClienteId = doseProduto.ClienteId,
                    ProdutoId = doseProduto.ProdutoId,
                    DataHoraDose = doseProduto.DataHoraDose
                };

                _context.Add(dose);
                await _context.SaveChangesAsync();
                return Ok(dose);
            }
            return BadRequest();
        }
    }
}
