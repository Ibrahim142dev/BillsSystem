using System.ComponentModel.DataAnnotations;
using BillsSystem.DAL.Entities;

namespace BillsSystem.Models
{
    public class CompanyVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "COMPANY NAME is Required")]
        [MaxLength(100, ErrorMessage = "Max Len 100")]
        [MinLength(5, ErrorMessage = "min Len 5")]
        public string Name { get; set; }
    }
}
