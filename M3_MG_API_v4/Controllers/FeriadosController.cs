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
    public class FeriadosController : Controller
    {
        private readonly Sessao3 _context;

        public FeriadosController(Sessao3 context)
        {
            _context = context;
        }

        [HttpGet]
        // GET: Feriados
        public async Task<IActionResult> Index()
        {
            return Ok(_context.Feriados.ToList());
        }
    }
}
