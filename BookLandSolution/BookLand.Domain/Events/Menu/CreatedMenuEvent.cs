namespace BookLand.Domain.Events.Menu
{
    public class CreatedMenuEvent : IDomainEvent
    {
        public int Id { get; }
        public CreatedMenuEvent(int id)
        {
            Id = id;
        }
    }
}
