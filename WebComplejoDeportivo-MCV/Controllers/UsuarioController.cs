using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Primitives;
using Microsoft.Identity.Client.NativeInterop;
using System.Runtime.CompilerServices;
using WebComplejoDeportivo_MCV.Data;
using WebComplejoDeportivo_MCV.Models;
using WebComplejoDeportivo_MCV.Models.ViewModels;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;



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
         
            
            return View("CrearUsuario");



        }

        public async Task<ActionResult> ListaUsuario()
        {



            var usuario = await _usermanager.Users.Include(u=>u.Rol).Include(u=>u.Complejo).Where(u => u.Activo == true ).Where(u=> u.Rol.Nombre  == "Admin" || u.Rol.Nombre == "Empleado" || u.Rol.Nombre=="Desarrollador").ToListAsync();

           



            return View(usuario);

        }

        // GET: UsuarioController/Details/5
        [HttpGet]
     
        public async Task<ActionResult> ReestablecerUsuario()
        {
            var usuario = await _usermanager.Users.Include(u=> u.Rol).Include(u=>u.Complejo).Where(u=>u.Activo == false).ToListAsync();




            return View("ReestablecerUsuario",usuario);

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
                usuario.Complejo.Nombre = model.NombreComplejo;
                usuario.Complejo.Slug = model.Slug;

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

            TempData["MensajeExitoso"] = "UsuarioCreado Exitosamente";
            return RedirectToAction("Index");
        }

   

        // GET: UsuarioController/Edit/5
        public async Task<ActionResult> Edit(string id)
        {
            var usuario = await _usermanager.Users.Include(u => u.Rol).Include(u => u.Complejo).Where(u => u.Id == id).FirstOrDefaultAsync();

            if(usuario == null)
            {
                return NotFound();
            }

            ModificarUsuarioViewModel model = new ModificarUsuarioViewModel();
            model.Id = usuario.Id;
            model.Nombre = usuario.Nombre;
            model.Apellido = usuario.Apellido;
            model.Email = usuario.Email;
            model.RolId = usuario.RolId;
            model.ComplejoId = usuario.ComplejoId;
            model.NombreRol = usuario.Rol.Nombre;
            model.NombreComplejo = usuario.Complejo?.Nombre;

            ViewBag.Roles= new SelectList(_complejoDbContext.Roles,"Id","Nombre");
            ViewBag.Complejos = new SelectList(_complejoDbContext.Complejos, "Id", "Nombre");


            return View("ModificarUsuario",model);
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


        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<ActionResult>ModificarUsuario(ModificarUsuarioViewModel model)
        { 

            if(model == null)
            {

                return NotFound();
            }


            var usuario = await _usermanager.FindByIdAsync(model.Id);
            

            if(usuario == null) NotFound();


            usuario.Nombre = model.Nombre;
            usuario.Apellido = model.Apellido;
            usuario.Email = model.Email;

            usuario.ComplejoId = model.ComplejoId;

            usuario.RolId = model.RolId;

            var respuesta = await _usermanager.UpdateAsync(usuario);

            if (respuesta.Succeeded)
            {

                TempData["Mensaje"] = "Usuario modificado con éxito";

                return RedirectToAction("Edit", new { id = usuario.Id });

            }

            return BadRequest("no se pudo eliminar");
           
            


       


        }

        public async Task<ActionResult> Reestablecer()
        {



            return View();
        }

     
    }
}
