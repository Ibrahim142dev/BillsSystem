using BillsSystem.DAL.Entities;
using BillsSystem.Models;

namespace BillsSystem.BLL.Reposatory.UnitR
{
    public interface IUnitRepo
    {
        void Create(UnitVM Unitname);
        bool GetByName(string name);
        public List<UnitVM> GetAll();

        UnitVM Getbyid(int id);
        void Edit(UnitVM model);
        void Delete(UnitVM model);

    }
}
