using AutoMapper;
using BillsSystem.DAL.DataBase;
using BillsSystem.DAL.Entities;
using BillsSystem.Models;

namespace BillsSystem.BLL.Reposatory.ClientR
{
    public class ClientRepo : IClientRepo
    {
        private readonly DbContainer db;
        private readonly IMapper mapper;

        public ClientRepo(DbContainer db , IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        public bool GetByName(string name)
        {
            return db.Clients.Any(u => u.Name.ToLower() == name.ToLower());

        }

        public void Create(ClientVM model)
        {
           var data = mapper.Map<Client>(model);
           db.Clients.Add(data);
           db.SaveChanges();
        }

        public int GetNextClientNumber()
        {
            var lastId = db.Clients.OrderByDescending(x => x.Id).Select(x => x.Id).FirstOrDefault();
            return lastId + 1;
        }


        public List<ClientVM> GetAll()
        {
            var data = db.Clients.ToList();
            var res = mapper.Map<List<ClientVM>>(data);

            return res;
        }

        public ClientVM Getbyid(int id)
        {
            var data = db.Clients.Where(x => x.Id == id).FirstOrDefault();
            var res = mapper.Map<ClientVM>(data);
            return res;
        }

        public void Edit(ClientVM model)
        {
            var data = db.Clients.Find(model.Id);
            data.Name = model.Name;
            data.Phone = model.Phone;
            data.Address = model.Address;
            //db.Clients.Update(data);
            db.SaveChanges();
        }

        public void Delete(ClientVM model)
        {
            var data = db.Clients.Find(model.Id);
            db.Clients.Remove(data);
            db.SaveChanges();
        }
    }
}
