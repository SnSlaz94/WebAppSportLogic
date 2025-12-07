using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppSportLogic.Models;
using Microsoft.AspNetCore.Authorization;

[AllowAnonymous]
public class AuthController : Controller
{
    private readonly SportlogicContext _context;

    public AuthController(SportlogicContext context)
    {
        _context = context;
    }

    // GET: /Auth/Register (Muestra el formulario de registro)
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    // POST: /Auth/Register (Procesa el nuevo registro)
    [HttpPost]
    public async Task<IActionResult> Register(Usuario usuario)
    {
        // 1. Validar campos requeridos y formato (ModelState.IsValid)
        if (ModelState.IsValid)
        {
            // 2. Verificar unicidad del Email
            if (await _context.Usuarios.AnyAsync(u => u.Email == usuario.Email))
            {
                ModelState.AddModelError("Email", "Este email ya está registrado.");
                return View(usuario);
            }

            // 3. Establecer Rol por Defecto (EJEMPLO: Jugador)
            // **IMPORTANTE**: Define un rol seguro por defecto para el registro público.
            usuario.Rol = "Jugador";

            // 4. Agregar y guardar en DB
            _context.Add(usuario);
            await _context.SaveChangesAsync();

            // 5. Redirigir al login para que inicie sesión con su nueva cuenta
            return RedirectToAction(nameof(Login));
        }

        // Si la validación falla, recargar el formulario
        return View(usuario);
    }


    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity.IsAuthenticated) return RedirectToAction("Index", "Home");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        var usuario = await _context.Usuarios
                                     .FirstOrDefaultAsync(u => u.Email == email);

        if (usuario == null || usuario.Password != password)
        {
            ModelState.AddModelError("", "Credenciales inválidas.");
            return View();
        }

        // Crear Claims: Nombre, ID y Rol
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nombre),
            new Claim(ClaimTypes.Role, usuario.Rol)
        };

        var claimsIdentity = new ClaimsIdentity(
            claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity));

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }
}