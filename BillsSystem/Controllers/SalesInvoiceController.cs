using BillsSystem.BLL.Reposatory.SalesInvoiceRepo;
using BillsSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace BillsSystem.Controllers
{
    public class SalesInvoiceController : Controller
    {
        private readonly ISalesInvoiceRepo repo;

        public SalesInvoiceController(ISalesInvoiceRepo repo)
        {
            this.repo = repo;

        }

        public IActionResult Index()
        {
            var model = new SalesInvoiceVM
            {
                Id = repo.GetNextBillNumber(),
                ClientsList = repo.GetClients(),
                ItemsList = repo.GetItems()
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult Index(SalesInvoiceVM model)
        {
            //if (!ModelState.IsValid)
            //{
            //    model.ClientsList = repo.GetClients();
            //    model.ItemsList = repo.GetItems();
            //    model.Id = repo.GetNextBillNumber();
            //    return View(model);
            //}

            //repo.Create(model);
            //return RedirectToAction("Index");
            model.ClientsList = repo.GetClients();
            model.ItemsList = repo.GetItems();
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            repo.Create(model);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult GetSellingPrice(int itemId)
        {
            var price = repo.GetItemSellingPrice(itemId);
            return Json(price);
        }
    }
}
