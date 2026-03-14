using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index()
        {
            return View(new Usuario());
        }

        [HttpPost]
        public ActionResult Index(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                // Simulamos una lista de usuarios (en producción esto vendría de una base de datos)
                var usuarios = new List<Usuario>();
                if (Session["Usuarios"] != null)
                {
                    usuarios = (List<Usuario>)Session["Usuarios"];
                }
                else
                {
                    // Usuario por defecto si no hay ninguno
                    usuarios.Add(new Usuario
                    {
                        NombreUsuario = "admin",
                        Contraseña = "admin123",
                        Rol = "Admin"
                    });
                    Session["Usuarios"] = usuarios;
                }

                var usuarioValido = usuarios.FirstOrDefault(
                    u => u.NombreUsuario == usuario.NombreUsuario &&
                         u.Contraseña == usuario.Contraseña
                );

                if (usuarioValido != null)
                {
                    Session["UsuarioActual"] = usuarioValido;
                    return RedirectToAction("Listar", "Medico");
                }
                else
                {
                    ModelState.AddModelError("", "Usuario o contraseña incorrectos");
                }
            }
            return View(usuario);
        }

        public ActionResult CerrarSesion()
        {
            Session["UsuarioActual"] = null;
            return RedirectToAction("Index");
        }
    }
}
public class VerificarSesionAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext filterContext)
    {
        var usuario = filterContext.HttpContext.Session["UsuarioActual"];

        if (usuario == null)
        {
            filterContext.Result = new RedirectResult("~/Login/Index");
        }

        base.OnActionExecuting(filterContext);
    }
}