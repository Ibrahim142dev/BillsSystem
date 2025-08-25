using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BillsSystem.DAL.Entities;

namespace BillsSystem.Models
{
    public class SalesInvoiceVM
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required(ErrorMessage = "BILL DATE is Required")]
        [DataType(DataType.Date)]
        public DateTime BillDate { get; set; }
        [Required(ErrorMessage ="CLIENT NAME is Required")]
        public int ClientId { get; set; }
        public List<ClientVM> ClientsList { get; set; } 
        [Required(ErrorMessage = "Item NAME is Required")]
        public int ItemId { get; set; }
        public List<ItemVM> ItemsList { get; set; }     

        [Required(ErrorMessage = "Quantity is required")]
        [Range(0.0001, double.MaxValue, ErrorMessage = "Quantity must be greater than zero")]
        public decimal Quantity { get; set; }

        public decimal SellingPrice { get; set; }



        public decimal BillsTotal { get; set; } // Read-only في الواجهة

        [Range(0, double.MaxValue, ErrorMessage = "Percentage discount Must be Greater than or equal Zero")]
        public decimal PercentageDiscount { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Value discount Must be Greater than or equal Zero")]
        public decimal ValueDiscount { get; set; }

        public decimal TheNet { get; set; } // Read-only في الواجهة

        [Range(0, double.MaxValue, ErrorMessage = "Paid Up Must be Greater than or equal Zero")]
        public decimal PaidUp { get; set; }

        public decimal TheRest { get; set; } // Read-only في الواجهة
    }
}
