using BillsSystem.DAL.Entities;
using BillsSystem.Models;

namespace BillsSystem.BLL.Reposatory.CopmanyR
{
    public interface ICompanyRepo
    {
        List<CompanyVM> GetsAll();
        void create(CompanyVM model);
        bool GetByName(string name);
        IEnumerable<Company> GetAll();
        CompanyVM Getbyid(int id);
        void Edit(CompanyVM model);
        void Delete(CompanyVM model);

    }
}
