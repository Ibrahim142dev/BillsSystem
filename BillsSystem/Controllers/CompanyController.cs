using AutoMapper;
using BillsSystem.BLL.Reposatory.CopmanyR;
using BillsSystem.DAL.DataBase;
using BillsSystem.DAL.Entities;
using BillsSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BillsSystem.Controllers
{
    public class CompanyController : Controller
    {
        private readonly ICompanyRepo repo;

        public CompanyController(ICompanyRepo repo)
        {
            this.repo = repo;

        }

        [HttpGet]

        public IActionResult Index()
        {
            //var data = repo.GetAll();
            return View();
        }

        [HttpPost]
        public IActionResult Index(CompanyVM model)
        {
            if (!ModelState.IsValid)
            {

                return View(model);
            }


            if (repo.GetByName(model.Name))
            {
                ModelState.AddModelError("Name", "Company name already exists.");
                return View(model);
            }
            repo.create(model);
            return RedirectToAction("ViewCompanies");
        }

        [HttpGet]
        public IActionResult ViewCompanies()
        {
            var data = repo.GetsAll();
            return View(data);
        }
        public IActionResult Edit(int id)
        {
            var data = repo.Getbyid(id);
            return View(data);
        }
        [HttpPost]
        public IActionResult Edit(CompanyVM model) /* the new way with core */
        {
            if (ModelState.IsValid)
            {
                repo.Edit(model);
                return RedirectToAction("ViewCompanies");
            }

            return View(model);
        }

        public IActionResult Delete(int id)
        {
            var data = repo.Getbyid(id);
            return View(data);
        }
        [HttpPost]

        public IActionResult Delete(CompanyVM model) /* the new way with core */
        {
            repo.Delete(model);
            return RedirectToAction("ViewCompanies");
        }
    }
}
