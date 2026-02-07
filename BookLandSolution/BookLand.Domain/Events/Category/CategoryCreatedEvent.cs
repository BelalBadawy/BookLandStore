namespace BookLand.Domain.Events.Category
{
    public class CategoryCreatedEvent : IDomainEvent
    {
        public CategoryCreatedEvent(int categoryId)
        {
            CategoryId = categoryId;
        }

        public int CategoryId { get; }

    }
}
