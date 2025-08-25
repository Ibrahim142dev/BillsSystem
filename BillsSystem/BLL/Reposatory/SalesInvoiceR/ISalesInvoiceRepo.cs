using BillsSystem.Models;

namespace BillsSystem.BLL.Reposatory.SalesInvoiceRepo
{
    public interface ISalesInvoiceRepo
    {
        int GetNextBillNumber();
        List<ClientVM> GetClients();
        List<ItemVM> GetItems();
        decimal GetItemSellingPrice(int itemId);
        void Create(SalesInvoiceVM model);
    }
}
