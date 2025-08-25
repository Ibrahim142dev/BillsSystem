using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BillsSystem.Models
{
    public class ClientVM
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required(ErrorMessage = "CLIENT NAME is Required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "PHONE is Required")]
        //[RegularExpression(@"^\d{11,14}$"", ErrorMessage = "Phone must contain only digits")]
                [RegularExpression(@"^\d{11,14}$", ErrorMessage = "Phone must be between 11 and 14 digits")]

        public string Phone { get; set; }
        [Required(ErrorMessage = "Address is Required")]
        public string Address { get; set; }

    }
}
