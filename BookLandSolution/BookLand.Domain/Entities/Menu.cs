namespace BookLand.Domain.Entities
{
    /// <summary>
    /// Represents a navigational menu item used in the application UI.
    /// </summary>
    public class Menu : BaseEntity<int>
    {
        /// <summary>
        /// Display title of the menu item.
        /// </summary>
        [StringLength(50)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Optional link or route associated with the menu item.
        /// </summary>
        [StringLength(300)]
        public string? Link { get; set; }

        /// <summary>
        /// Type/classification of the menu item (used for rendering or grouping).
        /// </summary>
        [StringLength(20)]
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Optional parent menu id for hierarchical menus.
        /// </summary>
        public int? ParentId { get; set; }

        /// <summary>
        /// Parent menu navigation property.
        /// </summary>
        public virtual Menu? Parent { get; set; }

        /// <summary>
        /// Ordering index used when displaying menus.
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        /// Indicates if the menu item is active and should be displayed.
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
