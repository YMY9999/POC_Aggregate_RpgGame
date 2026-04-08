namespace RpgGame.Application.DTOs
{
    public record ItemDto(Guid ItemId, string Name, decimal Weight);

    public record CharacterInventoryDto(
        Guid CharacterId,
        string Name,
        decimal CurrentWeight,
        decimal MaxWeight,
        int SlotsUsed,
        int MaxSlots,
        List<ItemDto> Items);
}
