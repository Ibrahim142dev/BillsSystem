using BillsSystem.Models;

namespace BillsSystem.BLL.Reposatory.ItemR
{
    public interface IItemRepo
    {
        void Create(ItemVM Unitname);
        List<CompanyVM> GetCompany();
        List<TypeeVM> GetTypee();
        bool GetByName(string name);
        bool SellingPrice(decimal SP);
        bool BuyingPrice(decimal BP);
        bool CompSPandBP(decimal SP , decimal BP);
        public List<ItemVM> GetAll();

    }
}
