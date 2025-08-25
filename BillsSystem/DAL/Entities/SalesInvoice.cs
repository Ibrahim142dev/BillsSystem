using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BillsSystem.DAL.Entities
{
    public class SalesInvoice
    {
        public int Id { get; set; }
        public DateTime BillDate { get; set; }
        public int ClientId { get; set; }
        [ForeignKey(nameof(ClientId))]
        public Client? ClientName { get; set; }
        [Required]
        public int ItemId { get; set; }  
        public Item? Item { get; set; }

        [Range(0.0001, double.MaxValue)]
        public decimal Quantity { get; set; }

        [Range(0, double.MaxValue)]
        public decimal SellingPrice { get; set; }



        public decimal BillsTotal { get; set; } // سيتم حسابها تلقائياً

        [Range(0, double.MaxValue, ErrorMessage = "Percentage discount Must be Greater than or equal Zero")]
        public decimal PercentageDiscount { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Value discount Must be Greater than or equal Zero")]
        public decimal ValueDiscount { get; set; }

        public decimal TheNet { get; set; } // سيتم حسابها تلقائياً

        [Range(0, double.MaxValue, ErrorMessage = "Paid Up Must be Greater than or equal Zero")]
        public decimal PaidUp { get; set; }

        public decimal TheRest { get; set; } // سيتم حسابها تلقائياً
    }
}
