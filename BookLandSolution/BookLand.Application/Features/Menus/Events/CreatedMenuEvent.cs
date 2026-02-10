namespace BookLand.Application.Features.Menus.Events
{
    public class CreatedMenuEvent : INotification
    {
        public int Id { get; }
        public CreatedMenuEvent(int id)
        {
            Id = id;
        }
    }
}
