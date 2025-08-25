using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace BillsSystem.DAL.Entities
{
    public class Company
    {
        [Key]
        public int Id { get; set; }
        [StringLength(100)]
        public string Name { get; set; }
        public virtual List<Typee> TypeName { get; set; }
        public virtual List<Item> Items { get; set; }
    }
}
