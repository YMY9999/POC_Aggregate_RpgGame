using Microsoft.EntityFrameworkCore;
using RpgGame.Domain.Events;
using RpgGame.Domain.Exceptions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RpgGame.Domain.Aggregates
{
    [Table("Characters")]
    public class Character : AggregateRoot
    {
        [Key]
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        [Precision(18, 2)]
        public decimal MaxWeightCapacity { get; private set; }
        public int MaxInventorySlots { get; private set; }


        private readonly List<InventoryItem> _inventory = new();
        [ForeignKey("CharacterId")]
        [BackingField(nameof(_inventory))]
        public IReadOnlyCollection<InventoryItem> Inventory => _inventory.AsReadOnly();

        private Character() { }

        public Character(string name, decimal maxWeightCapacity, int maxInventorySlots)
        {
            Id = Guid.NewGuid();
            Name = name;
            MaxWeightCapacity = maxWeightCapacity;
            MaxInventorySlots = maxInventorySlots;
        }

        public void PickUpItem(Guid itemId, string itemName, decimal itemWeight)
        {
            if (_inventory.Count >= MaxInventorySlots)
                throw new DomainException($"{Name}'s inventory is full. Cannot carry more than {MaxInventorySlots} items.");

            var currentWeight = _inventory.Sum(i => i.Weight);
            if (currentWeight + itemWeight > MaxWeightCapacity)
                throw new DomainException($"This item is too heavy. {Name} is overloaded.");

            if (_inventory.Any(i => i.Name == itemName))
                throw new DomainException("You already have this exact item in your inventory.");

            _inventory.Add(new InventoryItem(itemId, itemName, itemWeight));

            AddDomainEvent(new ItemPickedUpDomainEvent(Id, Name, itemName));
        }

        public void DropItem(Guid itemId)
        {
            var item = _inventory.SingleOrDefault(i => i.Id == itemId)
                ?? throw new DomainException("You do not have this item in your inventory.");

            _inventory.Remove(item);
        }



    }
}
