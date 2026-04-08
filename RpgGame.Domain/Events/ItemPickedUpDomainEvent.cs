namespace RpgGame.Domain.Events
{
    public record ItemPickedUpDomainEvent(
        Guid CharacterId,
        string CharacterName,
        string ItemName) : IDomainEvent;
}
