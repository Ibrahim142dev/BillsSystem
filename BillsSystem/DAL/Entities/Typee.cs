using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BillsSystem.DAL.Entities
{
    public class Typee
    {
        [Key]
        public int Id { get; set; }
        public string TypeName { get; set; }
        public int CompanyId { get; set; }
        [ForeignKey(nameof(CompanyId))]
        public virtual Company Companies { get; set; }
        public virtual List<Item> ItemsName { get; set; }

    }
}
