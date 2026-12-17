using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebComplejoDeportivo_MCV.Models.ViewModels;

namespace WebComplejoDeportivo_MCV.Controllers
{
    public class ComplejoController : Controller
    {
        // GET: ComplejoController
        public ActionResult Index()
        {
            PerfilComplejoViewModel perfilComplejoViewModel = new PerfilComplejoViewModel();

            return View(perfilComplejoViewModel);
        }

        // GET: ComplejoController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ComplejoController/Create
        public ActionResult Create()
        {
            return View();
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

        // GET: ComplejoController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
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
