using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace FuriaMusic.Auth;

// Cuentas de demostración. No hay tabla de usuarios: son tres cuentas fijas.
public record UsuarioDemo(
    string Correo,
    string Contrasena,
    string Nombre,
    string Rol,
    string Titulo,
    string Destino);

public static class UsuariosDemo
{
    public static readonly UsuarioDemo[] Lista =
    {
        new("admin@furia.mx",   "admin123",   "Admin Furia",      "Admin",   "Administrador",     "/inventario"),
        new("cliente@furia.mx", "cliente123", "Cliente de prueba", "Cliente", "Cliente",           "/tienda"),
        new("dueno@furia.mx",   "dueno123",   "Dueño de prueba",   "Dueno",   "Dueño de espacios", "/mis-espacios")
    };

    public static UsuarioDemo? Buscar(string? correo, string? contrasena)
    {
        if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrEmpty(contrasena))
            return null;

        return Lista.FirstOrDefault(u =>
            string.Equals(u.Correo, correo.Trim(), StringComparison.OrdinalIgnoreCase) &&
            string.Equals(u.Contrasena, contrasena, StringComparison.Ordinal));
    }
}

public static class AutenticacionExtensions
{
    public static void MapAutenticacion(this WebApplication app)
    {
        app.MapPost("/auth/login", async (
            HttpContext http,
            [FromForm] string? correo,
            [FromForm] string? contrasena) =>
        {
            var usuario = UsuariosDemo.Buscar(correo, contrasena);

            if (usuario is null)
                return Results.Redirect("/login?error=1");

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, usuario.Nombre),
                new(ClaimTypes.Email, usuario.Correo),
                new(ClaimTypes.Role, usuario.Rol),
                new("titulo", usuario.Titulo)
            };

            var identidad = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await http.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidad));

            return Results.Redirect(usuario.Destino);
        }).DisableAntiforgery();

        app.MapPost("/auth/logout", async (HttpContext http) =>
        {
            await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Redirect("/login");
        }).DisableAntiforgery();
    }
}
