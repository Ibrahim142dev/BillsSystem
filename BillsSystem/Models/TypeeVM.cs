using System.ComponentModel.DataAnnotations;
using BillsSystem.DAL.Entities;

namespace BillsSystem.Models
{
    public class TypeeVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "TYPE NAME is Required")]
        public string TypeName { get; set; }
        [Required(ErrorMessage = "Company NAME is Required")]
        public int CompanyId { get; set; }
        public List<CompanyVM>? Companies { get; set; }
        public string CompanyName { get; set; }


    }
}

