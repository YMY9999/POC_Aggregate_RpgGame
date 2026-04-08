using MediatR;

namespace RpgGame.Application.Commands
{
    public record PickUpItemCommand(
        Guid CharacterId,
        Guid ItemId,
        string ItemName,
        decimal ItemWeight) : IRequest;

}
