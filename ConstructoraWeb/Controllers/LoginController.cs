using Microsoft.AspNetCore.Mvc;
using ConstructoraWeb.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ConstructoraWeb.Controllers
{
    public class LoginController : Controller
    {
        private readonly ProyectofinalContext _context;

        public LoginController(ProyectofinalContext context)
        {
            _context = context;
        }

        // GET: login
        public IActionResult Index()
        {
            return View();
        }

        // POST: login
        [HttpPost]
        public async Task<IActionResult> Index(string Usuario, string Contrasena)
        {
            if (string.IsNullOrWhiteSpace(Usuario) || string.IsNullOrWhiteSpace(Contrasena))
            {
                ViewBag.Error = "Debe ingresar usuario y contraseña.";
                return View();
            }

            //valida en la base de datos
            var user = _context.Usuarios
                .FirstOrDefault(u => u.Usuario1 == Usuario && u.Contrasena == Contrasena);

            if (user == null)
            {
                ViewBag.Error = "Usuario o contraseña incorrectos.";
                return View();
            }

           
            HttpContext.Session.SetString("Usuario", user.Usuario1);
            HttpContext.Session.SetString("Rol", user.Rol);

            //  cookie de autenticacion
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Usuario1),
                new Claim(ClaimTypes.Role, user.Rol)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                new AuthenticationProperties { IsPersistent = true }
            );

            // indica a donde va el usuario 
            if (user.Rol == "Administrador")
                return RedirectToAction("Index", "Home");
            else
                return RedirectToAction("Index", "ClientesInicio");
        }
    }
}
