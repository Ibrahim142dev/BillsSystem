using BillsSystem.DAL.Entities;
using BillsSystem.Models;

namespace BillsSystem.BLL.Reposatory.CompanyTypeR
{
    public interface ITypeeRepo
    {
        TypeeVM GetCompany();
        void Create(TypeeVM model);
        bool TypeNameExists(string typeName);
        public List<TypeeVM> GetAll();

        TypeeVM Getbyid(int id);
        void Edit(TypeeVM model);
        void Delete(TypeeVM model);
    }
}
