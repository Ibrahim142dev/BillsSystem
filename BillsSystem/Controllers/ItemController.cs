using BillsSystem.BLL.Reposatory.ItemR;
using BillsSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace BillsSystem.Controllers
{
    public class ItemController : Controller
    {
        private readonly IItemRepo repo;

        public ItemController(IItemRepo repo)
        {
            this.repo = repo;
        }
        public IActionResult Index()
        {
            var model = new ItemVM
            {
                Companies = repo.GetCompany(),
                Typee = repo.GetTypee()
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult Index(ItemVM model)
        {

            model.Companies = repo.GetCompany();
            model.Typee = repo.GetTypee();


            if (repo.GetByName(model.Name))
            {
                ModelState.AddModelError("Name", "Item name already exists.");
            }
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                ModelState.AddModelError("Name", "ITEM NAME is required.");
            }
            if (model.SellingPrice < 0)
            {
                ModelState.AddModelError("SellingPrice", "Selling Price must be greater than or equal to 0.");
            }
            if (model.BuyingPrice < 0)
            {
                ModelState.AddModelError("BuyingPrice", "Buying Price must be greater than or equal to 0.");
            }
            if (model.BuyingPrice > model.SellingPrice)
            {
                ModelState.AddModelError("BuyingPrice", "Buying Price must be less than or equal to Selling Price.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }
            

            repo.Create(model);
            return RedirectToAction("ViewItems");
        }

        [HttpGet]
        public IActionResult ViewItems()
        {
            var data = repo.GetAll();
            return View(data);
        }

    }
}
