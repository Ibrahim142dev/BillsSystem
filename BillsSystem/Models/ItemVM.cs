using System.ComponentModel.DataAnnotations;
using BillsSystem.DAL.Entities;

namespace BillsSystem.Models
{
    public class ItemVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "ITEM NAME is Required")]
        public string Name { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "SELLING PRICE must be greater than or equal 0")]
        public decimal SellingPrice { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "BUYING PRICE must be greater than or equal 0")]
        public decimal BuyingPrice { get; set; }
        [Required(ErrorMessage = "COMPANY NAME is Required")]
        public int CompanyId { get; set; }
        public List<CompanyVM>? Companies { get; set; }
        [Required(ErrorMessage = "Type NAME is Required")]
        public int TypeId { get; set; }
        public List<TypeeVM>? Typee { get; set; }

        public string? CompanyName { get; set; }
        public string? TypeName { get; set; }
    }
}
