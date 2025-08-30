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
    public class AtendimentoProdutosController : Controller
    {
        private readonly Sessao3 _context;

        public AtendimentoProdutosController(Sessao3 context)
        {
            _context = context;
        }

        [HttpGet("{id:int}")]
        // GET: AtendimentoProdutos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var atendimentoProduto = _context.AtendimentoProdutos
                .Include(a => a.Atendimento)
                .Include(a => a.Produto)
                .Where(m => m.Atendimento.ClienteId == id)
                .ToList();

            if (atendimentoProduto == null)
            {
                return NotFound();
            }

            return Ok(atendimentoProduto);
        }
    }
}
