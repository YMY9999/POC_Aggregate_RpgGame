using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RpgGame.Domain.Aggregates
{
    [Table("InventoryItems")]
    public class InventoryItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        [Precision(18, 2)]
        public decimal Weight { get; private set; }

        private InventoryItem() { }

        internal InventoryItem(Guid id, string name, decimal weight)
        {
            Id = id;
            Name = name;
            Weight = weight;
        }
    }
}
