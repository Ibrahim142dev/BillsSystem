using System.ComponentModel.DataAnnotations;

namespace BillsSystem.Models
{
    public class UnitVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "UNIT NAME IS REQUIRED")]
        public string Name { get; set; }
    }
}
