using MediatR;
using RpgGame.Application.DTOs;

namespace RpgGame.Application.Queries
{
    public record GetCharacterInventoryQuery(Guid CharacterId) : IRequest<CharacterInventoryDto>;

}
