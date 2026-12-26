using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebComplejoDeportivo_MCV.Data;
using WebComplejoDeportivo_MCV.Models;
using WebComplejoDeportivo_MCV.Models.ViewModels;

namespace WebComplejoDeportivo_MCV.Controllers
{
    public class ComplejoController : Controller
    {
        // GET: ComplejoController

        private readonly ComplejoDbContext _complejoDbContext;
        private readonly UserManager<Usuario> _userManager;

        public ComplejoController( ComplejoDbContext complejoDbContext,UserManager<Usuario> userManager)
        {
            _complejoDbContext = complejoDbContext;
            _userManager = userManager;
        }

        public ActionResult Index()
        {
            PerfilComplejoViewModel perfilComplejoViewModel = new PerfilComplejoViewModel();

            return View(perfilComplejoViewModel);
        }

        public IActionResult VistaMiPerfil()
        {


            return View("MiPerfil");
        }

        public async Task<IActionResult> ListaComplejo() 
        { 
           var complejo = await _complejoDbContext.Complejos.ToListAsync();



            return View("VistaComplejoDesarrollador", complejo);
        
        
        
        
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(PerfilComplejoViewModel model)
        {

            var complejoid = await _userManager.GetUserAsync(User);


            if (complejoid == null)
            {


                return Unauthorized();
            }

            var complejo = await _complejoDbContext.Complejos.FirstOrDefaultAsync(c => c.Id == complejoid.ComplejoId);


            if(complejo == null)
            {

                return NotFound();

            }



            





            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<ActionResult> Create(PerfilComplejoViewModel model)
        {

            if (model == null)
            {

                return NotFound();
            }

            try
            {

            var PerfilComplejo = await _userManager.GetUserAsync(User);


            var complejo = await _complejoDbContext.Complejos.FirstOrDefaultAsync(c => c.Id == PerfilComplejo.ComplejoId);
            
                 complejo.NombreComercial = model.NombreComercial;
                complejo.Direccion = model.Direccion;
                complejo.Ubicacion = model.Ubicacion;
                complejo.Activo = model.Activo;


         
            await _complejoDbContext.SaveChangesAsync();

            }
            catch (Exception)
            {

                throw;
            }




            return BadRequest("Index");





           
        }

        // POST: ComplejoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

 

        // POST: ComplejoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ComplejoController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ComplejoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
