using MediatR;
using RpgGame.Domain.Events;

namespace RpgGame.Application.EventHandlers
{
    public class CheckFirstItemAchievementHandler : INotificationHandler<ItemPickedUpDomainEvent>
    {
        public Task Handle(ItemPickedUpDomainEvent notification, CancellationToken cancellationToken)
        {

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[ACHIEVEMENT SYSTEM] -> {notification.CharacterName} picked up: {notification.ItemName}\n");
            Console.ResetColor();

            return Task.CompletedTask;
        }
    }
}
