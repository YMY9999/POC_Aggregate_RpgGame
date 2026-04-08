using MediatR;
using Microsoft.EntityFrameworkCore;
using RpgGame.Application.DTOs;
using RpgGame.Application.Interfaces;

namespace RpgGame.Application.Queries
{
    public class GetCharacterInventoryQueryHandler : IRequestHandler<GetCharacterInventoryQuery, CharacterInventoryDto>
    {
        private readonly IApplicationDbContext _dbContext;

        public GetCharacterInventoryQueryHandler(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<CharacterInventoryDto> Handle(GetCharacterInventoryQuery request, CancellationToken cancellationToken)
        {

            var inventory = await _dbContext.Characters
                .AsNoTracking()
                .Where(c => c.Id == request.CharacterId)
                .Select(c => new CharacterInventoryDto(
                    c.Id,
                    c.Name,
                    c.Inventory.Sum(i => i.Weight),
                    c.MaxWeightCapacity,
                    c.Inventory.Count,
                    c.MaxInventorySlots,
                    c.Inventory.Select(i => new ItemDto(i.Id, i.Name, i.Weight)).ToList()
                ))
                .FirstOrDefaultAsync(cancellationToken);

            return inventory!;
        }
    }
}

