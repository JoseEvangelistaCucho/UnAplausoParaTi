using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using UnAplausoParaTi.Application.Common;
using UnAplausoParaTi.Application.Sesion.Queries;
using UnAplausoParaTi.Infraestructure;
using UnAplausoParaTi.Logger;
using UnAplausoParaTi.Models;

using SClaim = System.Security.Claims.Claim;
using System.Security.Claims; 




namespace UnAplausoParaTi.Controllers
{
    public class LoginController : ApiControllerBase
    {
        private readonly Log _logger;

        public LoginController(Log log)
        {
            _logger = log;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ValidarSesion(UserQuery request)
        {
            Respuesta<string> respuesta = new Respuesta<string>();
            try
            {
                _logger.LogInformation("Login - ValidarSesion: INIT");


                if (respuesta.IdRespuesta == 0)
                {
                    // 1) Validar credenciales (BD/Oracle/lo que uses)
                    DatosUsuario empleado = new DatosUsuario()
                    {
                        Apellidos="prueba",
                        Rol ="ADMINISTRADOR",
                        Nombre = "Jose"
                    };

                    // 2) Construir claims
                    var claims = new List<SClaim>
                                {
                                    new SClaim(ClaimTypes.NameIdentifier, empleado.Nombre.ToString()),
                                    new SClaim(ClaimTypes.Name, empleado.Nombre),
                                    //new Claim(ClaimTypes.Email, empleado.Email ?? ""),
                                    new SClaim(ClaimTypes.Role, empleado.Rol),
                                    new SClaim("permiso", "aplaudir")
                                };
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);

                    // 3) Emitir cookie
                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        principal,
                        new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8) });

                    respuesta.Detalle = Url.Action("Index", "Home");
                }
            }
            catch(Exception ex)
            {
                respuesta.IdRespuesta = 99;
                respuesta.Mensaje = MensajeError.ErrorGeneral;

                _logger.LogError("ERROR Login - ValidarSesion: "+ ex.ToString());
            }
            return Json(new { respuesta });
        }

    }
}
