using BillsSystem.BLL.Reposatory.ClientR;
using BillsSystem.DAL.Entities;
using BillsSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace BillsSystem.Controllers
{
    public class ClientController : Controller
    {
        private readonly IClientRepo repo;

        public ClientController(IClientRepo repo)
        {
            this.repo = repo;
        }
        public IActionResult Index()
        {
            var model = new ClientVM
            {
                Id = repo.GetNextClientNumber()
            };
            return View(model);
        }
        [HttpPost]
        public IActionResult Index(ClientVM model)
        {
            if (!ModelState.IsValid)
            {

                return View(model);
            }
            if (repo.GetByName(model.Name))
            {
                ModelState.AddModelError("Name", "Client name already exists.");
                return View(model);
            }

            repo.Create(model);
            return RedirectToAction("ViewClients");
        }
        public IActionResult ViewClients()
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
        public IActionResult Edit(ClientVM model) /* the new way with core */
        {
            if (ModelState.IsValid)
            {
                repo.Edit(model);
                return RedirectToAction("ViewClients");
            }

            return View(model);
        }

        public IActionResult Delete(int id)
        {
            var data = repo.Getbyid(id);
            return View(data);
        }
        [HttpPost]

        public IActionResult Delete(ClientVM model) /* the new way with core */
        {
            repo.Delete(model);
            return RedirectToAction("ViewClients");
        }
    }
}
