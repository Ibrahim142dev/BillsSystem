using AutoMapper;
using BillsSystem.DAL.DataBase;
using BillsSystem.DAL.Entities;
using BillsSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BillsSystem.BLL.Reposatory.ItemR
{
    public class ItemRepo : IItemRepo
    {

        private readonly DbContainer db;
        private readonly IMapper mapper;

        public ItemRepo(DbContainer db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }
        public bool SellingPrice(decimal SP)
        {
            return SP >= 0;
        }
        public bool BuyingPrice(decimal BP)
        {
            return BP >= 0;
        }

        public bool CompSPandBP(decimal SP , decimal BP)
        {
            return BP <= SP;
        }

        public void Create(ItemVM Itemname)
        {
            var data = mapper.Map<Item>(Itemname);
            db.Items.Add(data);
            db.SaveChanges();
        }

        public bool GetByName(string name)
        {
            return db.Items.Any(u => u.Name.ToLower() == name.ToLower());
        }
        
        public List<CompanyVM> GetCompany()
        {
           var data = db.companies.ToList();
           var res = mapper.Map<List<CompanyVM>>(data);
            return res;
        }

        public List<TypeeVM> GetTypee()
        {
            var data = db.typees.ToList();
            var res = mapper.Map<List<TypeeVM>>(data);
            return res;
        }

        public List<ItemVM> GetAll()
        {
            var data = db.Items
                .Include(x => x.Company)
                .Include(x => x.TypeName)
                .Select(x => new ItemVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    SellingPrice = x.SellingPrice,
                    BuyingPrice = x.BuyingPrice,
                    CompanyName = x.Company.Name, // عرض اسم الشركة
                    TypeName = x.TypeName.TypeName   // عرض اسم النوع
                })
                .ToList();

            return data;
        }

    }
}
