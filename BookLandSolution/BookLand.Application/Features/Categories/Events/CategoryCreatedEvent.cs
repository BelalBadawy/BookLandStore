namespace BookLand.Application.Features.Categories.Events
{
    public class CategoryCreatedEvent : INotification
    {
        public CategoryCreatedEvent(int id)
        {
            CategoryId = id;
        }

        public int CategoryId { get; }

    }

    public class CategoryCreatedEventHandler : INotificationHandler<CategoryCreatedEvent>
    {
        public async ValueTask Handle(CategoryCreatedEvent notification, CancellationToken cancellationToken)
        {
            Console.WriteLine("CategoryCreatedEvent: " + notification.CategoryId);
        }
    }



}
