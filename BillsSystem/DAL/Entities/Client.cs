using System.ComponentModel.DataAnnotations;

namespace BillsSystem.DAL.Entities
{
    public class Client
    {
        [Key]
        public int Id { get; set; }
        [StringLength(100)]
        public string Name { get; set; }
        [StringLength(14)]  
        public string Phone { get; set; }
        [StringLength(100)]
        public string Address { get; set; }
    }
}
