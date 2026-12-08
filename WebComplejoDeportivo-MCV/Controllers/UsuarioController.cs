using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using WebComplejoDeportivo_MCV.Models;
using WebComplejoDeportivo_MCV.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using AspNetCoreGeneratedDocument;
using WebComplejoDeportivo_MCV.Models.ViewModels;
using Microsoft.Identity.Client.NativeInterop;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;



namespace WebComplejoDeportivo_MCV.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly UserManager<Usuario> _usermanager;
        private readonly ComplejoDbContext _complejoDbContext;

        

        public UsuarioController(UserManager<Usuario> userManager,ComplejoDbContext complejoDbContext)
        {
            _usermanager = userManager;
            _complejoDbContext = complejoDbContext;

        }



        // GET: UsuarioController
        public  ActionResult Index()
        {

            ViewBag.Roles = new SelectList(_complejoDbContext.Roles,"Id", "Nombre");
            ViewBag.Complejos = new SelectList(_complejoDbContext.Complejos, "Id", "Nombre");
            
            return View("CrearUsuario");



        }

        public async Task<ActionResult> ListaUsuario()
        {



            var usuario = await _usermanager.Users.Include(u=>u.Rol).Include(u=>u.Complejo).Where(u => u.Activo == true ).Where(u=> u.Rol.Nombre  == "Admin" || u.Rol.Nombre == "Empleado" || u.Rol.Nombre=="Desarrollador").ToListAsync();

           



            return View(usuario);

        }

        // GET: UsuarioController/Details/5
        public async Task<ActionResult> Details()
        {

            return View();

        }

        [HttpPost]
       [ValidateAntiForgeryToken]
        public async Task <ActionResult> CrearUsuario(CrearUsuarioViewModel model)
        {


            if (!ModelState.IsValid)
            {
                return View(model);
            }



            try
            {
             Usuario usuario = new Usuario();

            usuario.Nombre = model.Nombre; 
            usuario.Apellido = model.Apellido;
            usuario.Email = model.Email;
                usuario.UserName = model.Email;
        
            usuario.RolId = model.RolId;
            usuario.ComplejoId = model.ComplejoId;
            usuario.Activo = model.Activo;

             var crear = await _usermanager.CreateAsync(usuario,model.Password);

                if (!crear.Succeeded) 
                {
                    foreach (var item in crear.Errors)
                    {

                        ModelState.AddModelError("", item.Description);

                        return View(model);

                    }



                }

                



            }
            catch (Exception)
            {


                throw;
            }


            return RedirectToAction("Index");
        }

   

        // GET: UsuarioController/Edit/5
        public async Task<ActionResult> Edit(string id)
        {
            var usuario = await _usermanager.Users.Include(u => u.Rol).Include(u => u.Complejo).Where(u => u.Id == id).FirstAsync();

            if(usuario == null)
            {
                return NotFound();
            }


            return View("ModificarUsuario",usuario);
        }

      

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(string id)
        {
             var usuario = await _usermanager.FindByIdAsync(id);

            

            if(usuario == null)
            {
                return NotFound();


            }

            usuario.Activo= false;

           var resultado = await _usermanager.UpdateAsync(usuario);

            if (resultado.Succeeded)
            {

            return RedirectToAction("ListaUsuario");

            }

            return BadRequest("No se pudo eliminar");


        }

     
    }
}
