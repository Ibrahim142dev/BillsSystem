using Microsoft.AspNetCore.Mvc;

using BillsSystem.DAL.DataBase;
using AutoMapper;
using BillsSystem.DAL.Entities;
using BillsSystem.Models;
using BillsSystem.BLL.Reposatory.CopmanyR;
using BillsSystem.BLL.Reposatory.CompanyTypeR;

namespace BillsSystem.Controllers
{
    public class TypeeController : Controller
    {
        private readonly ITypeeRepo repo;


        public TypeeController(ITypeeRepo repo)
        {
            this.repo = repo;
        }
        public IActionResult Index()
        {
            var data = repo.GetCompany();
            return View(data);
        }
        [HttpPost]
        public IActionResult Index(TypeeVM model)
        {
            if (!ModelState.IsValid)
            {
                model.Companies = repo.GetCompany().Companies;
                return View("Index", model);
            }

            if (repo.TypeNameExists(model.TypeName))
            {
                model.Companies = repo.GetCompany().Companies;
                ModelState.AddModelError("TypeName", "Type name already exists for this company.");
                return View("Index", model);
            }

            repo.Create(model);
            return RedirectToAction("ViewTypes");
        }

        [HttpGet]
        public IActionResult ViewTypes()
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
        public IActionResult Edit(TypeeVM model) /* the new way with core */
        {
            if (ModelState.IsValid)
            {
                repo.Edit(model);
                return RedirectToAction("ViewTypes");
            }

            return View(model);
        }

        public IActionResult Delete(int id)
        {
            var data = repo.Getbyid(id);
            return View(data);
        }
        [HttpPost]

        public IActionResult Delete(TypeeVM model) /* the new way with core */
        {
            repo.Delete(model);
            return RedirectToAction("ViewTypes");
        }

    }
}
