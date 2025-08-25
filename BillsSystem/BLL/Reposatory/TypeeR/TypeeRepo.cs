using AutoMapper;
using BillsSystem.BLL.Reposatory.CompanyTypeR;
using BillsSystem.DAL.DataBase;
using BillsSystem.DAL.Entities;
using BillsSystem.Models;
using Microsoft.EntityFrameworkCore;

using BillsSystem.BLL.Reposatory.Typeee;

namespace BillsSystem.BLL.Reposatory.Typeee
{
    public class TypeeRepo : ITypeeRepo
    {
        private readonly DbContainer db;
        private readonly IMapper mapper;

        public TypeeRepo(DbContainer db , IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }
        public TypeeVM GetCompany()
        {
            var data = db.companies.ToList();
            var res = mapper.Map<List<CompanyVM>>(data);
            //return res;
            return new TypeeVM
            {
                Companies = res
            };
        }


        public void Create(TypeeVM model)
        {

                var data = mapper.Map<Typee>(model);                db.typees.Add(data);
                db.SaveChanges();
            
        }

        public bool TypeNameExists(string typeName)
        {
            var data = db.typees.Where(x => x.TypeName.ToLower() == typeName.ToLower()).FirstOrDefault();
            return data != null;
        }

        public List<TypeeVM> GetAll()
        {
            var data = db.typees
                .Include(x => x.Companies)
                .Select(x => new TypeeVM 
                {
                    Id = x.Id,
                    CompanyName = x.Companies.Name, 
                    TypeName = x.TypeName   
                })
                .ToList();

            return data;
        }

        public TypeeVM Getbyid(int id)
        {
            var data = db.typees.Where(x => x.Id == id).FirstOrDefault();
            var res = mapper.Map<TypeeVM>(data);
            return res;
        }

        public void Edit(TypeeVM model)
        {
            var data = db.typees.Find(model.Id);
            data.TypeName = model.TypeName;
            data.CompanyId = model.CompanyId;
            db.typees.Update(data);
            db.SaveChanges();
        }

        public void Delete(TypeeVM model)
        {
            var data = db.typees.Find(model.Id);
            db.typees.Remove(data);
            db.SaveChanges();
        }
    }
}
