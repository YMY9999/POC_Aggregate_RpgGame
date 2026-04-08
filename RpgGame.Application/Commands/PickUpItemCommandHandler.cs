using MediatR;
using Microsoft.EntityFrameworkCore;
using RpgGame.Application.Interfaces;

namespace RpgGame.Application.Commands
{
    public class PickUpItemCommandHandler : IRequestHandler<PickUpItemCommand>
    {

        private readonly IApplicationDbContext _dbContext;

        public PickUpItemCommandHandler(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Handle(PickUpItemCommand request, CancellationToken cancellationToken)
        {
            var character = await _dbContext.Characters
                .Include(c => c.Inventory)
                .FirstOrDefaultAsync(c => c.Id == request.CharacterId, cancellationToken)
                ?? throw new Exception("Character not found.");

            character.PickUpItem(request.ItemId, request.ItemName, request.ItemWeight);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
