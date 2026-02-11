namespace BookLand.Application.Features.Categories.Events
{
    public class CategoryUpdatedEvent : INotification
    {
        public CategoryUpdatedEvent(int id)
        {
            CategoryId = id;
        }
        public int CategoryId { get; }
    }
    public class CategoryUpdatedEventHandler : INotificationHandler<CategoryUpdatedEvent>
    {
        public async ValueTask Handle(CategoryUpdatedEvent notification, CancellationToken cancellationToken)
        {
            Console.WriteLine("CategoryUpdatedEvent: " + notification.CategoryId);
        }
    }
}
