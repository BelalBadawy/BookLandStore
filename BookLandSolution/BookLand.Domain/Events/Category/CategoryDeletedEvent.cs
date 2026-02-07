namespace BookLand.Domain.Events.Category
{
    public class CategoryDeletedEvent : IDomainEvent
    {
        public CategoryDeletedEvent(int categoryId)
        {
            CategoryId = categoryId;
        }
        public int CategoryId { get; }

    }
}
