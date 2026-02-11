namespace BookLand.Application.Features.Categories.Events
{
    public class CategoryDeletedEvent : INotification
    {
        public CategoryDeletedEvent(int id)
        {
            CategoryId = id;
        }
        public int CategoryId { get; }

    }

    public class CategoryDeletedEventHandler : INotificationHandler<CategoryDeletedEvent>
    {
        public async ValueTask Handle(CategoryDeletedEvent notification, CancellationToken cancellationToken)
        {
            Console.WriteLine("CategoryDeletedEvent: " + notification.CategoryId);
        }
    }
}
