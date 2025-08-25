using AutoMapper;
using BillsSystem.DAL.DataBase;
using BillsSystem.DAL.Entities;
using BillsSystem.Models;

namespace BillsSystem.BLL.Reposatory.SalesInvoiceRepo
{
    public class SalesInvoiceRepo : ISalesInvoiceRepo
    {

        private readonly DbContainer db;
        private readonly IMapper mapper;

        public SalesInvoiceRepo(DbContainer db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        public int GetNextBillNumber()
        {
            var lastId = db.SalesInvoices.OrderByDescending(x => x.Id).Select(x => x.Id).FirstOrDefault();
            return lastId + 1;
        }
        public List<ItemVM> GetItems()
        {
            var data = db.Items.ToList();
            var res = mapper.Map<List<ItemVM>>(data);
            return res;
        }

        public List<ClientVM> GetClients()
        {
            var data = db.Clients.ToList();
            var res = mapper.Map<List<ClientVM>>(data);
            return res;
        }


        public decimal GetItemSellingPrice(int itemId)
        {
            var data = db.Items.FirstOrDefault(x => x.Id == itemId);
            if (data != null)
            {
                return data.SellingPrice;
            }
            else
            {
                return 0;

            }
        }

        public void Create(SalesInvoiceVM model)
        {
            var data = mapper.Map<SalesInvoice>(model);
            db.SalesInvoices.Add(data);
            try
            {
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }



    }
}
