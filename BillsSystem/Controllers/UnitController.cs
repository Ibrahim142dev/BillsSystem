using BillsSystem.BLL.Reposatory.UnitR;
using BillsSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace BillsSystem.Controllers
{
    public class UnitController : Controller
    {
        private readonly IUnitRepo repo;

        public UnitController(IUnitRepo repo)
        {
            this.repo = repo;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(UnitVM model)
        {
            if (!ModelState.IsValid)
            {

                return View(model);
            }


            if (repo.GetByName(model.Name))
            {
                ModelState.AddModelError("Name", "Unit name already exists.");
                return View(model);
            }

            repo.Create(model);
            return RedirectToAction("ViewUnits");
        }

        [HttpGet]
        public IActionResult ViewUnits()
        {
            var data = repo.GetAll();
            return View(data);
        }

        public IActionResult Edit(int id)
        {
            var data = repo.Getbyid(id);
            return View(data);
        }
        [HttpPost]
        public IActionResult Edit(UnitVM model) /* the new way with core */
        {
            if (ModelState.IsValid)
            {
                repo.Edit(model);
                return RedirectToAction("ViewUnits");
            }

            return View(model);
        }

        public IActionResult Delete(int id)
        {
            var data = repo.Getbyid(id);
            return View(data);
        }
        [HttpPost]

        public IActionResult Delete(UnitVM model) /* the new way with core */
        {
            repo.Delete(model);
            return RedirectToAction("ViewUnits");
        }
    }
}
