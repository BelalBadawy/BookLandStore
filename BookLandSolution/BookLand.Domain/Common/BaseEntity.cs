namespace BookLand.Domain.Common
{
    /// <summary>
    /// Base entity class that provides a generic Id property and domain event handling.
    /// </summary>
    /// <typeparam name="TId">Type of the entity identifier.</typeparam>
    public abstract class BaseEntity<TId> : IEntity<TId> where TId : notnull
    {

        /// <summary>
        /// Primary identifier for the entity.
        /// </summary>
        [Key]
        public TId Id { get; set; }

        private readonly List<IDomainEvent> _domainEvents = new();

        /// <summary>
        /// Read-only collection of domain events that have been raised by the entity.
        /// These events can be dispatched by application infrastructure after a successful
        /// persistence operation.
        /// </summary>
        [NotMapped]
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        /// <summary>
        /// Returns a copy of the current domain events and clears the internal list.
        /// </summary>
        /// <returns>List of domain events that were present before clearing.</returns>
        public List<IDomainEvent> PopDomainEvents()
        {
            var copy = _domainEvents.ToList();
            ClearDomainEvents();
            return copy;
        }

        /// <summary>
        /// Adds a domain event to be handled later by the domain event dispatcher.
        /// </summary>
        /// <param name="domainEvent">The domain event to add.</param>
        public void AddDomainEvent(IDomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }

        /// <summary>
        /// Removes a specific domain event from the internal list.
        /// </summary>
        /// <param name="domainEvent">Domain event to remove.</param>
        public void RemoveDomainEvent(IDomainEvent domainEvent)
        {
            _domainEvents.Remove(domainEvent);
        }

        /// <summary>
        /// Clears all domain events from the internal list.
        /// </summary>
        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }
}
