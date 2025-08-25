using AutoMapper;
using BillsSystem.BLL.Reposatory.UnitR;
using BillsSystem.DAL.DataBase;
using BillsSystem.DAL.Entities;
using BillsSystem.Models;

namespace BillsSystem.BLL.Reposatory.UnitRepo
{
    public class UnitRepo : IUnitRepo
    {
        private readonly DbContainer db;
        private readonly IMapper mapper;

        public UnitRepo(DbContainer db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        public void Create(UnitVM Unitname)
        {
            var data = mapper.Map<Unit>(Unitname);
            db.Units.Add(data);
            db.SaveChanges();
        }

        public bool GetByName(string name)
        {
            return db.Units.Any(u => u.Name.ToLower() == name.ToLower());
        }

        public List<UnitVM> GetAll()
        {
            var data = db.Units.ToList();
            var res = mapper.Map<List<UnitVM>>(data);
            return res;
        }

        public UnitVM Getbyid(int id)
        {
            var data = db.Units.Where(x => x.Id == id).FirstOrDefault();
            var res = mapper.Map<UnitVM>(data);
            return res;
        }

        public void Edit(UnitVM model)
        {
            var data = db.Units.Find(model.Id);
            data.Name = model.Name;
            db.Units.Update(data);
            db.SaveChanges();
        }

        public void Delete(UnitVM model)
        {
            var data = db.Units.Find(model.Id);
            db.Units.Remove(data);
            db.SaveChanges();
        }
    }
}
