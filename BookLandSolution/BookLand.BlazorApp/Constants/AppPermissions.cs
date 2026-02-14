namespace BookLand.BlazorApp.Constants;

/// <summary>
/// Application permission constants for authorization.
/// </summary>
public static class AppPermissions
{
    /// <summary>
    /// Permission claim type.
    /// </summary>
    public const string ClaimType = "permission";

    /// <summary>
    /// Category-related permissions.
    /// </summary>
    public static class Categories
    {
        public const string Read = "Permission.Product.Categories.Read";
        public const string Create = "Permission.Product.Categories.Create";
        public const string Update = "Permission.Product.Categories.Update";
        public const string Delete = "Permission.Product.Categories.Delete";
    }

    /// <summary>
    /// Banner-related permissions.
    /// </summary>
    public static class Banners
    {
        public const string Read = "Permission.Product.Banners.Read";
        public const string Create = "Permission.Product.Banners.Create";
        public const string Update = "Permission.Product.Banners.Update";
        public const string Delete = "Permission.Product.Banners.Delete";
    }

    /// <summary>
    /// Menu-related permissions.
    /// </summary>
    public static class Menus
    {
        public const string Read = "Permission.Product.Menus.Read";
        public const string Create = "Permission.Product.Menus.Create";
        public const string Update = "Permission.Product.Menus.Update";
        public const string Delete = "Permission.Product.Menus.Delete";
    }

    /// <summary>
    /// User-related permissions.
    /// </summary>
    public static class Users
    {
        public const string Read = "Permission.Users.Read";
        public const string Create = "Permission.Users.Create";
        public const string Update = "Permission.Users.Update";
        public const string Delete = "Permission.Users.Delete";
    }

    /// <summary>
    /// Role-related permissions.
    /// </summary>
    public static class Roles
    {
        public const string Read = "Permission.Roles.Read";
        public const string Create = "Permission.Roles.Create";
        public const string Update = "Permission.Roles.Update";
        public const string Delete = "Permission.Roles.Delete";
    }
}