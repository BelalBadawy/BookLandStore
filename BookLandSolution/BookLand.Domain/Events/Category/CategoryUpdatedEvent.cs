namespace BookLand.Domain.Events.Category
{
    public class CategoryUpdatedEvent : IDomainEvent
    {
        public CategoryUpdatedEvent(int categoryId)
        {
            CategoryId = categoryId;
        }
        public int CategoryId { get; }
    }
}
