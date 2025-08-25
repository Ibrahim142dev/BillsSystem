using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BillsSystem.DAL.Entities
{
    public class Item
    {
        [Key]
        public int Id { get; set; }
        [StringLength(50)]
        public string Name { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal BuyingPrice { get; set; }
        public int CompanyId { get; set; }
        [ForeignKey(nameof(CompanyId))]
        public Company Company { get; set; }
        public int TypeId { get; set; }
        [ForeignKey(nameof(TypeId))]
        public Typee TypeName { get; set; }

        public List<SalesInvoice> salesInvoices { get; set; }
    }
}
