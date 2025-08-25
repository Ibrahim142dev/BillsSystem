using BillsSystem.DAL.Entities;
using BillsSystem.Models;

namespace BillsSystem.BLL.Reposatory.ClientR
{
    public interface IClientRepo
    {
        void Create(ClientVM model);
        bool GetByName(string name);
        int GetNextClientNumber();
        public List<ClientVM> GetAll();

        ClientVM Getbyid(int id);
        void Edit(ClientVM model);
        void Delete(ClientVM model);

    }
}
