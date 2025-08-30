using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using M3_MG_API_v4.Context;
using M3_MG_API_v4.Models;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;

namespace M3_MG_API_v4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : Controller
    {
        private readonly Sessao3 _context;

        public UsuariosController(Sessao3 context)
        {
            _context = context;
        }

        public class UserAuth 
        {
            public string CPF { get; set; } 
            public string Senha { get; set; } 
        }

        [HttpPost("IsCpf")]
        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(string cpf)
        {
            if (cpf == null)
            {
                return Ok(true);
            }

            var usuario = await _context.Usuarios
                .Include(u => u.IdNavigation)
                .FirstOrDefaultAsync(m => m.Login == cpf);
            if (usuario != null)
            {
                return Ok(true);
            }

            return Ok(false);
        }


        [HttpPost("IsUser")]
        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(UserAuth user)
        {
            if (user == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios
                .Include(u => u.IdNavigation)
                .FirstOrDefaultAsync(m => m.Login == user.CPF && m.SenhaHash == user.Senha);
            if (usuario == null)
            {
                return NotFound();
            }

            return Ok(usuario);
        }

        public class UsuarioDTO 
        {
            public string Login { get; set; } = null!;

            public string SenhaHash { get; set; } = null!;

            public string Perfil { get; set; } = null!;
        }

        // POST: Usuarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public async Task<IActionResult> Create(UsuarioDTO usuario)
        {
            if (usuario != null)
            {
                Usuario user = new Usuario 
                {
                    Login = usuario.Login,
                    SenhaHash = usuario.SenhaHash,
                    Perfil = usuario.Perfil
                };

                _context.Add(user);
                await _context.SaveChangesAsync();
                return Ok(user);
            }
            return BadRequest();
        }
    }
}
