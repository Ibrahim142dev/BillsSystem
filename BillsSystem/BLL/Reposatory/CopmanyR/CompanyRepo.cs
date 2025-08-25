using AutoMapper;
using BillsSystem.DAL.DataBase;
using BillsSystem.DAL.Entities;
using BillsSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace BillsSystem.BLL.Reposatory.CopmanyR
{
    public class CompanyRepo : ICompanyRepo
    {
        private readonly DbContainer db;
        private readonly IMapper mapper;

        public CompanyRepo(DbContainer db , IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        public void create(CompanyVM model )
        {
            var data = mapper.Map<Company>(model);
            db.companies.Add(data);
            db.SaveChanges();

        }

        public IEnumerable<Company> GetAll() => db.companies.ToList();

        public bool GetByName(string name)
        {
            return db.companies.Any(u => u.Name.ToLower() == name.ToLower());
        }

        public List<CompanyVM> GetsAll()
        {
            var data = db.companies.ToList();
            var res = mapper.Map<List<CompanyVM>>(data);
            return res;
        }

        public CompanyVM Getbyid(int id)
        {
            var data = db.companies.Where(x=> x.Id == id).FirstOrDefault();
            var res = mapper.Map<CompanyVM>(data);
            return res;
        }
        public void Edit(CompanyVM model)
        {
            var data = db.companies.Find(model.Id);
            data.Name = model.Name;
            db.companies.Update(data);
            db.SaveChanges();
        }

        public void Delete(CompanyVM model)
        {
            var data = db.companies.Find(model.Id);
            db.companies.Remove(data);
            db.SaveChanges();
        }
    }
}
